// Puts the parts into five sub-assemblies and one top assembly, checks for clashes, writes the guide.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

partial class Arm
{
    static string[] Groups = { "01_Hand", "02_Wrist", "03_Forearm", "04_Elbow", "05_UpperArm_Socket" };

    // A copy belongs to the section of the arm it sits in, which matters for shared screws.
    static string GroupOf(Place p)
    {
        if (!p.Part.Name.StartsWith("Screw_")) return p.Part.Folder;
        double y = p.Pos[1];
        return y >= -5 && p.Pos[2] < -6 ? Groups[0] : y >= -12 && y <= -3 ? Groups[1] : y > -300 ? Groups[2] : Groups[4];
    }

    static void Open(string path, int type)
    {
        int e = 0, w = 0;
        Kit.Sw.DocumentVisible(false, type);
        Kit.Sw.OpenDoc6(path, type, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w);
        Kit.Sw.DocumentVisible(true, type);
    }

    static IModelDoc2 NewAssembly()
    {
        string t = Kit.Sw.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplateAssembly);
        IModelDoc2 d = (IModelDoc2)Kit.Sw.NewDocument(t, 0, 0, 0);
        if (d == null) throw new Exception("Could not create assembly");
        Kit.Doc = d;
        return d;
    }

    static void Insert(IModelDoc2 asmDoc, string path, double[] pos, double[] rot)
    {
        IAssemblyDoc asm = (IAssemblyDoc)asmDoc;
        IComponent2 c = (IComponent2)asm.AddComponent5(path, 0, "", false, "", 0, 0, 0);
        if (c == null) { Kit.Problems.Add("could not insert " + Path.GetFileName(path)); return; }
        asmDoc.ClearSelection2(true);
        c.Select4(false, null, false);
        asm.UnfixComponent();
        IMathUtility mu = (IMathUtility)Kit.Sw.GetMathUtility();
        double[] m = { rot[0], rot[1], rot[2], rot[3], rot[4], rot[5], rot[6], rot[7], rot[8],
                       pos[0] / 1000, pos[1] / 1000, pos[2] / 1000, 1, 0, 0, 0 };
        c.Transform2 = (MathTransform)mu.CreateTransform(m);
        asmDoc.ClearSelection2(true);
        c.Select4(false, null, false);
        asm.FixComponent();
        asmDoc.ClearSelection2(true);
    }

    static void Assemble()
    {
        CloseOurs();
        List<string> subs = new List<string>();
        foreach (string g in Groups)
        {
            // Load this section's parts immediately before inserting: closing an assembly unloads hidden parts.
            foreach (Place p in Places) if (GroupOf(p) == g) Open(p.Part.Path, (int)swDocumentTypes_e.swDocPART);
            IModelDoc2 d = NewAssembly();
            int n = 0;
            foreach (Place p in Places) if (GroupOf(p) == g) { Insert(d, p.Part.Path, p.Pos, p.Rot); n++; }
            d.ForceRebuild3(false);
            int got = ((IAssemblyDoc)d).GetComponentCount(true);
            if (got != n) Kit.Problems.Add(g + ": has " + got + " pieces, expected " + n);
            Kit.Look();
            string path = Path.Combine(Root, g, g.Substring(3) + "_Assembly.SLDASM");
            Kit.Current = g;
            Kit.Save(path);
            subs.Add(path);
            Console.WriteLine("Assembled {0}: {1} pieces", g, n);
            Kit.Sw.CloseDoc(d.GetTitle());
        }
        foreach (string s in subs) Open(s, (int)swDocumentTypes_e.swDocASSEMBLY);
        IModelDoc2 top = NewAssembly();
        foreach (string s in subs) Insert(top, s, new double[] { 0, 0, 0 }, I);
        top.ForceRebuild3(false);
        Kit.Look();
        Kit.Current = "top assembly";
        Kit.Save(Path.Combine(Root, "ProstheticArm.SLDASM"));
        Console.WriteLine("Assembled the whole arm. Checking for clashing parts...");
        Clashes(top);
    }

    // Closes only documents saved inside this project (or never saved), nothing else of yours.
    static void CloseOurs()
    {
        object[] docs = Kit.Sw.GetDocuments() as object[];
        if (docs == null) return;
        List<string> titles = new List<string>();
        foreach (object o in docs)
        {
            IModelDoc2 d = (IModelDoc2)o;
            if (d.GetPathName().StartsWith(Root, StringComparison.OrdinalIgnoreCase)) titles.Add(d.GetTitle());
        }
        foreach (string t in titles) Kit.Sw.CloseDoc(t);
    }

    static void Clashes(IModelDoc2 top)
    {
        IInterferenceDetectionMgr mgr = ((IAssemblyDoc)top).InterferenceDetectionManager;
        mgr.TreatCoincidenceAsInterference = false;
        mgr.TreatSubAssembliesAsComponents = false;
        object[] found = (object[])mgr.GetInterferences();
        Dictionary<string, double> worst = new Dictionary<string, double>();
        if (found != null) foreach (object o in found)
        {
            IInterference it = (IInterference)o;
            double v = it.Volume * 1e9;
            if (v < 0.5) continue;
            object[] cs = (object[])it.Components;
            List<string> names = new List<string>();
            foreach (object c in cs) { string s = ((IComponent2)c).Name2; names.Add(s.Substring(s.LastIndexOf('/') + 1)); }
            names.Sort();
            worst[string.Join("  <>  ", names.ToArray())] = v;
        }
        mgr.Done();
        Console.WriteLine("Clashes over 0.5 mm3: " + worst.Count);
        foreach (KeyValuePair<string, double> k in worst) Console.WriteLine("  {0:0.0} mm3  {1}", k.Value, k.Key);
    }

    static void WriteGuide()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("# Prosthetic arm: part guide");
        sb.AppendLine();
        sb.AppendLine("Above-elbow, tendon-driven arm. " + Parts.Count + " unique parts, " + Places.Count + " pieces.");
        sb.AppendLine("Open `ProstheticArm.SLDASM`. Open any part and read its FeatureManager tree top to bottom: that is the order it was built in.");
        sb.AppendLine();
        sb.AppendLine("## What this model is not");
        sb.AppendLine();
        sb.AppendLine("A learning design, not a wearable or manufacturing-ready one. It has not been strength, motion or medically checked. ProstheticArm.SLDASM is fixed in place (use ProstheticArm_Movable.SLDASM to move the joints; it leaves out the return straps, and the pinions and spools do not spin), sketches are not fully dimensioned, motors, battery and electronics are envelope shapes, screw threads are left out, and tendon routing through the wrist and palm to the fingertips is not complete.");
        foreach (string g in Groups)
        {
            sb.AppendLine();
            sb.AppendLine("## " + g.Substring(3).Replace('_', ' '));
            sb.AppendLine();
            sb.AppendLine("| Part | Qty | Material | What it does |");
            sb.AppendLine("|---|---|---|---|");
            foreach (PartDef p in Parts) if (p.Folder == g) sb.AppendLine("| " + p.Name + " | " + p.Qty + " | " + p.Material + " | " + p.About + " |");
        }
        File.WriteAllText(Path.Combine(Root, "PART_GUIDE.md"), sb.ToString(), Encoding.UTF8);
    }
}

