// Shared engine for the Pro and Lite arms: part list, moving links, joints, gear mates, grip poses, checks.
// Arm coordinates (mm): +Y shoulder to fingertips, +X thumb side, +Z palm side. Y = 0 is the base of the palm.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

class Part
{
    public string Folder, Name, Material, About;
    public double[] Color;
    public Action Build;
    public int Qty;
    public string File { get { return Path.Combine(Core.Root, "Parts", Folder, Name + ".SLDPRT"); } }
}
class Spot { public Part P; public double[] Pos, Rot; }
class Hinge
{
    public string Label, PLink, PPart, CLink, CPart;
    public double[] At;
    public bool AboutY;               // hinge axis: part's own Y (true) or X (false)
    public double Max, Back;          // bend range in degrees: -Back .. Max. Max 0 = spins freely
    public IComponent2 PC, CC;
    public string PName, CName;
    public IDimension Dim;
}
class GearPair { public string Label, ALink, APart, BLink, BPart; public double[] AtA, AtB; public bool AY, BY; public int TA, TB; }
class Pose { public string Name, About; public Dictionary<string, double> Bend = new Dictionary<string, double>(); public List<string> Hide = new List<string>(); }

static partial class Core
{
    public static string Root, Title;
    public static List<Part> Parts = new List<Part>();
    public static Dictionary<string, List<Spot>> Links = new Dictionary<string, List<Spot>>();
    public static List<string> LinkOrder = new List<string>();
    public static Dictionary<string, string> Locked = new Dictionary<string, string>();   // cover link -> link it is locked to
    public static List<Hinge> Hinges = new List<Hinge>();
    public static List<GearPair> Gears = new List<GearPair>();
    public static List<Pose> Poses = new List<Pose>();
    public static List<string> Info = new List<string>();

    public static double[] White = { 0.88, 0.89, 0.91 }, Frame = { 0.52, 0.57, 0.64 }, Dark = { 0.15, 0.16, 0.19 },
        Steel = { 0.74, 0.76, 0.78 }, Soft = { 0.17, 0.38, 0.58 }, Gold = { 0.80, 0.64, 0.24 }, Green = { 0.10, 0.45, 0.22 },
        Red = { 0.76, 0.17, 0.14 }, Teal = { 0.16, 0.50, 0.57 }, Orange = { 0.93, 0.47, 0.13 };
    public const string Al = "6061 Alloy", Al7 = "7075-T6 (SN)", St = "Alloy Steel", SS = "AISI 304", Ny = "Nylon 101", Abs = "ABS",
        Pom = "POM Acetal Copolymer", Sil = "Silicon Rubber", Br = "Brass", Mot = "Plain Carbon Steel", Ep = "Epoxy, Unfilled", Ptfe = "PTFE (general)", Bz = "Tin Bearing Bronze";

    // Where the part's own X, Y, Z axes point once placed.
    public static double[] I = { 1, 0, 0, 0, 1, 0, 0, 0, 1 }, FlipZ = { -1, 0, 0, 0, -1, 0, 0, 0, 1 }, FlipY = { -1, 0, 0, 0, 1, 0, 0, 0, -1 },
        FlipX = { 1, 0, 0, 0, -1, 0, 0, 0, -1 }, YtoZ = { 1, 0, 0, 0, 0, 1, 0, -1, 0 }, YtoNegZ = { 1, 0, 0, 0, 0, -1, 0, 1, 0 },
        YtoNegX = { 0, 1, 0, -1, 0, 0, 0, 0, 1 }, YtoX = { 0, -1, 0, 1, 0, 0, 0, 0, 1 }, XtoZ = { 0, 0, 1, 0, 1, 0, -1, 0, 0 };

    public static Part Def(string folder, string name, string mat, double[] col, string about, Action build)
    {
        Part p = new Part();
        p.Folder = folder; p.Name = name; p.Material = mat; p.Color = col; p.About = about; p.Build = build;
        Parts.Add(p);
        return p;
    }
    public static void Put(string link, Part p, double x, double y, double z, double[] rot = null)
    {
        if (!Links.ContainsKey(link)) { Links[link] = new List<Spot>(); LinkOrder.Add(link); }
        Spot s = new Spot(); s.P = p; s.Pos = new double[] { x, y, z }; s.Rot = rot ?? I;
        Links[link].Add(s); p.Qty++;
    }
    public static void Joint(string label, string pl, Part pp, string cl, Part cp, double x, double y, double z, bool aboutY, double max, double back = 0)
    {
        Hinge h = new Hinge();
        h.Label = label; h.PLink = pl; h.PPart = pp.Name; h.CLink = cl; h.CPart = cp.Name; h.At = new double[] { x, y, z };
        h.AboutY = aboutY; h.Max = max; h.Back = back;
        Hinges.Add(h);
    }
    public static void Mesh(string label, string al, Part a, double[] atA, bool ay, int ta, string bl, Part b, double[] atB, bool by, int tb)
    {
        GearPair g = new GearPair();
        g.Label = label; g.ALink = al; g.APart = a.Name; g.AtA = atA; g.AY = ay; g.TA = ta;
        g.BLink = bl; g.BPart = b.Name; g.AtB = atB; g.BY = by; g.TB = tb;
        Gears.Add(g);
    }
    public static Pose AddPose(string name, string about) { Pose p = new Pose(); p.Name = name; p.About = about; Poses.Add(p); return p; }

