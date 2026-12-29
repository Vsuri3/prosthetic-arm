// A second assembly of the same parts where the joints move.
// Parts that move together become one rigid "link"; links are hinged to each other with mates.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

class Joint
{
    public string Label, ParentLink, ParentPart, ChildLink, ChildPart;
    public double[] At;
    public int Plane = 2;        // 2 = Right plane (axis along X), 1 = Top plane (axis along Y)
    public double Bend = 0;      // largest bend in degrees; 0 means spins freely
}

partial class Arm
{
    static Dictionary<string, List<Place>> Links = new Dictionary<string, List<Place>>();
    static List<Joint> Joints = new List<Joint>();

    static bool Near(double[] a, double[] b) { return Math.Abs(a[0] - b[0]) < 0.2 && Math.Abs(a[1] - b[1]) < 0.2 && Math.Abs(a[2] - b[2]) < 0.2; }

    static Place Only(string name) { return Places.Find(delegate(Place p) { return p.Part.Name == name; }); }

    static void Add(string link, Place p)
    {
        if (!Links.ContainsKey(link)) Links[link] = new List<Place>();
        Links[link].Add(p);
    }

    static void Hinge(string label, string pl, string pp, string cl, string cp, double[] at, int plane, double bend)
    {
        Joint j = new Joint();
        j.Label = label; j.ParentLink = pl; j.ParentPart = pp; j.ChildLink = cl; j.ChildPart = cp; j.At = at; j.Plane = plane; j.Bend = bend;
        Joints.Add(j);
    }

    static void PlanLinks()
    {
        foreach (string l in new string[] { "UpperArm", "Forearm", "Hand" }) Links[l] = new List<Place>();
        List<string> forearmFromOther = new List<string> { "Elbow_ForearmYoke", "Elbow_Gear_30T", "Elbow_GearSpacer",
            "Wrist_Bearing_OuterRace", "Wrist_Bearing_Ball", "Wrist_Pinion_12T", "Wrist_Motor", "Wrist_MotorBracket" };
        Hinge("Elbow", "UpperArm", "Elbow_Axle", "Forearm", "Elbow_Gear_30T", Only("Elbow_Axle").Pos, 2, 85);
        Hinge("Wrist rotation", "Forearm", "Wrist_Bearing_OuterRace", "Hand", "Wrist_Bearing_InnerRace", Only("Wrist_Bearing_InnerRace").Pos, 1, 0);

        // Digits: each joint pin belongs to the bone (or palm) below it.
        string[][] digits = {
            new string[] { "Index_1_Proximal", "Index_2_Middle", "Index_3_Distal" },
            new string[] { "Middle_1_Proximal", "Middle_2_Middle", "Middle_3_Distal" },
            new string[] { "Ring_1_Proximal", "Ring_2_Middle", "Ring_3_Distal" },
            new string[] { "Little_1_Proximal", "Little_2_Middle", "Little_3_Distal" },
            new string[] { "Thumb_1_Proximal", "Thumb_2_Distal" } };
        Dictionary<Place, string> owner = new Dictionary<Place, string>();
        foreach (string[] d in digits)
        {
            string parent = "Hand";
            foreach (string bone in d)
            {
                Place b = Only(bone);
                owner[b] = bone;
                Place pin = Places.Find(delegate(Place p) { return p.Part.Name == "Finger_JointPin" && Near(p.Pos, b.Pos); });
                owner[pin] = parent;
                Hinge(bone + " joint", parent, "Finger_JointPin", bone, bone, b.Pos, 2, bone.StartsWith("Thumb") ? 70 : 85);
                parent = bone;
            }
        }
        // Grip pads ride on whichever bone they sit on: the last bone whose base is below the pad.
        foreach (Place p in Places)
        {
            if (p.Part.Name != "Finger_GripPad") continue;
            bool thumb = p.Rot != I;
            string best = null; double bestY = -1e9;
            foreach (string[] d in digits)
            {
                Place first = Only(d[0]);
                if (thumb != d[0].StartsWith("Thumb")) continue;
                if (!thumb && Math.Abs(first.Pos[0] - p.Pos[0]) > 1) continue;
                foreach (string bone in d)
                {
                    double y = Only(bone).Pos[1];
                    if (y < p.Pos[1] && y > bestY) { bestY = y; best = bone; }
                }
            }
            owner[p] = best;
        }

        foreach (Place p in Places)
        {
            string name = p.Part.Name;
            if (name.EndsWith("ReturnStrap")) continue;   // a one-piece strap cannot bend with the joints
            string link;
            if (owner.ContainsKey(p)) link = owner[p];
            else if (name.StartsWith("Screw_")) link = GroupOf(p) == Groups[4] ? "UpperArm" : GroupOf(p) == Groups[2] ? "Forearm" : "Hand";
            else if (p.Part.Folder == Groups[4]) link = "UpperArm";
            else if (p.Part.Folder == Groups[2] || forearmFromOther.Contains(name)) link = "Forearm";
            else if (p.Part.Folder == Groups[3]) link = "UpperArm";
            else link = "Hand";
            Add(link, p);
        }
    }

