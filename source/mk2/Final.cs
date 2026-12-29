// Final tests on the finished Pro arm: settles the pinch grip, measures the gears, bends everything to its limit, takes pictures.
using System;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;

static partial class Core
{
    static Dictionary<string, double> ClashList(IModelDoc2 top)
    {
        IInterferenceDetectionMgr m = ((IAssemblyDoc)top).InterferenceDetectionManager; m.TreatCoincidenceAsInterference = false; m.TreatSubAssembliesAsComponents = false;
        object[] found = m.GetInterferences() as object[]; Dictionary<string, double> sum = new Dictionary<string, double>();
        if (found != null) foreach (object o in found)
        {
            IInterference it = (IInterference)o; double v = it.Volume * 1e9; List<string> n = new List<string>(); foreach (object c in (object[])it.Components) n.Add(Clean((IComponent2)c)); n.Sort();
            string k = string.Join(" <> ", n.ToArray()); if (n[0].Contains("Tendon") || k.Contains("_Wire_")) continue; sum[k] = (sum.ContainsKey(k) ? sum[k] : 0) + v;
        }
        m.Done(); return sum;
    }
    static double Turn(double[] p, double[] q, int ax)
    { int u = (ax + 1) % 3, v = (ax + 2) % 3; double[] s = new double[3]; for (int k = 0; k < 3; k++) s[k] = p[3 * k] * q[3 * u] + p[3 * k + 1] * q[3 * u + 1] + p[3 * k + 2] * q[3 * u + 2]; return Math.Atan2(s[v], s[u]) * 180 / Math.PI; }

    static void Final()
    {
        int e = 0, w = 0; string file = System.IO.Path.Combine(Root, Title + ".SLDASM");
        IModelDoc2 d = (IModelDoc2)Kit.Sw.OpenDoc6(file, 2, 1, "", ref e, ref w); Kit.Doc = d; IAssemblyDoc a = (IAssemblyDoc)d;
        string home = ((string[])d.GetConfigurationNames())[0]; foreach (string n in (string[])d.GetConfigurationNames()) if (n == "Default") home = n;

        // Open the pinch a little at a time until bone no longer touches bone.
        d.ShowConfiguration2("Grip_Pinch");
        Hinge i1 = Hinges.Find(delegate(Hinge h) { return h.Label == "Index joint 1"; }), op = Hinges.Find(delegate(Hinge h) { return h.Label == "Thumb opposition"; });
        DimNamed(d, op.Label + " - bend limit").SetSystemValue3(Rad(op, 104), 1, null);
        bool ok = false;
        for (double bend = 60.5; bend >= 50 && !ok; bend -= 1.5)
        {
            DimNamed(d, i1.Label + " - bend limit").SetSystemValue3(Rad(i1, bend), 1, null); d.ForceRebuild3(false);
            Dictionary<string, double> c = ClashList(d); double pads = 0, hard = 0;
            foreach (KeyValuePair<string, double> k in c) if (k.Key == "P2_FingertipPad <> P2_FingertipPad") pads = k.Value; else if (k.Key.Contains("Thumb") || k.Key.Contains("Index")) hard += k.Value;
            Console.WriteLine("Pinch, index {0:0.0}: pads pressed {1:0.0} mm3, anything harder touching {2:0.0} mm3", bend, pads, hard);
            ok = hard < 0.5;
        }
        if (!ok) Kit.Problems.Add("pinch still has bone contact");
        Picture(d, "Grip_Pinch", "*Isometric", 7);

        // Gears: turn the elbow in steps and compare with the pinion.
        d.ShowConfiguration2(home); d.ForceRebuild3(false);
        IDimension q = DimNamed(d, "Elbow - bend limit"); Hinge el = Hinges.Find(delegate(Hinge h) { return h.Label == "Elbow"; });
        Func<string, double[]> M = delegate(string n) { return (double[])((IComponent2)a.GetComponentByName(Title + "_" + n + "-1")).Transform2.ArrayData; };
        double f = 0, p = 0, lf = Turn(M("Humerus"), M("Forearm"), 0), lp = Turn(M("Humerus"), M("ElbowPinion"), 0);
        for (int s = 1; s <= 8; s++)
        {
            q.SystemValue = Rad(el, 10 * s); d.EditRebuild3(); double nf = Turn(M("Humerus"), M("Forearm"), 0), np = Turn(M("Humerus"), M("ElbowPinion"), 0);
            f += Math.IEEERemainder(nf - lf, 360); p += Math.IEEERemainder(np - lp, 360); lf = nf; lp = np;
        }
        Console.WriteLine("Elbow turned {0:0.0} degrees, pinion {1:0.0}: ratio {2:0.00}, should be -4.25", f, p, p / f);
        if (Math.Abs(p / f + 4.25) > 0.02) Kit.Problems.Add("elbow gear ratio wrong");

        // Elbow and wrist at their limits, both ways, with the hand open.
        q.SystemValue = Rad(el, 85); Hinge wr = Hinges.Find(delegate(Hinge h) { return h.Label == "Wrist bend"; });
        foreach (double b in new double[] { 50, -50 })
        {
            DimNamed(d, "Wrist bend - bend limit").SystemValue = Rad(wr, b); d.ForceRebuild3(false); int n = 0;
            foreach (KeyValuePair<string, double> k in ClashList(d)) if (k.Value > 0.5) { n++; Console.WriteLine("    {0:0.0} mm3  {1}", k.Value, k.Key); }
            Console.WriteLine("Elbow 85, wrist {0}: {1} clashing pairs", b, n);
        }
        DimNamed(d, "Wrist bend - bend limit").SystemValue = Rad(wr, 0); q.SystemValue = Rad(el, 0); d.ForceRebuild3(false);

        foreach (object[] v in new object[][] { new object[] { "Whole_Arm_Front", "*Front", 1 }, new object[] { "Whole_Arm_Side", "*Right", 4 }, new object[] { "Whole_Arm_Back", "*Back", 2 } }) Picture(d, (string)v[0], (string)v[1], (int)v[2]);
        d.ShowConfiguration2("Service_CoversOff"); Picture(d, "Inside_Front", "*Front", 1); Picture(d, "Inside_Back", "*Back", 2);
        d.ShowConfiguration2(home); d.ForceRebuild3(false); Kit.Look(); Kit.Save(file);
    }
}