    // ---------- reusable shapes ----------
    public static void Disc(string n, double y0, double y1, double ro, double ri = 0)
    { Kit.Boss(n, Pl.Top, y0, y1, delegate { Kit.Circ(0, 0, ro); if (ri > 0) Kit.Circ(0, 0, ri); }); }

    public static void DiscX(string n, double x0, double x1, double ro, double ri = 0)
    { Kit.Boss(n, Pl.Right, x0, x1, delegate { Kit.Circ(0, 0, ro); if (ri > 0) Kit.Circ(0, 0, ri); }); }

    public static void Box(string n, double x0, double x1, double y0, double y1, double z0, double z1)
    { Kit.Boss(n, Pl.Front, z0, z1, delegate { Kit.Rect(x0, y0, x1, y1); }); }

    public static void Turned(string n, double deg, params double[] p)
    {
        double lo = 1e9, hi = -1e9;
        for (int i = 1; i < p.Length; i += 2) { lo = Math.Min(lo, p[i]); hi = Math.Max(hi, p[i]); }
        Kit.Revolve(n, Pl.Front, deg, false, delegate { Kit.Poly(p); Kit.Axis(0, lo - 1, 0, hi + 1); });
    }
    // Plate with a rounded end about (0, yc), seen from the side, between x0 and x1. end = where its straight sides start.
    public static void Ear(string n, double x0, double x1, double yc, double r, double end)
    {
        double s = end < yc ? 1 : -1;
        Kit.Boss(n, Pl.Right, x0, x1, delegate
        {
            Kit.Line(-r, end, -r, yc); Kit.Arc(-r, yc, 0, yc + s * r, r, yc); Kit.Line(r, yc, r, end); Kit.Line(r, end, -r, end);
        });
    }
    public static double[] ToothPts(int n, double m, double phase)
    {
        double ro = m * (n + 2) / 2.0, rr = m * (n - 2.5) / 2.0, a = 2 * Math.PI / n;
        double[] p = new double[n * 8], off = { -0.29, -0.13, 0.13, 0.29 }, rad = { rr, ro, ro, rr };
        for (int k = 0; k < n; k++) for (int j = 0; j < 4; j++)
        {
            double t = phase * Math.PI / 180 + k * a + off[j] * a;
            p[8 * k + 2 * j] = rad[j] * Math.Cos(t); p[8 * k + 2 * j + 1] = rad[j] * Math.Sin(t);
        }
        return p;
    }
    public static Part Gear(string f, string name, string mat, string about, int n, double m, double phase, double half, double bore, bool aboutY)
    {
        return Def(f, name, mat, Gold, about, delegate
        {
            Pl pl = aboutY ? Pl.Top : Pl.Right;
            Kit.Boss(n + " tooth profile, module " + m, pl, -half, half, delegate { Kit.Poly(ToothPts(n, m, phase)); });
            Kit.Thru("Bore", pl, delegate { Kit.Circ(0, 0, bore); });
        });
    }
    // Flat spiral (clock) spring from radius r0 to r1.
    public static void Spiral(string n, double x0, double x1, double r0, double r1, double turns, double t)
    {
        int k = (int)(turns * 12);
        double[] p = new double[(k + 1) * 4];
        for (int i = 0; i <= k; i++)
        {
            double a = i * Math.PI / 6, r = r0 + (r1 - r0) * i / k;
            p[2 * i] = (r + t / 2) * Math.Cos(a); p[2 * i + 1] = (r + t / 2) * Math.Sin(a);
            int j = 2 * k + 1 - i;
            p[2 * j] = (r - t / 2) * Math.Cos(a); p[2 * j + 1] = (r - t / 2) * Math.Sin(a);
        }
        Kit.Boss(n, Pl.Right, x0, x1, delegate { Kit.Poly(p); });
    }
    // Ball bearing ring with a groove for 3 mm balls running at radius rc.
    static void Race(bool inner, bool aboutY, double redge, double rc, double half)
    {
        double g = inner ? rc - 1.1 : rc + 1.1, deep = inner ? rc - 1.5 : rc + 1.5, k = 1.02;
        Action<double, double, double, double> L = delegate(double r1, double a1, double r2, double a2)
        { if (aboutY) Kit.Line(r1, a1, r2, a2); else Kit.Line(a1, r1, a2, r2); };
        Kit.Revolve("Ring with ball groove", Pl.Front, 360, false, delegate
        {
            L(redge, -half, g, -half); L(g, -half, g, -k);
            if (aboutY) Kit.Arc(g, -k, deep, 0, g, k); else Kit.Arc(-k, g, 0, deep, k, g);
            L(g, k, g, half); L(g, half, redge, half); L(redge, half, redge, -half);
            if (aboutY) Kit.Axis(0, -half - 1, 0, half + 1); else Kit.Axis(-half - 1, 0, half + 1, 0);
        });
    }
    static Part ball;
    public static void Bearing(string f, string prefix, bool aboutY, double bore, double od, double rc, double half, int balls,
        string innerLink, string outerLink, double[][] at, out Part inner, out Part outer)
    {
        inner = Def(f, prefix + "_InnerRace", St, Steel, "Inner ring of the bearing; turns with the moving side.", delegate { Race(true, aboutY, bore, rc, half); });
        outer = Def(f, prefix + "_OuterRace", St, Steel, "Outer ring of the bearing; stays with the housing.", delegate { Race(false, aboutY, od, rc, half); });
        if (ball == null) ball = Def(f, prefix.Substring(0, 2) + "Bearing_Ball_3mm", St, Steel, "3 mm steel ball used in every large bearing.", delegate
        { Kit.Revolve("Sphere", Pl.Front, 360, false, delegate { Kit.Arc(0, -1.5, 1.5, 0, 0, 1.5); Kit.Line(0, 1.5, 0, -1.5); Kit.Axis(0, -2, 0, 2); }); });
        foreach (double[] c in at)
        {
            Put(innerLink, inner, c[0], c[1], c[2]); Put(outerLink, outer, c[0], c[1], c[2]);
            for (int k = 0; k < balls; k++)
            {
                double a = 2 * Math.PI * k / balls, u = rc * Math.Cos(a), v = rc * Math.Sin(a);
                Put(outerLink, ball, c[0] + (aboutY ? u : 0), c[1] + (aboutY ? 0 : u), c[2] + v);
            }
        }
    }
    public static Part Screw(string f, string name, double r, double hr, double hh, double len)
    {
        return Def(f, name, St, Dark, "Socket head screw " + name.Substring(name.LastIndexOf('_') + 1) + ". Threads not modelled.", delegate
        {
            Turned("Head and shank", 360, 0, -len, r, -len, r, 0, hr, 0, hr, hh, 0, hh);
            Kit.Cut("Hex key socket", Pl.Top, hh * 0.35, hh + 1, delegate
            {
                double[] h = new double[12];
                for (int k = 0; k < 6; k++) { h[2 * k] = hr * 0.52 * Math.Cos(k * Math.PI / 3); h[2 * k + 1] = hr * 0.52 * Math.Sin(k * Math.PI / 3); }
                Kit.Poly(h);
            });
        });
    }
    // Motor along Y whose origin is the middle of the gear it drives.
    public static Part Motor(string f, string name, string about, double rCan, double len, double gap, double rShaft, double up)
    { return Def(f, name, Mot, Dark, about + " (envelope model)", delegate { Turned("Can and shaft", 360, 0, -gap - len, rCan, -gap - len, rCan, -gap, rShaft, -gap, rShaft, up, 0, up); }); }

