// SwKit: the small set of SolidWorks operations every part in this arm is made from.
// All lengths passed in are millimetres; SolidWorks itself works in metres.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

// Front = XY plane (normal Z), Top = XZ plane (normal Y), Right = YZ plane (normal X).
public enum Pl { Front, Top, Right }

public static class Kit
{
    public static ISldWorks Sw;
    public static IModelDoc2 Doc;
    static Pl plane;
    public static List<string> Problems = new List<string>();
    public static string Current = "";

    public static void Connect()
    {
        Sw = (ISldWorks)Marshal.GetActiveObject("SldWorks.Application");
        Sw.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swInputDimValOnCreate, false);
    }

    static double M(double mm) { return mm / 1000.0; }

    public static void NewPart()
    {
        string t = Sw.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplatePart);
        Doc = (IModelDoc2)Sw.NewDocument(t, 0, 0, 0);
        if (Doc == null) throw new Exception("Could not create a new part");
    }

    static IFeature RefPlane(int index)
    {
        IFeature f = (IFeature)Doc.FirstFeature();
        int n = 0;
        while (f != null)
        {
            if (f.GetTypeName2() == "RefPlane") { if (n == index) return f; n++; }
            f = (IFeature)f.GetNextFeature();
        }
        throw new Exception("Reference plane not found");
    }

    static void Begin(Pl p)
    {
        plane = p;
        Doc.ClearSelection2(true);
        RefPlane((int)p).Select2(false, 0);
        Doc.SketchManager.InsertSketch(true);
        Doc.SketchManager.AddToDB = true;
        toSketch = (double[])((ISketch)Doc.SketchManager.ActiveSketch).ModelToSketchTransform.ArrayData;
    }

    // (u,v) are model coordinates in the sketch plane: Front=(x,y), Top=(x,z), Right=(z,y).
    static double[] S(double u, double v)
    {
        double[] m = plane == Pl.Front ? new double[] { M(u), M(v), 0 }
                   : plane == Pl.Top ? new double[] { M(u), 0, M(v) }
                   : new double[] { 0, M(v), M(u) };
        double[] t = toSketch, r = new double[3];
        for (int i = 0; i < 3; i++) r[i] = m[0] * t[i] + m[1] * t[3 + i] + m[2] * t[6 + i] + t[9 + i];
        return r;
    }
    static double[] toSketch;   // read once per sketch, which is much faster than asking for every point

    public static void Line(double u1, double v1, double u2, double v2)
    {
        double[] a = S(u1, v1), b = S(u2, v2);
        if (Doc.SketchManager.CreateLine(a[0], a[1], 0, b[0], b[1], 0) == null) Note("line failed");
    }

    public static void Poly(params double[] p)
    {
        int n = p.Length / 2;
        for (int i = 0; i < n; i++) { int j = (i + 1) % n; Line(p[2 * i], p[2 * i + 1], p[2 * j], p[2 * j + 1]); }
    }

    // An open chain of lines, for finishing a profile that already has other edges.
    public static void Poly2(params double[] p)
    {
        for (int i = 0; i + 3 < p.Length; i += 2) Line(p[i], p[i + 1], p[i + 2], p[i + 3]);
    }

    public static void Rect(double u1, double v1, double u2, double v2) { Poly(u1, v1, u2, v1, u2, v2, u1, v2); }

    public static void Circ(double u, double v, double r)
    {
        double[] c = S(u, v);
        if (Doc.SketchManager.CreateCircleByRadius(c[0], c[1], 0, M(r)) == null) Note("circle failed");
    }

    // Arc from (u1,v1) to (u2,v2) passing through (um,vm).
    public static void Arc(double u1, double v1, double um, double vm, double u2, double v2)
    {
        double[] a = S(u1, v1), m = S(um, vm), b = S(u2, v2);
        if (Doc.SketchManager.Create3PointArc(a[0], a[1], 0, b[0], b[1], 0, m[0], m[1], 0) == null) Note("arc failed");
    }

    public static void Axis(double u1, double v1, double u2, double v2)
    {
        double[] a = S(u1, v1), b = S(u2, v2);
        Doc.SketchManager.CreateCenterLine(a[0], a[1], 0, b[0], b[1], 0);
    }

    static void Note(string s) { Problems.Add(Current + ": " + s); Console.WriteLine("   !! " + s); }

    static void Finish(IFeature f, string name)
    {
        if (f == null)
        {
            Note("feature failed: " + name);
            Doc.SketchManager.AddToDB = false;
            if (Doc.SketchManager.ActiveSketch != null) Doc.SketchManager.InsertSketch(true);
            return;
        }
        f.Name = name;
        Doc.SketchManager.AddToDB = false;
    }

    // Solid added between coordinates a and b measured along the plane's normal (a < b).
    public static void Boss(string name, Pl p, double a, double b, Action draw)
    {
        Begin(p); draw();
        bool both = a < 0 && b > 0;
        bool neg = b <= 0;
        double d1 = both ? b : b - a;
        double d2 = both ? -a : 0;
        double off = both ? 0 : (neg ? -b : a);
        int t0 = (!both && off > 0) ? (int)swStartConditions_e.swStartOffset : (int)swStartConditions_e.swStartSketchPlane;
        IFeature f = (IFeature)Doc.FeatureManager.FeatureExtrusion3(!both, false, neg, 0, 0, M(d1), M(d2),
            false, false, false, false, 0, 0, false, false, false, false, true, false, true, t0, M(off), neg);
        Finish(f, name);
    }

    // Material removed between coordinates a and b along the plane's normal.
    public static void Cut(string name, Pl p, double a, double b, Action draw)
    {
        Begin(p); draw();
        bool both = a < 0 && b > 0;
        bool neg = b <= 0;
        double d1 = both ? b : b - a;
        double d2 = both ? -a : 0;
        double off = both ? 0 : (neg ? -b : a);
        int t0 = (!both && off > 0) ? (int)swStartConditions_e.swStartOffset : (int)swStartConditions_e.swStartSketchPlane;
        // A cut's default direction is the reverse of a boss, so the direction flag is inverted.
        bool dir = both ? true : !neg;
        IFeature f = (IFeature)Doc.FeatureManager.FeatureCut4(!both, false, dir, 0, 0, M(d1), M(d2),
            false, false, false, false, 0, 0, false, false, false, false, false, false, true, false, false, false,
            t0, M(off), neg, false);
        Finish(f, name);
    }

    public static void Thru(string name, Pl p, Action draw) { Cut(name, p, -700, 700, draw); }

    // Spin a closed profile around the centreline drawn with Axis().
    public static void Revolve(string name, Pl p, double degrees, bool cut, Action draw)
    {
        Begin(p); draw();
        bool mid = degrees < 359;
        IFeature f = (IFeature)Doc.FeatureManager.FeatureRevolve2(true, true, false, cut, false, false,
            mid ? (int)swEndConditions_e.swEndCondMidPlane : 0, 0, degrees * Math.PI / 180.0, 0,
            false, false, 0, 0, 0, 0, 0, true, false, true);
        Finish(f, name);
    }

    public static double[] BodyBox(out int bodies)
    {
        object[] bs = (object[])((IPartDoc)Doc).GetBodies2((int)swBodyType_e.swSolidBody, true);
        bodies = bs == null ? 0 : bs.Length;
        double[] box = { 1e9, 1e9, 1e9, -1e9, -1e9, -1e9 };
        if (bs == null) return box;
        foreach (object o in bs)
        {
            double[] b = (double[])((IBody2)o).GetBodyBox();
            for (int i = 0; i < 3; i++) { box[i] = Math.Min(box[i], b[i] * 1000); box[i + 3] = Math.Max(box[i + 3], b[i + 3] * 1000); }
        }
        return box;
    }

    public static void Look()
    {
        Doc.ShowNamedView2("*Isometric", 7);
        Doc.ViewZoomtofit2();
    }

    public static bool Save(string path)
    {
        int e = 0, w = 0;
        bool ok = Doc.Extension.SaveAs3(path, 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e, ref w);
        if (!ok) Note("save failed, error " + e);
        return ok;
    }
}