    // The Front (0), Top (1), Right (2) plane or the Origin (3) of a component inside the assembly.
    static IFeature Ref(IComponent2 c, int which)
    {
        IFeature f = (IFeature)c.FirstFeature();
        int plane = 0;
        while (f != null)
        {
            string t = f.GetTypeName2();
            if (t == "RefPlane") { if (plane == which) return f; plane++; }
            if (t == "OriginProfileFeature" && which == 3) return f;
            f = (IFeature)f.GetNextFeature();
        }
        throw new Exception("reference not found in " + c.Name2);
    }

    static IComponent2 Child(IComponent2 link, string part, double[] at)
    {
        foreach (object o in (object[])link.GetChildren())
        {
            IComponent2 c = (IComponent2)o;
            string n = c.Name2.Substring(c.Name2.LastIndexOf('/') + 1);
            if (n.Substring(0, n.LastIndexOf('-')) != part) continue;
            double[] m = (double[])c.Transform2.ArrayData;
            if (Near(new double[] { m[9] * 1000, m[10] * 1000, m[11] * 1000 }, at)) return c;
        }
        throw new Exception(part + " not found in " + link.Name2);
    }

    static IFeature LastMate(IModelDoc2 d)
    {
        IFeature f = (IFeature)d.FirstFeature(), last = null;
        while (f != null)
        {
            if (f.GetTypeName2() == "MateGroup")
                for (IFeature s = (IFeature)f.GetFirstSubFeature(); s != null; s = (IFeature)s.GetNextSubFeature()) last = s;
            f = (IFeature)f.GetNextFeature();
        }
        return last;
    }

    static IFeature Mate(IModelDoc2 d, IFeature a, IFeature b, int type, bool flip, double angle, double lo, double hi, string name)
    {
        d.ClearSelection2(true);
        bool s1 = a.Select2(false, 1), s2 = b.Select2(true, 1);
        int err = 0;
        object m = ((IAssemblyDoc)d).AddMate5(type, (int)swMateAlign_e.swMateAlignCLOSEST, flip, 0, 0, 0, 1, 1,
            angle, hi, lo, false, false, 0, out err);
        d.ClearSelection2(true);
        if (m == null || err != 1) { Kit.Problems.Add(name + ": mate failed (selected " + s1 + "/" + s2 + ", error " + err + ")"); return null; }
        IFeature f = LastMate(d);
        f.Name = name;
        return f;
    }

    // The round face of a part whose centreline runs through the part's origin along its local X or Y.
    static IEntity RoundFace(IComponent2 c, int axis)
    {
        object info;
        foreach (object b in (object[])c.GetBodies3((int)swBodyType_e.swSolidBody, out info))
            foreach (object o in (object[])((IBody2)b).GetFaces())
            {
                ISurface s = (ISurface)((IFace2)o).GetSurface();
                if (!s.IsCylinder()) continue;
                double[] p = (double[])s.CylinderParams;
                if (Math.Abs(p[3 + axis]) < 0.999) continue;
                double off = 0;
                for (int i = 0; i < 3; i++) if (i != axis) off += Math.Abs(p[i]);
                if (off < 1e-6) return (IEntity)o;
            }
        throw new Exception("no round face on " + c.Name2);
    }

