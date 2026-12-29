// Bends every joint to its stop, lists parts that collide, then straightens again. Saves nothing.
using System;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
class FullBend
{
    static void Main()
    {
        Kit.Connect();
        int e = 0, w = 0;
        IModelDoc2 d = (IModelDoc2)Kit.Sw.OpenDoc6(@"C:\Users\vansh_suri\ProstheticArm\ProstheticArm_Movable.SLDASM", 2, 1, "", ref e, ref w);
        Kit.Sw.ActivateDoc3(d.GetTitle(), false, 0, ref e);
        List<IDimension> dims = new List<IDimension>();
        List<string> names = new List<string>();
        for (IFeature f = (IFeature)d.FirstFeature(); f != null; f = (IFeature)f.GetNextFeature())
            if (f.GetTypeName2() == "MateGroup")
                for (IFeature s = (IFeature)f.GetFirstSubFeature(); s != null; s = (IFeature)s.GetNextSubFeature())
                    if (s.Name.EndsWith("bend limit"))
                    {
                        dims.Add((IDimension)((IDisplayDimension)s.GetFirstDisplayDimension()).GetDimension2(0));
                        names.Add(s.Name);
                    }
        Console.WriteLine("bend limits found: " + dims.Count);
        for (int i = 0; i < dims.Count; i++)
            dims[i].SystemValue = (names[i].StartsWith("Thumb") ? 20 : 5) * Math.PI / 180;
        d.ForceRebuild3(false);
        IInterferenceDetectionMgr m = ((IAssemblyDoc)d).InterferenceDetectionManager;
        m.TreatCoincidenceAsInterference = false;
        m.TreatSubAssembliesAsComponents = false;
        object[] found = (object[])m.GetInterferences();
        int small = 0, big = 0;
        if (found != null) foreach (object o in found)
        {
            IInterference it = (IInterference)o;
            double v = it.Volume * 1e9;
            if (v < 0.5) { small++; continue; }
            big++;
            string s = "";
            foreach (object c in (object[])it.Components) { string n = ((IComponent2)c).Name2; s += n.Substring(n.IndexOf('/') + 1) + "  |  "; }
            Console.WriteLine("  {0:0.0} mm3  {1}", v, s);
        }
        m.Done();
        Console.WriteLine("collisions over 0.5 mm3: " + big + ", tiny contacts: " + small);
        for (int i = 0; i < dims.Count; i++) dims[i].SystemValue = Math.PI / 2;
        d.ForceRebuild3(false);
        d.ShowNamedView2("*Isometric", 7);
        d.ViewZoomtofit2();
    }
}