    // ---------- building ----------
    static int Main(string[] a)
    {
        List<string> args = new List<string>(a);
        bool pro = args.Contains("pro");
        Root = @"C:\Users\vansh_suri\ProstheticArm\" + (pro ? "Pro" : "Lite");
        Title = pro ? "ProArm" : "LiteArm";
        if (pro) Pro.Define(); else Lite.Define();
        int pieces = 0; foreach (List<Spot> l in Links.Values) pieces += l.Count;
        Console.WriteLine("{0}: {1} unique parts, {2} pieces, {3} links, {4} joints", Title, Parts.Count, pieces, Links.Count, Hinges.Count);
        if (args.Contains("list")) return 0;
        Kit.Connect();
        CloseOld();
        Kit.Sw.CommandInProgress = true;   // tells SolidWorks a long run of commands is coming, so each is quicker
        try { Run(args); } finally { Kit.Sw.CommandInProgress = false; }
        Console.WriteLine("Problems: " + Kit.Problems.Count);
        foreach (string s in Kit.Problems) Console.WriteLine("  " + s);
        return Kit.Problems.Count == 0 ? 0 : 1;
    }

    // Closes assemblies this program generated earlier, so they can be saved over.
    static void CloseOld()
    {
        object[] docs = Kit.Sw.GetDocuments() as object[];
        if (docs == null) return;
        List<string> t = new List<string>();
        foreach (object o in docs) { IModelDoc2 d = (IModelDoc2)o; string p = d.GetPathName(); if (p.StartsWith(Root + "\\", StringComparison.OrdinalIgnoreCase)) t.Add(d.GetTitle()); }
        t.Sort(delegate(string a, string b) { return (a == Title || a == Title + ".SLDASM" ? 0 : 1) - (b == Title || b == Title + ".SLDASM" ? 0 : 1); });
        foreach (string s in t) Kit.Sw.CloseDoc(s);
    }