    static void Concentric(IModelDoc2 d, IEntity a, IEntity b, string name)
    {
        d.ClearSelection2(true);
        ISelectData sd = (ISelectData)((ISelectionMgr)d.SelectionManager).CreateSelectData();
        sd.Mark = 1;
        bool s1 = a.Select4(false, (SelectData)sd), s2 = b.Select4(true, (SelectData)sd);
        int err = 0;
        object m = ((IAssemblyDoc)d).AddMate5((int)swMateType_e.swMateCONCENTRIC, (int)swMateAlign_e.swMateAlignCLOSEST,
            false, 0, 0, 0, 1, 1, 0, 0, 0, false, false, 0, out err);
        d.ClearSelection2(true);
        if (m == null || err != 1) { Kit.Problems.Add(name + ": mate failed (selected " + s1 + "/" + s2 + ", error " + err + ")"); return; }
        LastMate(d).Name = name;
    }

    // Distance in mm between the origins of two components: zero when a joint has stayed together.
    static double Gap(IComponent2 a, IComponent2 b)
    {
        double[] m = (double[])a.Transform2.ArrayData, n = (double[])b.Transform2.ArrayData;
        double s = 0;
        for (int i = 9; i < 12; i++) s += (m[i] - n[i]) * (m[i] - n[i]);
        return Math.Sqrt(s) * 1000;
    }

    static IDimension AngleOf(IFeature mate) { return (IDimension)((IDisplayDimension)mate.GetFirstDisplayDimension()).GetDimension2(0); }

    // z part of the direction the child's own +Y axis points: positive means bent toward the palm side.
    static double Forward(IComponent2 c) { return ((double[])c.Transform2.ArrayData)[5]; }

