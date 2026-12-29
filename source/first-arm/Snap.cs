// Takes pictures of the finished arm and proves the clash detector can see a clash. Saves no CAD files.
using System;
using System.Drawing;
using System.IO;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
class Snap
{
    static string dir;
    static void Shot(IModelDoc2 d, string view, int id, string name, int w, int h)
    {
        d.ShowNamedView2(view, id);
        d.ViewZoomtofit2();
        string bmp = Path.Combine(dir, name + ".bmp");
        d.SaveBMP(bmp, w, h);
        using (Bitmap b = new Bitmap(bmp)) b.Save(Path.Combine(dir, name + ".png"), System.Drawing.Imaging.ImageFormat.Png);
        File.Delete(bmp);
    }
    static int Count(IModelDoc2 d, out int n)
    {
        IInterferenceDetectionMgr m = ((IAssemblyDoc)d).InterferenceDetectionManager;
        m.TreatCoincidenceAsInterference = false;
        m.TreatSubAssembliesAsComponents = false;
        object[] f = (object[])m.GetInterferences();
        n = f == null ? 0 : f.Length;
        m.Done();
        return n;
    }
    static void Show(IModelDoc2 d, bool visible)
    {
        object[] cs = (object[])((IAssemblyDoc)d).GetComponents(false);
        foreach (object o in cs)
        {
            IComponent2 c = (IComponent2)o;
            string s = c.Name2.Substring(c.Name2.LastIndexOf('/') + 1);
            if (s.StartsWith("Forearm_Shell") || s.StartsWith("Socket_Shell") || s.StartsWith("Socket_Liner"))
                c.Visible = visible ? 1 : 0;
        }
    }
    static void Main(string[] args)
    {
        dir = args[0];
        Kit.Connect();
        int e = 0, w = 0;
        string path = @"C:\Users\vansh_suri\ProstheticArm\ProstheticArm.SLDASM";
        IModelDoc2 d = (IModelDoc2)Kit.Sw.OpenDoc6(path, 2, 1, "", ref e, ref w);
        Kit.Sw.ActivateDoc3(d.GetTitle(), false, 0, ref e);
        object[] all = (object[])((IAssemblyDoc)d).GetComponents(false);
        int leaf = 0;
        foreach (object o in all) if (((IComponent2)o).Name2.Contains("/")) leaf++;
        Console.WriteLine("pieces in top assembly: " + leaf);
        double[] box = (double[])((IAssemblyDoc)d).GetBox(0);
        Console.WriteLine("size mm: {0:0} x {1:0} x {2:0}", (box[3] - box[0]) * 1000, (box[4] - box[1]) * 1000, (box[5] - box[2]) * 1000);
        int n;
        Console.WriteLine("clashes now: " + Count(d, out n));
        IInterferenceDetectionMgr mg = ((IAssemblyDoc)d).InterferenceDetectionManager;
        mg.TreatCoincidenceAsInterference = false;
        mg.TreatSubAssembliesAsComponents = false;
        object[] found = (object[])mg.GetInterferences();
        if (found != null) foreach (object o in found)
        {
            IInterference it = (IInterference)o;
            string s = "";
            foreach (object c in (object[])it.Components) s += ((IComponent2)c).Name2 + "  |  ";
            Console.WriteLine("   {0:0.######} mm3  {1}", it.Volume * 1e9, s);
        }
        mg.Done();
        if (args.Length > 1) return;

        string rod = @"C:\Users\vansh_suri\ProstheticArm\03_Forearm\Forearm_Spar.SLDPRT";
        Kit.Sw.OpenDoc6(rod, 1, 1, "", ref e, ref w);
        Kit.Sw.ActivateDoc3(d.GetTitle(), false, 0, ref e);
        IComponent2 extra = (IComponent2)((IAssemblyDoc)d).AddComponent5(rod, 0, "", false, "", 0, -0.12, 0);
        Console.WriteLine("planted rod inserted: " + (extra != null) + ", clashes with it: " + Count(d, out n));
        d.ClearSelection2(true);
        extra.Select4(false, null, false);
        d.Extension.DeleteSelection2(0);
        Console.WriteLine("after removing it: " + Count(d, out n));

        Shot(d, "*Front", 1, "front", 800, 1400);
        Shot(d, "*Isometric", 7, "iso", 1200, 1200);
        Show(d, false);
        Shot(d, "*Front", 1, "inside_front", 800, 1400);
        Shot(d, "*Right", 4, "inside_side", 800, 1400);
        Show(d, true);
        d.ShowNamedView2("*Isometric", 7);
        d.ViewZoomtofit2();
    }
}
