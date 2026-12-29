// Detail tools for the Mk2 arms: wires, real threads, true (involute) gears, motors, circuit boards, rounded edges.
using System;
using System.Collections.Generic;
using System.Text;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

class WireInfo { public string Name, From, To, Signal, Gauge, Color; public double[] Start, End; public double Length, Rad; public List<double[]> Path = new List<double[]>(); }

static partial class Core
{
    public static List<WireInfo> Wires = new List<WireInfo>();
    public static double[] Black = { 0.10, 0.10, 0.11 }, Yellow = { 0.95, 0.80, 0.12 }, Blue = { 0.15, 0.35, 0.85 }, Violet = { 0.55, 0.25, 0.70 }, Grey = { 0.50, 0.50, 0.52 };
    static string ColorName(double[] c)
    { return c == Red ? "red" : c == Black ? "black" : c == Yellow ? "yellow" : c == Blue ? "blue" : c == Green ? "green" : c == Violet ? "violet" : c == Orange ? "orange" : c == Grey ? "grey" : c == White ? "white" : "other"; }

    static IFeature LastOf(string type)
    { IFeature r = null; for (IFeature f = (IFeature)Kit.Doc.FirstFeature(); f != null; f = (IFeature)f.GetNextFeature()) if (f.GetTypeName2() == type) r = f; return r; }

    static double[] Sub(double[] a, double[] b) { return new double[] { a[0] - b[0], a[1] - b[1], a[2] - b[2] }; }
    static double[] Mix(double[] a, double[] d, double t) { return new double[] { a[0] + d[0] * t, a[1] + d[1] * t, a[2] + d[2] * t }; }
    static double Len(double[] a) { return Math.Sqrt(a[0] * a[0] + a[1] * a[1] + a[2] * a[2]); }

    // Corner points become smooth bends of about radius r, sampled densely enough for a clean curve.
    static List<double[]> Smooth(double[] p, double r)
    {
        int n = p.Length / 3; List<double[]> q = new List<double[]>(), o = new List<double[]>();
        for (int i = 0; i < n; i++) q.Add(new double[] { p[3 * i], p[3 * i + 1], p[3 * i + 2] });
        List<double[]> key = new List<double[]>(); key.Add(q[0]);
        for (int i = 1; i < n - 1; i++)
        {
            double[] a = Sub(q[i - 1], q[i]), b = Sub(q[i + 1], q[i]); double la = Len(a), lb = Len(b);
            double cut = Math.Min(r, Math.Min(la, lb) * 0.45);
            for (int k = 0; k <= 4; k++)
            {
                double t = k / 4.0; double[] s = Mix(q[i], a, cut / la), e = Mix(q[i], b, cut / lb);
                double u = (1 - t) * (1 - t), v = 2 * t * (1 - t), w = t * t;
                key.Add(new double[] { u * s[0] + v * q[i][0] + w * e[0], u * s[1] + v * q[i][1] + w * e[1], u * s[2] + v * q[i][2] + w * e[2] });
            }
        }
        key.Add(q[n - 1]);
        o.Add(key[0]);
        for (int i = 1; i < key.Count; i++)
        {
            double[] d = Sub(key[i], key[i - 1]); double l = Len(d); if (l < 0.05) continue;
            if (l > 4) o.Add(Mix(key[i - 1], d, 0.8 / l));   // points just inside each straight stop the curve bulging past corners
            int k = Math.Max(1, (int)Math.Ceiling(l / 5)); for (int j = 1; j < k; j++) o.Add(Mix(key[i - 1], d, (double)j / k));
            if (l > 4) o.Add(Mix(key[i - 1], d, 1 - 0.8 / l)); o.Add(key[i]);
        }
        return o;
    }

    public static void Tube(string name, double rad, double bend, double[] pts)
    {
        IModelDoc2 d = Kit.Doc;
        List<double[]> s = Smooth(pts, bend); double[] m = new double[s.Count * 3];
        for (int i = 0; i < s.Count; i++) for (int k = 0; k < 3; k++) m[3 * i + k] = s[i][k] / 1000;
        d.ClearSelection2(true);
        d.SketchManager.Insert3DSketch(true); d.SketchManager.AddToDB = true;
        object sp = s.Count == 2 ? (object)d.SketchManager.CreateLine(m[0], m[1], m[2], m[3], m[4], m[5]) : d.SketchManager.CreateSpline2(m, false);
        d.SketchManager.AddToDB = false; d.SketchManager.Insert3DSketch(true);
        IFeature k3 = LastOf("3DProfileFeature");
        IFeature f = null;
        if (sp != null && k3 != null)
        {
            k3.Name = name + " route"; d.ClearSelection2(true); k3.Select2(false, 4);
            f = (IFeature)d.FeatureManager.InsertProtrusionSwept4(false, false, 0, false, false, 0, 0, false, 0, 0, 0, 0, true, true, true, 0, true, true, 2 * rad / 1000, 0);
        }
        if (f == null) Kit.Problems.Add(Kit.Current + ": wire sweep failed"); else f.Name = name;
    }