    static void Run(List<string> args)
    {
        if (args.Contains("extras")) { Extras(); return; }
        if (!args.Contains("asm")) BuildParts(args);
        if (Kit.Problems.Count == 0 && !args.Contains("parts")) Assemble();
    }

    // Components must be looked up again after a configuration change.
    static IComponent2 ByName(IModelDoc2 top, string full)
    {
        int i = full.IndexOf((char)47);
        IComponent2 c = (IComponent2)((IAssemblyDoc)top).GetComponentByName(i < 0 ? full : full.Substring(0, i));
        if (i < 0) return c;
        foreach (object o in (object[])c.GetChildren()) if (((IComponent2)o).Name2 == full) return (IComponent2)o;
        throw new Exception("lost " + full);
    }
    static void Refresh(IModelDoc2 top)
    { foreach (Hinge h in Hinges) { h.PC = ByName(top, h.PName); h.CC = ByName(top, h.CName); } }

    // True when a link was already saved with exactly these parts in these places.
    static bool UpToDate(string link, string sig)
    {
        string f = LinkFile(link), s = Path.Combine(Root, "Links", "cache", link + ".txt");
        if (!File.Exists(f) || !File.Exists(s) || File.ReadAllText(s) != sig) return false;
        foreach (Spot p in Links[link]) if (File.GetLastWriteTime(p.P.File) > File.GetLastWriteTime(f)) return false;
        return true;
    }

    static void BuildParts(List<string> args)
    {
        int n = 0;
        foreach (Part p in Parts)
        {
            n++;
            if (File.Exists(p.File) && !args.Contains(p.Name)) continue;
            Kit.Current = p.Name;
            int before = Kit.Problems.Count;
            try
            {
                Kit.NewPart();
                p.Build();
                IPartDoc pd = (IPartDoc)Kit.Doc;
                pd.SetMaterialPropertyName2("", "SOLIDWORKS Materials", p.Material);
                string db; if (pd.GetMaterialPropertyName2("", out db) != p.Material) Kit.Problems.Add(p.Name + ": material not applied: " + p.Material);
                Kit.Doc.MaterialPropertyValues = new double[] { p.Color[0], p.Color[1], p.Color[2], 0.5, 0.9, 0.4, 0.3, 0, 0 };
                Kit.Doc.Extension.get_CustomPropertyManager("").Add3("Description", 30, p.About, 1);
                Kit.Look();
                int bodies; double[] b = Kit.BodyBox(out bodies);
                if (bodies != 1) Kit.Problems.Add(p.Name + ": has " + bodies + " solid bodies, expected 1");
                bool ok = Kit.Problems.Count == before;
                Console.WriteLine("[{0}/{1}] {2}  {3:0.#} x {4:0.#} x {5:0.#}{6}", n, Parts.Count, p.Name, b[3] - b[0], b[4] - b[1], b[5] - b[2], ok ? "" : "  <-- CHECK");
                if (ok) { Directory.CreateDirectory(Path.GetDirectoryName(p.File)); Kit.Save(p.File); }
            }
            catch (Exception ex) { Kit.Problems.Add(p.Name + ": " + ex.Message); }
            if (Kit.Doc != null) Kit.Sw.CloseDoc(Kit.Doc.GetTitle());
        }
    }

    static void Open(string path, int type)
    {
        int e = 0, w = 0;
        Kit.Sw.DocumentVisible(false, type);
        Kit.Sw.OpenDoc6(path, type, 1, "", ref e, ref w);
        Kit.Sw.DocumentVisible(true, type);
    }