    static void MakeMovable()
    {
        PlanLinks();
        string dir = Path.Combine(Root, "Movable");
        Directory.CreateDirectory(dir);
        Dictionary<string, string> files = new Dictionary<string, string>();
        List<string> order = new List<string> { "UpperArm", "Forearm", "Hand" };
        foreach (string k in Links.Keys) if (!order.Contains(k)) order.Add(k);

        foreach (string link in order)
        {
            Kit.Current = link;
            foreach (Place p in Links[link]) Open(p.Part.Path, (int)swDocumentTypes_e.swDocPART);
            IModelDoc2 d = NewAssembly();
            foreach (Place p in Links[link]) Insert(d, p.Part.Path, p.Pos, p.Rot);
            int got = ((IAssemblyDoc)d).GetComponentCount(true);
            if (got != Links[link].Count) Kit.Problems.Add(link + ": has " + got + " pieces, expected " + Links[link].Count);
            d.ForceRebuild3(false);
            files[link] = Path.Combine(dir, "Link_" + link + ".SLDASM");
            Kit.Save(files[link]);
            Console.WriteLine("Link {0}: {1} pieces", link, got);
            Kit.Sw.CloseDoc(d.GetTitle());
        }
        if (Kit.Problems.Count > 0) return;

        foreach (string link in order) Open(files[link], (int)swDocumentTypes_e.swDocASSEMBLY);
        IModelDoc2 top = NewAssembly();
        IAssemblyDoc asm = (IAssemblyDoc)top;
        foreach (string link in order) Insert(top, files[link], new double[] { 0, 0, 0 }, I);
        Dictionary<string, IComponent2> comps = new Dictionary<string, IComponent2>();
        foreach (object o in (object[])asm.GetComponents(true))
        {
            IComponent2 c = (IComponent2)o;
            string n = c.Name2.Substring(0, c.Name2.LastIndexOf('-')).Substring(5);
            comps[n] = c;
            if (n == "UpperArm") continue;   // the shoulder end stays put
            top.ClearSelection2(true); c.Select4(false, null, false); asm.UnfixComponent();
        }

        Dictionary<Joint, IFeature> limits = new Dictionary<Joint, IFeature>();
        // Find both ends of every joint while the arm is still straight.
        List<IComponent2[]> ends = new List<IComponent2[]>();
        foreach (Joint j in Joints)
            ends.Add(new IComponent2[] { Child(comps[j.ParentLink], j.ParentPart, j.At), Child(comps[j.ChildLink], j.ChildPart, j.At) });
        for (int n = 0; n < Joints.Count; n++)
        {
            Joint j = Joints[n];
            Kit.Current = j.Label;
            IComponent2 pc = ends[n][0], cc = ends[n][1];
            int axis = j.Plane == 1 ? 1 : 0;
            Concentric(top, RoundFace(pc, axis), RoundFace(cc, axis), j.Label + " - pivot");
            Mate(top, Ref(pc, j.Plane), Ref(cc, j.Plane), (int)swMateType_e.swMateCOINCIDENT, false, 0, 0, 0, j.Label + " - hinge axis");
            if (j.Bend <= 0) continue;
            // 90 degrees between the child's long axis and the palm direction is straight; smaller is bent.
            double rest = Math.PI / 2, lo = (90 - j.Bend) * Math.PI / 180;
            IFeature m = Mate(top, Ref(pc, 0), Ref(cc, 1), (int)swMateType_e.swMateANGLE, false, rest, lo, rest, j.Label + " - bend limit");
            if (m == null) continue;
            AngleOf(m).SystemValue = 45 * Math.PI / 180;
            top.EditRebuild3();
            if (Forward(cc) < 0.3)
            {
                top.ClearSelection2(true); m.Select2(false, 0); top.Extension.DeleteSelection2(0);
                top.EditRebuild3();
                m = Mate(top, Ref(pc, 0), Ref(cc, 1), (int)swMateType_e.swMateANGLE, true, rest, lo, rest, j.Label + " - bend limit");
                if (m == null) continue;
                AngleOf(m).SystemValue = 45 * Math.PI / 180;
                top.EditRebuild3();
            }
            double f = Forward(cc);
            Console.WriteLine("{0}: set to 45 degrees, long axis now points {1:0.00} toward the palm side{2}", j.Label, f, f > 0.3 ? "" : "  <-- WRONG");
            if (f <= 0.3) Kit.Problems.Add(j.Label + ": did not bend toward the palm side");
            AngleOf(m).SystemValue = rest;
            top.EditRebuild3();
            limits[j] = m;
        }

        // Pose every joint half bent for a picture, then straighten again.
        foreach (IFeature m in limits.Values) AngleOf(m).SystemValue = 55 * Math.PI / 180;
        top.ForceRebuild3(false);
        double worst = 0;
        foreach (IComponent2[] pair in ends) worst = Math.Max(worst, Gap(pair[0], pair[1]));
        Console.WriteLine("Posed with every joint bent. Largest joint separation: {0:0.000} mm", worst);
        if (worst > 0.1) Kit.Problems.Add("a joint came apart when bent: " + worst + " mm");
        top.ShowNamedView2("*Right", 4); top.ViewZoomtofit2();
        string bmp = Path.Combine(dir, "bent_pose.bmp");
        top.SaveBMP(bmp, 1200, 1200);
        using (Bitmap b = new Bitmap(bmp)) b.Save(Path.Combine(dir, "bent_pose.png"), System.Drawing.Imaging.ImageFormat.Png);
        File.Delete(bmp);
        foreach (IFeature m in limits.Values) AngleOf(m).SystemValue = Math.PI / 2;
        top.ForceRebuild3(false);
        foreach (KeyValuePair<Joint, IFeature> k in limits)
        {
            bool warn;
            int code = k.Value.GetErrorCode2(out warn);
            if (code != 0) Kit.Problems.Add(k.Key.Label + ": mate reports error " + code);
        }
        Kit.Look();
        Kit.Current = "movable assembly";
        Kit.Save(Path.Combine(Root, "ProstheticArm_Movable.SLDASM"));
        Console.WriteLine("Joints: " + Joints.Count);
    }
}