    // A wire or tube drawn in place. dy shifts it with the section it belongs to.
    public static Part Wire(string folder, string link, string name, string from, string to, string signal, string gauge, double rad, double[] col, double dy, params double[] pts)
    {
        Part p = Def(folder, name, gauge.Contains("hose") ? Sil : "PVC Rigid", col, signal + ": " + from + " to " + to + ".", delegate { Tube("Wire", rad, Math.Max(1.2, rad * 2.2), pts); });
        Put(link, p, 0, dy, 0);
        WireInfo w = new WireInfo(); w.Name = name; w.From = from; w.To = to; w.Signal = signal; w.Gauge = gauge; w.Color = ColorName(col); w.Rad = rad;
        List<double[]> path = Smooth(pts, Math.Max(1.2, rad * 2.2)); for (int i = 1; i < path.Count; i++) w.Length += Len(Sub(path[i], path[i - 1]));
        w.Start = new double[] { pts[0], pts[1] + dy, pts[2] }; w.End = new double[] { pts[pts.Length - 3], pts[pts.Length - 2] + dy, pts[pts.Length - 1] }; Wires.Add(w);
        return p;
    }
    // Cable sections inside finger bones are plain parts; this records them for the electrical check.
    public static List<WireInfo> Traces = new List<WireInfo>();
    public static void Trace(string name, string from, string to, string gauge, params double[][] p)
    { WireInfo w = new WireInfo(); w.Name = name; w.From = from; w.To = to; w.Gauge = gauge; w.Start = p[0]; w.End = p[p.Length - 1]; for (int i = 1; i < p.Length; i++) w.Length += Len(Sub(p[i], p[i - 1])); w.Path.AddRange(p); w.Rad = 0.4; Traces.Add(w); }
    static void WireTable(StringBuilder s)
    {
        s.AppendLine().AppendLine("## Wiring").AppendLine().AppendLine("Gauges are starting assumptions for a prototype, not the result of a current calculation. Check them against real motor data.").AppendLine();
        s.AppendLine("| Wire | From | To | Carries | Size | Colour |").AppendLine("|---|---|---|---|---|---|");
        foreach (WireInfo w in Wires) s.AppendLine("| " + w.Name + " | " + w.From + " | " + w.To + " | " + w.Signal + " | " + w.Gauge + " | " + w.Color + " |");
    }

    // Cuts a real helical thread into a rod standing on Y.
    public static void Thread(double y0, double y1, double r, double pitch, double wire)
    {
        IModelDoc2 d = Kit.Doc;
        Kit.Plain(Pl.Top, y0, delegate { Kit.Circ(0, 0, r); });
        d.InsertHelix(false, true, false, false, 0, (y1 - y0) / 1000, pitch / 1000, (y1 - y0) / pitch, 0, 0);
        IFeature h = LastOf("Helix"); object q = null;
        if (h != null) { h.Name = "Thread path"; d.ClearSelection2(true); h.Select2(false, 4); q = d.FeatureManager.InsertCutSwept5(false, false, 0, false, false, 0, 0, false, 0, 0, 0, 0, true, true, 0, true, false, false, false, true, wire / 1000, 0); }
        if (q == null) Kit.Problems.Add(Kit.Current + ": thread failed"); else ((IFeature)q).Name = "Helical thread";
    }

    // Rounds every straight or curved edge whose two ends (mm) pass the test. Cosmetic: a refusal is only noted.
    public static List<string> Notes = new List<string>();
    public static void Soften(string name, double r, Func<double[], double[], bool> pick)
    {
        IModelDoc2 d = Kit.Doc; d.ClearSelection2(true); int n = 0;
        SelectData sd = (SelectData)((ISelectionMgr)d.SelectionManager).CreateSelectData(); sd.Mark = 1;
        foreach (object b in (object[])((IPartDoc)d).GetBodies2(0, true)) foreach (object o in (object[])((IBody2)b).GetEdges())
        {
            IVertex s = (IVertex)((IEdge)o).GetStartVertex(), e = (IVertex)((IEdge)o).GetEndVertex();
            if (s == null || e == null) continue;
            double[] p = (double[])s.GetPoint(), q = (double[])e.GetPoint();
            for (int i = 0; i < 3; i++) { p[i] *= 1000; q[i] *= 1000; }
            if (pick(p, q) && ((IEntity)o).Select4(true, sd)) n++;
        }
        IFeature f = n == 0 ? null : (IFeature)d.FeatureManager.FeatureFillet3(195, r / 1000, 0, 0, 0, 0, 0, null, null, null, null, null, null, null);
        if (f == null) { Notes.Add(Kit.Current + ": rounding skipped (" + name + ", " + n + " edges)"); Console.WriteLine("   note: " + Notes[Notes.Count - 1]); }
        else f.Name = name;
        d.ClearSelection2(true);
    }
    public static bool Is(double a, double b) { return Math.Abs(a - b) < 0.02; }
    // The four upright edges of a block drawn on the Front plane.
    public static void SoftBox(double r) { Soften("Rounded corners", r, delegate(double[] p, double[] q) { return Is(p[0], q[0]) && Is(p[1], q[1]) && !Is(p[2], q[2]); }); }

