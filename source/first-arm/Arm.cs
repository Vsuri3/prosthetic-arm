// The above-elbow tendon-driven prosthetic arm, part by part.
// Arm coordinates (mm): +Y runs from shoulder to fingertips, +X is the thumb side, +Z is the palm side.
// Y = 0 is the wrist face of the hand.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

class PartDef
{
    public string Folder, Name, Material, About;
    public double[] Color;
    public Action Build;
    public int Qty;
    public string Size = "";
    public string Path { get { return System.IO.Path.Combine(Arm.Root, Folder, Name + ".SLDPRT"); } }
}

class Place
{
    public PartDef Part;
    public double[] Pos, Rot;
}

partial class Arm
{
    public static string Root = @"C:\Users\vansh_suri\ProstheticArm";
    static List<PartDef> Parts = new List<PartDef>();
    static List<Place> Places = new List<Place>();

    // Colours
    static double[] Shell = { 0.85, 0.86, 0.88 }, Frame = { 0.55, 0.60, 0.66 }, Dark = { 0.18, 0.19, 0.22 },
        Steel = { 0.72, 0.74, 0.76 }, Soft = { 0.16, 0.36, 0.55 }, Gold = { 0.78, 0.62, 0.22 },
        Green = { 0.10, 0.45, 0.22 }, Red = { 0.72, 0.16, 0.14 }, Skin = { 0.20, 0.55, 0.62 };

    // Rotations: where the part's own X, Y and Z axes point once placed.
    static double[] I = { 1, 0, 0, 0, 1, 0, 0, 0, 1 };
    static double[] FlipZ180 = { -1, 0, 0, 0, -1, 0, 0, 0, 1 };
    static double[] FlipY180 = { -1, 0, 0, 0, 1, 0, 0, 0, -1 };
    static double[] YtoPlusZ = { 1, 0, 0, 0, 0, 1, 0, -1, 0 };
    static double[] YtoMinusZ = { 1, 0, 0, 0, 0, -1, 0, 1, 0 };
    static double[] YtoMinusX = { 0, 1, 0, -1, 0, 0, 0, 0, 1 };

    static PartDef Def(string folder, string name, string material, double[] color, string about, Action build)
    {
        PartDef p = new PartDef();
        p.Folder = folder; p.Name = name; p.Material = material; p.Color = color; p.About = about; p.Build = build;
        Parts.Add(p);
        return p;
    }

    static void Put(PartDef p, double x, double y, double z) { Put(p, x, y, z, I); }
    static void Put(PartDef p, double x, double y, double z, double[] rot)
    {
        Place pl = new Place();
        pl.Part = p; pl.Pos = new double[] { x, y, z }; pl.Rot = rot;
        Places.Add(pl);
        p.Qty++;
    }

    // ---------- reusable shapes ----------

    // Tube or disc standing along Y.
    static void Disc(string name, double y0, double y1, double rOuter, double rInner)
    {
        Kit.Boss(name, Pl.Top, y0, y1, delegate
        {
            Kit.Circ(0, 0, rOuter);
            if (rInner > 0) Kit.Circ(0, 0, rInner);
        });
    }

    // Solid of revolution about the part's Y axis; profile points are (radius, height).
    static void Turned(string name, double degrees, params double[] pts)
    {
        double lo = 1e9, hi = -1e9;
        for (int i = 1; i < pts.Length; i += 2) { lo = Math.Min(lo, pts[i]); hi = Math.Max(hi, pts[i]); }
        Kit.Revolve(name, Pl.Front, degrees, false, delegate { Kit.Poly(pts); Kit.Axis(0, lo - 1, 0, hi + 1); });
    }

    // Spur gear outline: n teeth of module m, first tooth at 'phase' degrees.
    static void Teeth(int n, double m, double phase)
    {
        double ro = m * (n + 2) / 2.0, rr = m * (n - 2.5) / 2.0, a = 2 * Math.PI / n;
        double[] p = new double[n * 8];
        for (int k = 0; k < n; k++)
        {
            double t = phase * Math.PI / 180.0 + k * a;
            double[] ang = { t - 0.30 * a, t - 0.15 * a, t + 0.15 * a, t + 0.30 * a };
            double[] rad = { rr, ro, ro, rr };
            for (int j = 0; j < 4; j++)
            {
                p[8 * k + 2 * j] = rad[j] * Math.Cos(ang[j]);
                p[8 * k + 2 * j + 1] = rad[j] * Math.Sin(ang[j]);
            }
        }
        Kit.Poly(p);
    }