    // New assembly holding every spot at its exact position, all fixed.
    static IModelDoc2 NewAsm(List<string> files, List<double[]> pos, List<double[]> rot)
    {
        foreach (string f in new HashSet<string>(files)) Open(f, f.EndsWith("ASM") ? 2 : 1);
        IModelDoc2 d = (IModelDoc2)Kit.Sw.NewDocument(Kit.Sw.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplateAssembly), 0, 0, 0);
        Kit.Doc = d;
        IAssemblyDoc asm = (IAssemblyDoc)d;
        double[] t = new double[16 * files.Count];
        string[] cs = new string[files.Count];
        for (int i = 0; i < files.Count; i++)
        {
            for (int k = 0; k < 9; k++) t[16 * i + k] = rot[i][k];
            for (int k = 0; k < 3; k++) t[16 * i + 9 + k] = pos[i][k] / 1000;
            t[16 * i + 12] = 1; cs[i] = "";
        }
        asm.AddComponents3(files.ToArray(), t, cs);
        int got = asm.GetComponentCount(true);
        if (got != files.Count) Kit.Problems.Add(Kit.Current + ": has " + got + " pieces, expected " + files.Count);
        d.ClearSelection2(true);
        object[] all = (object[])asm.GetComponents(true);
        if (all != null) foreach (object o in all) ((IComponent2)o).Select4(true, null, false);
        asm.FixComponent();
        d.ClearSelection2(true);
        return d;
    }

    static string LinkFile(string link) { return Path.Combine(Root, "Links", Title + "_" + link + ".SLDASM"); }

    static IFeature Plane(IComponent2 c, int which)
    {
        int n = 0;
        for (IFeature f = (IFeature)c.FirstFeature(); f != null; f = (IFeature)f.GetNextFeature())
            if (f.GetTypeName2() == "RefPlane") { if (n == which) return f; n++; }
        throw new Exception("plane not found in " + c.Name2);
    }
    static IComponent2 Find(IComponent2 link, string part, double[] at)
    {
        foreach (object o in (object[])link.GetChildren())
        {
            IComponent2 c = (IComponent2)o;
            string n = c.Name2.Substring(c.Name2.LastIndexOf('/') + 1);
            if (n.Substring(0, n.LastIndexOf('-')) != part) continue;
            double[] m = (double[])c.Transform2.ArrayData;
            if (Math.Abs(m[9] * 1000 - at[0]) + Math.Abs(m[10] * 1000 - at[1]) + Math.Abs(m[11] * 1000 - at[2]) < 0.3) return c;
        }
        string seen = "";
        foreach (object o in (object[])link.GetChildren())
        {
            IComponent2 c = (IComponent2)o;
            if (!c.Name2.Contains(part)) continue;
            double[] m = c.Transform2 == null ? null : (double[])c.Transform2.ArrayData;
            seen += c.Name2 + (m == null ? " no position" : string.Format(" at {0:0.0},{1:0.0},{2:0.0}", m[9] * 1000, m[10] * 1000, m[11] * 1000)) + "; ";
        }
        throw new Exception(part + " not found in " + link.Name2 + " at " + at[0] + "," + at[1] + "," + at[2] + ". Seen: " + seen);
    }
    static IEntity Round(IComponent2 c, bool aboutY)
    {
        int ax = aboutY ? 1 : 0; object info;
        foreach (object b in (object[])c.GetBodies3(0, out info)) foreach (object o in (object[])((IBody2)b).GetFaces())
        {
            ISurface s = (ISurface)((IFace2)o).GetSurface();
            if (!s.IsCylinder()) continue;
            double[] p = (double[])s.CylinderParams;
            double off = 0; for (int i = 0; i < 3; i++) if (i != ax) off += Math.Abs(p[i]);
            if (Math.Abs(p[3 + ax]) > 0.999 && off < 1e-6) return (IEntity)o;
        }
        throw new Exception("no round face on " + c.Name2);
    }
    static IFeature MateIt(IModelDoc2 d, string name, int type, bool flip, double num, double den, double ang, double lo, double hi, bool must)
    {
        int err = 0;
        object m = ((IAssemblyDoc)d).AddMate5(type, 2, flip, 0, 0, 0, num, den, ang, hi, lo, false, false, 0, out err);
        d.ClearSelection2(true);
        if (m == null || err != 1) { if (must) Kit.Problems.Add(name + ": mate failed, error " + err); return null; }
        IFeature last = m as IFeature;
        if (last != null) { last.Name = name; return last; }
        for (IFeature f = (IFeature)d.FirstFeature(); f != null; f = (IFeature)f.GetNextFeature())
            if (f.GetTypeName2() == "MateGroup") for (IFeature s = (IFeature)f.GetFirstSubFeature(); s != null; s = (IFeature)s.GetNextSubFeature()) last = s;
        last.Name = name;
        return last;
    }
    static IFeature MatePlanes(IModelDoc2 d, string name, IFeature a, IFeature b, int type, bool flip, double ang, double lo, double hi)
    { d.ClearSelection2(true); a.Select2(false, 1); b.Select2(true, 1); return MateIt(d, name, type, flip, 1, 1, ang, lo, hi, true); }
    static IFeature MateFaces(IModelDoc2 d, string name, IEntity a, IEntity b, int type, bool flip, double num, double den, bool must)
    {
        d.ClearSelection2(true);
        SelectData sd = (SelectData)((ISelectionMgr)d.SelectionManager).CreateSelectData(); sd.Mark = 1;
        a.Select4(false, sd); b.Select4(true, sd);
        return MateIt(d, name, type, flip, num, den, 0, 0, 0, must);
    }
    static IDimension DimOf(IFeature m) { return (IDimension)((IDisplayDimension)m.GetFirstDisplayDimension()).GetDimension2(0); }
    static double[] X(IComponent2 c) { return (double[])c.Transform2.ArrayData; }
    static double Rad(double bend) { return Math.Max(0.5, 90 - bend) * Math.PI / 180; }
    static double Gap(Hinge h) { double[] a = X(h.PC), b = X(h.CC); double s = 0; for (int i = 9; i < 12; i++) s += (a[i] - b[i]) * (a[i] - b[i]); return Math.Sqrt(s) * 1000; }
    // How far the child has bent toward the parent's own +Z, as a sine.
    static double Toward(Hinge h)
    { double[] a = X(h.PC), b = X(h.CC); int r = h.AboutY ? 0 : 3; return a[6] * b[r] + a[7] * b[r + 1] + a[8] * b[r + 2]; }

    static void Assemble()
    {
        Directory.CreateDirectory(Path.Combine(Root, "Links"));
        foreach (string link in LinkOrder)
        {
            Kit.Current = link;
            List<string> f = new List<string>(); List<double[]> p = new List<double[]>(), r = new List<double[]>();
            foreach (Spot s in Links[link]) { f.Add(s.P.File); p.Add(s.Pos); r.Add(s.Rot); }
            StringBuilder sig = new StringBuilder();
            for (int i = 0; i < f.Count; i++)
            {
                sig.Append(f[i]);
                foreach (double v in p[i]) sig.Append((char)124).Append(v.ToString("0.0000"));
                foreach (double v in r[i]) sig.Append((char)124).Append(v.ToString("0.0000"));
                sig.Append((char)10);
            }
            if (UpToDate(link, sig.ToString())) continue;
            IModelDoc2 d = NewAsm(f, p, r);
            Kit.Look();
            if (Kit.Save(LinkFile(link)))
            {
                Directory.CreateDirectory(Path.Combine(Root, "Links", "cache"));
                File.WriteAllText(Path.Combine(Root, "Links", "cache", link + ".txt"), sig.ToString());
            }
            Kit.Sw.CloseDoc(d.GetTitle());
            Console.WriteLine("Link {0}: {1} pieces", link, f.Count);
        }
        if (Kit.Problems.Count > 0) return;

        List<string> main = LinkOrder.FindAll(delegate(string s) { return !s.StartsWith("Tool_"); });
        Kit.Current = "top";
        List<string> lf = new List<string>(); List<double[]> lp = new List<double[]>(), lr = new List<double[]>();
        foreach (string l in main) { lf.Add(LinkFile(l)); lp.Add(new double[3]); lr.Add(I); }
        IModelDoc2 top = NewAsm(lf, lp, lr);
        IAssemblyDoc asm = (IAssemblyDoc)top;
        Dictionary<string, IComponent2> comp = new Dictionary<string, IComponent2>();
        foreach (object o in (object[])asm.GetComponents(true))
        {
            IComponent2 c = (IComponent2)o;
            string n = c.Name2.Substring(0, c.Name2.LastIndexOf('-')).Substring(Title.Length + 1);
            comp[n] = c;
            if (n != main[0]) c.Select4(true, null, false);
        }
        asm.UnfixComponent();
        top.ClearSelection2(true);

        foreach (Hinge h in Hinges) { h.PC = Find(comp[h.PLink], h.PPart, h.At); h.CC = Find(comp[h.CLink], h.CPart, h.At); h.PName = h.PC.Name2; h.CName = h.CC.Name2; }
        Dictionary<string, string> linkName = new Dictionary<string, string>();
        foreach (KeyValuePair<string, IComponent2> k in comp) linkName[k.Key] = k.Value.Name2;
        List<IComponent2[]> gc = new List<IComponent2[]>();
        foreach (GearPair g in Gears) gc.Add(new IComponent2[] { Find(comp[g.ALink], g.APart, g.AtA), Find(comp[g.BLink], g.BPart, g.AtB) });
        foreach (KeyValuePair<string, string> k in Locked) for (int i = 0; i < 3; i++)
            MatePlanes(top, k.Key + " - attached " + (i + 1), Plane(comp[k.Value], i), Plane(comp[k.Key], i), 0, false, 0, 0, 0);
        foreach (Hinge h in Hinges)
        {
            MateFaces(top, h.Label + " - pivot", Round(h.PC, h.AboutY), Round(h.CC, h.AboutY), 1, false, 1, 1, true);
            int pl = h.AboutY ? 1 : 2;
            MatePlanes(top, h.Label + " - no sideways slide", Plane(h.PC, pl), Plane(h.CC, pl), 0, false, 0, 0, 0);
            if (h.Max <= 0) continue;
            double t = 0;
            for (int attempt = 0; attempt < 2; attempt++)
            {
                IFeature m = MatePlanes(top, h.Label + " - bend limit", Plane(h.PC, 0), Plane(h.CC, h.AboutY ? 2 : 1), 6, attempt == 1, Math.PI / 2, Rad(h.Max), Rad(-h.Back));
                if (m == null) break;
                h.Dim = DimOf(m);
                h.Dim.SystemValue = Rad(40);
                top.EditRebuild3();
                t = Toward(h);
                if (t > 0.5) break;
                if (attempt == 0) { top.ClearSelection2(true); m.Select2(false, 0); top.Extension.DeleteSelection2(0); top.EditRebuild3(); }
            }
            if (Math.Abs(t - Math.Sin(40 * Math.PI / 180)) > 0.02 || Gap(h) > 0.05) Kit.Problems.Add(h.Label + ": bend test failed, sine " + t.ToString("0.00") + ", gap " + Gap(h).ToString("0.00"));
            if (h.Dim != null) h.Dim.SystemValue = Math.PI / 2;
            top.EditRebuild3();
        }
        Console.WriteLine("Joints mated and bend-tested: " + Hinges.Count);

        for (int i = 0; i < Gears.Count; i++)
        {
            GearPair g = Gears[i];
            IFeature m = MateFaces(top, g.Label + " - gear mate", Round(gc[i][0], g.AY), Round(gc[i][1], g.BY), 10, false, g.TA, g.TB, false);
            Info.Add("Gear mate " + g.Label + ": " + (m != null ? "ok" : "not accepted"));
        }
        top.ForceRebuild3(false);
        Kit.Save(Path.Combine(Root, Title + ".SLDASM"));

        // Mass
        IMassProperty mp = (IMassProperty)top.Extension.CreateMassProperty();
        double[] cg = (double[])mp.CenterOfMass;
        Info.Add(string.Format("Modelled mass {0:0.00} kg, centre of mass at y = {1:0} mm", mp.Mass, cg[1] * 1000));

        // Grip poses are configurations of the same assembly.
        Directory.CreateDirectory(Path.Combine(Root, "Pictures"));
        string home = ((IConfiguration)top.GetActiveConfiguration()).Name;
        Report(top, "Straight");
        foreach (Pose p in Poses)
        {
            top.ShowConfiguration2(home);
            if (top.AddConfiguration3(p.Name, p.About, "", 0) == null) { Kit.Problems.Add("configuration failed: " + p.Name); continue; }
            top.ShowConfiguration2(p.Name);
            foreach (Hinge h in Hinges)
            {
                double bend;
                if (h.Dim != null) h.Dim = DimOf((IFeature)((IAssemblyDoc)top).FeatureByName(h.Label + " - bend limit"));   // belongs to the active configuration
                if (h.Dim != null && p.Bend.TryGetValue(h.Label, out bend)) h.Dim.SetSystemValue3(Rad(bend), 1, null);
            }
            foreach (string l in p.Hide) ByName(top, linkName[l]).SetSuppression2(0);
            top.ForceRebuild3(false);
            Refresh(top);
            double worst = 0; string bad = "";
            foreach (Hinge h in Hinges)
            {
                worst = Math.Max(worst, Gap(h));
                double bend; if (h.Dim == null || !p.Bend.TryGetValue(h.Label, out bend)) bend = 0;
                if (h.Dim != null && Math.Abs(Toward(h) - Math.Cos(Rad(bend))) > 0.02) bad += h.Label + "; ";
            }
            if (worst > 0.05 || bad != "") Kit.Problems.Add("pose " + p.Name + ": gap " + worst.ToString("0.00") + " mm, off target: " + bad);
            Report(top, p.Name);
        }
        top.ShowConfiguration2(home);
        top.ForceRebuild3(false);
        Kit.Look();
        Kit.Save(Path.Combine(Root, Title + ".SLDASM"));
        foreach (string s in Info) Console.WriteLine(s);
        WriteGuide(comp.Count);
    }

    // Checks and pictures the separate tools, then tests the arm with every joint at its limit. Saves no CAD.
    static void Extras()
    {
        int e = 0, w = 0;
        foreach (string l in LinkOrder)
        {
            if (!l.StartsWith("Tool_")) continue;
            IModelDoc2 t = (IModelDoc2)Kit.Sw.OpenDoc6(LinkFile(l), 2, 1, "", ref e, ref w);
            Report(t, l);
            Kit.Sw.CloseDoc(t.GetTitle());
        }
        IModelDoc2 d = (IModelDoc2)Kit.Sw.OpenDoc6(Path.Combine(Root, Title + ".SLDASM"), 2, 1, "", ref e, ref w);
        List<IDimension> dims = new List<IDimension>();
        foreach (Hinge h in Hinges) if (h.Max > 0)
        {
            IDimension q = DimOf((IFeature)((IAssemblyDoc)d).FeatureByName(h.Label + " - bend limit"));
            q.SystemValue = Rad(h.Max); dims.Add(q);
        }
        d.ForceRebuild3(false);
        Report(d, "Test_EveryJointAtLimit");
        foreach (IDimension q in dims) q.SystemValue = Math.PI / 2;
        d.ForceRebuild3(false);
        Kit.Doc = d; Kit.Look();
    }

    static string Clean(IComponent2 c) { string n = c.Name2.Substring(c.Name2.LastIndexOf('/') + 1); return n.Substring(0, n.LastIndexOf('-')); }

    static void Report(IModelDoc2 top, string name)
    {
        IInterferenceDetectionMgr m = ((IAssemblyDoc)top).InterferenceDetectionManager;
        m.TreatCoincidenceAsInterference = false; m.TreatSubAssembliesAsComponents = false;
        object[] found = m.GetInterferences() as object[];
        Dictionary<string, double> sum = new Dictionary<string, double>();
        if (found != null) foreach (object o in found)
        {
            IInterference it = (IInterference)o;
            double v = it.Volume * 1e9;
            if (v < 0.5) continue;
            List<string> n = new List<string>();
            foreach (object c in (object[])it.Components) n.Add(Clean((IComponent2)c));
            n.Sort(); string k = string.Join(" <> ", n.ToArray());
            sum[k] = (sum.ContainsKey(k) ? sum[k] : 0) + v;
        }
        m.Done();
        Console.WriteLine("Pose {0}: {1} clashing pairs over 0.5 mm3", name, sum.Count);
        foreach (KeyValuePair<string, double> k in sum) Console.WriteLine("    {0:0.0} mm3  {1}", k.Value, k.Key);
        Picture(top, name);
    }

    public static void Picture(IModelDoc2 top, string name)
    {
        top.ClearSelection2(true);
        top.ShowNamedView2("*Isometric", 7); top.ViewZoomtofit2();
        string bmp = Path.Combine(Root, "Pictures", name + ".bmp");
        top.SaveBMP(bmp, 2400, 2400);
        using (Bitmap b = new Bitmap(bmp))
        {
            int x0 = b.Width, x1 = 0, y0 = b.Height, y1 = 0;
            for (int y = 0; y < b.Height; y += 3) for (int x = 0; x < b.Width; x += 3)
            {
                Color c = b.GetPixel(x, y);
                if (Math.Min(c.R, Math.Min(c.G, c.B)) < 170) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
            }
            if (x1 <= x0) { x0 = 0; y0 = 0; x1 = b.Width - 1; y1 = b.Height - 1; }
            x0 = Math.Max(0, x0 - 30); y0 = Math.Max(0, y0 - 30); x1 = Math.Min(b.Width - 1, x1 + 30); y1 = Math.Min(b.Height - 1, y1 + 30);
            using (Bitmap c = b.Clone(new Rectangle(x0, y0, x1 - x0, y1 - y0), b.PixelFormat)) c.Save(Path.ChangeExtension(bmp, "png"), System.Drawing.Imaging.ImageFormat.Png);
        }
        File.Delete(bmp);
    }

    static void WriteGuide(int links)
    {
        StringBuilder s = new StringBuilder();
        int pieces = 0; foreach (List<Spot> l in Links.Values) pieces += l.Count;
        s.AppendLine("# " + Title + " guide").AppendLine();
        s.AppendLine(Parts.Count + " unique parts, " + pieces + " pieces, " + Hinges.Count + " joints. Open `" + Title + ".SLDASM`.").AppendLine();
        s.AppendLine(Title == "ProArm" ? Pro.Notes : Lite.Notes);
        s.AppendLine("## Poses (ConfigurationManager tab in SolidWorks)").AppendLine();
        foreach (Pose p in Poses) s.AppendLine("- **" + p.Name + "**: " + p.About);
        s.AppendLine().AppendLine("## Joints").AppendLine().AppendLine("| Joint | Range |").AppendLine("|---|---|");
        foreach (Hinge h in Hinges) s.AppendLine("| " + h.Label + " | " + (h.Max <= 0 ? "turns freely" : (-h.Back) + " to " + h.Max + " degrees") + " |");
        List<string> folders = new List<string>();
        foreach (Part p in Parts) if (!folders.Contains(p.Folder)) folders.Add(p.Folder);
        folders.Sort();
        foreach (string f in folders)
        {
            s.AppendLine().AppendLine("## " + f.Substring(3).Replace('_', ' ')).AppendLine().AppendLine("| Part | Qty | Material | What it does |").AppendLine("|---|---|---|---|");
            foreach (Part p in Parts) if (p.Folder == f) s.AppendLine("| " + p.Name + " | " + p.Qty + " | " + p.Material + " | " + p.About + " |");
        }
        File.WriteAllText(Path.Combine(Root, "GUIDE.md"), s.ToString(), Encoding.UTF8);
    }
}