    // Gear with true involute flanks at 20 degrees, 0.05 mm backlash per side, and optional lightening holes.
    public static Part Involute(string f, string name, string mat, string about, int n, double m, double phase, double half, double bore, bool aboutY, int holes = 0, double holeAt = 0, double holeR = 0)
    {
        return Def(f, name, mat, Gold, about, delegate
        {
            double rp = m * n / 2.0, rb = rp * Math.Cos(20 * Math.PI / 180), ro = rp + m, rr = rp - 1.25 * m, i20 = Math.Tan(20 * Math.PI / 180) - 20 * Math.PI / 180;
            List<double> pts = new List<double>();
            for (int k = 0; k < n; k++)
            {
                double c = phase * Math.PI / 180 + 2 * Math.PI * k / n; List<double[]> side = new List<double[]>();
                double r0 = Math.Max(rb, rr);
                Func<double, double> hw = delegate(double r) { double al = Math.Acos(Math.Min(1, rb / r)); return Math.PI / (2 * n) - 0.05 / rp + i20 - (Math.Tan(al) - al); };
                if (rr < rb) side.Add(new double[] { rr, hw(rb) });
                for (int j = 0; j <= 4; j++) { double r = r0 + (ro - r0) * j / 4.0; side.Add(new double[] { r, Math.Max(0.01, hw(r)) }); }
                foreach (double[] s in side) { pts.Add(s[0] * Math.Cos(c - s[1])); pts.Add(s[0] * Math.Sin(c - s[1])); }
                for (int j = side.Count - 1; j >= 0; j--) { pts.Add(side[j][0] * Math.Cos(c + side[j][1])); pts.Add(side[j][0] * Math.Sin(c + side[j][1])); }
            }
            Pl pl = aboutY ? Pl.Top : Pl.Right;
            Kit.Boss(n + " involute teeth, module " + m, pl, -half, half, delegate { Kit.Poly(pts.ToArray()); });
            Kit.Thru("Bore", pl, delegate { Kit.Circ(0, 0, bore); });
            if (holes > 0) Kit.Thru("Lightening holes", pl, delegate { for (int k = 0; k < holes; k++) Kit.Circ(holeAt * Math.Cos(2 * Math.PI * (k + 0.5) / holes), holeAt * Math.Sin(2 * Math.PI * (k + 0.5) / holes), holeR); });
        });
    }

    // Gearmotor along Y, origin at the middle of the gear it drives: can, gearbox joint, D-shaft, terminals, hollow inside.
    public static Part GearMotor(string f, string name, string about, double rc, double len, double gap, double rs, double up)
    {
        return Def(f, name, Mot, Dark, about + " Outside is detailed; the windings inside are left as a hollow.", delegate
        {
            double lo = -gap - len, j = -gap - len * 0.42;
            List<double> p = new List<double> { 0, lo, rc - 0.7, lo, rc, lo + 0.7, rc, j, rc - 0.5, j, rc - 0.5, j + 0.6, rc, j + 0.6, rc, -gap };
            if (up > -gap + 0.1) p.AddRange(new double[] { rs, -gap, rs, up, 0, up }); else p.AddRange(new double[] { 0, -gap });
            Turned("Can, gearbox and shaft", 360, p.ToArray());
            Kit.Boss("Terminals", Pl.Top, lo - 1.6, lo, delegate { double t = rc * 0.45; Kit.Rect(t - 0.6, -0.3, t + 0.6, 0.3); Kit.Rect(-t - 0.6, -0.3, -t + 0.6, 0.3); });
            if (up > -gap + 2.5) Kit.Cut("D flat on the shaft", Pl.Top, -gap + 1, up + 1, delegate { Kit.Rect(rs * 0.7, -rs - 1, rs + 1, rs + 1); });
            double w = Math.Max(1, rc * 0.2), a = lo + 1.5, b = j - 1; if (b - a > 3)
                Kit.Revolve("Hollow for windings", Pl.Front, 360, true, delegate { Kit.Poly(rc * 0.35, a, rc - w, a, rc - w, b, rc * 0.35, b); Kit.Axis(0, a - 1, 0, b + 1); });
        });
    }

    // Circuit board drawn on a plane: outline u0,v0..u1,v1, thickness t0..t1. Each component is {u0,v0,u1,v1,height}; side +1 mounts on t1, -1 on t0.
    public static void Board(Pl pl, double u0, double v0, double u1, double v1, double t0, double t1, int side, params double[][] parts)
    {
        Kit.Boss("Fibreglass board", pl, t0, t1, delegate { Kit.Rect(u0, v0, u1, v1); });
        List<double> hs = new List<double>(); foreach (double[] c in parts) if (!hs.Contains(c[4])) hs.Add(c[4]);
        foreach (double h in hs)
            Kit.Boss("Components " + h + " mm tall", pl, side > 0 ? t1 : t0 - h, side > 0 ? t1 + h : t0, delegate { foreach (double[] c in parts) if (c[4] == h) Kit.Rect(c[0], c[1], c[2], c[3]); });
    }
    public static double[] C(double a, double b, double c, double d, double h) { return new double[] { a, b, c, d, h }; }
}