    // One finger bone. Fork at the bottom (y=0), tongue at the top (y=L) unless it is a fingertip.
    static void Bone(double L, bool tip)
    {
        Kit.Boss("Side profile - rounded knuckles", Pl.Right, -8, 8, delegate
        {
            Kit.Line(-7, 0, -7, L);
            Kit.Arc(-7, L, 0, L + 7, 7, L);
            Kit.Line(7, L, 7, 0);
            Kit.Arc(7, 0, 0, -7, -7, 0);
        });
        Kit.Thru("Fork slot - straddles the tongue below", Pl.Front, delegate { Kit.Rect(-3.6, -9, 3.6, 8); });
        if (!tip)
            Kit.Thru("Tongue - fits inside the next fork", Pl.Front, delegate
            {
                Kit.Rect(3.4, L - 8, 10, L + 9);
                Kit.Rect(-10, L - 8, -3.4, L + 9);
            });
        Kit.Thru("Joint pin holes", Pl.Right, delegate
        {
            Kit.Circ(0, 0, 1.55);
            if (!tip) Kit.Circ(0, L, 1.55);
        });
        Kit.Cut("Tendon channel (palm side)", Pl.Top, -10, tip ? L * 0.55 : L + 10, delegate { Kit.Circ(0, 4.5, 0.8); });
    }

    static PartDef Screw(string name, double length)
    {
        return Def("01_Hand", name, "Alloy Steel", Dark, "Socket head cap screw, M3 x " + length + ". Modelled without thread detail.", delegate
        {
            Turned("Head and shank", 360, 0, -length, 1.5, -length, 1.5, 0, 2.75, 0, 2.75, 3, 0, 3);
            Kit.Cut("Hex key socket", Pl.Top, 1, 4, delegate
            {
                double[] h = new double[12];
                for (int k = 0; k < 6; k++) { h[2 * k] = 1.45 * Math.Cos(k * Math.PI / 3); h[2 * k + 1] = 1.45 * Math.Sin(k * Math.PI / 3); }
                Kit.Poly(h);
            });
        });
    }

    // ---------- program ----------

    static int Main(string[] args)
    {
        Define();
        HashSet<string> redo = new HashSet<string>(args, StringComparer.OrdinalIgnoreCase);
        Kit.Connect();
        Console.WriteLine("{0} unique parts, {1} pieces in total", Parts.Count, Places.Count);
        if (redo.Contains("movable"))
        {
            MakeMovable();
            Console.WriteLine("Problems: " + Kit.Problems.Count);
            foreach (string s in Kit.Problems) Console.WriteLine("  " + s);
            return Kit.Problems.Count == 0 ? 0 : 1;
        }
        if (!redo.Contains("assemble")) BuildParts(redo);
        int code = Kit.Problems.Count;
        if (code == 0) { Assemble(); WriteGuide(); }
        Console.WriteLine("Problems: " + Kit.Problems.Count);
        foreach (string s in Kit.Problems) Console.WriteLine("  " + s);
        return Kit.Problems.Count == 0 ? 0 : 1;
    }

    static void BuildParts(HashSet<string> redo)
    {
        int n = 0;
        foreach (PartDef p in Parts)
        {
            n++;
            if (File.Exists(p.Path) && !redo.Contains(p.Name) && !redo.Contains("all")) continue;
            Kit.Current = p.Name;
            int before = Kit.Problems.Count;
            try
            {
                Kit.NewPart();
                p.Build();
                ((IPartDoc)Kit.Doc).SetMaterialPropertyName2("", "SOLIDWORKS Materials", p.Material);
                string db;
                if (((IPartDoc)Kit.Doc).GetMaterialPropertyName2("", out db) != p.Material) Kit.Problems.Add(p.Name + ": material not applied: " + p.Material);
                Kit.Doc.MaterialPropertyValues = new double[] { p.Color[0], p.Color[1], p.Color[2], 0.4, 0.8, 0.4, 0.3, 0, 0 };
                Kit.Look();
                int bodies; double[] b = Kit.BodyBox(out bodies);
                if (bodies != 1) Kit.Problems.Add(p.Name + ": has " + bodies + " solid bodies, expected 1");
                p.Size = string.Format("{0:0.#} x {1:0.#} x {2:0.#}", b[3] - b[0], b[4] - b[1], b[5] - b[2]);
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(p.Path));
                Kit.Save(p.Path);
                Console.WriteLine("[{0}/{1}] {2}  {3}{4}", n, Parts.Count, p.Name, p.Size, Kit.Problems.Count > before ? "  <-- CHECK" : "");
                if (Kit.Problems.Count == before) Kit.Sw.CloseDoc(Kit.Doc.GetTitle());
                else { Console.WriteLine("Stopping so this can be fixed."); return; }
            }
            catch (Exception ex) { Kit.Problems.Add(p.Name + ": " + ex.Message); return; }
        }
    }
}
