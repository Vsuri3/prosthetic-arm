using System; using SolidWorks.Interop.sldworks; using SolidWorks.Interop.swconst;
class T { static void Main(){ Kit.Connect();
 // 1. wire: 3D spline swept with a round section
 Kit.NewPart(); var d=Kit.Doc; d.SketchManager.Insert3DSketch(true); d.SketchManager.AddToDB=true;
 double[] p={0,0,0, .01,0,0, .02,.002,0, .025,.01,.003, .025,.02,.01, .025,.04,.02};
 object s=d.SketchManager.CreateSpline2(p,false); d.SketchManager.AddToDB=false; d.SketchManager.Insert3DSketch(true); Console.WriteLine("spline "+(s!=null));
 IFeature sk=null; for(IFeature f=(IFeature)d.FirstFeature();f!=null;f=(IFeature)f.GetNextFeature()) if(f.GetTypeName2()=="3DProfileFeature") sk=f; Console.WriteLine("3D sketch "+(sk!=null));
 d.ClearSelection2(true); sk.Select2(false,4);
 IFeature w=(IFeature)d.FeatureManager.InsertProtrusionSwept4(false,false,0,false,false,0,0,false,0,0,0,0,true,true,true,0,true,true,0.001,0); int n; var b=Kit.BodyBox(out n); Console.WriteLine("sweep "+(w!=null)+" bodies "+n+" box "+string.Join(",",Array.ConvertAll(b,x=>x.ToString("0.0")))); Kit.Sw.CloseDoc(d.GetTitle());
 // 2. fillet a box
 Kit.NewPart(); d=Kit.Doc; Kit.Boss("b",Pl.Front,-5,5,delegate{Kit.Rect(-20,-10,20,10);}); d.ClearSelection2(true); int c=0; var sd=(SelectData)((ISelectionMgr)d.SelectionManager).CreateSelectData(); sd.Mark=1;
 foreach(object o in (object[])((IPartDoc)d).GetBodies2(0,true)) foreach(object e in (object[])((IBody2)o).GetEdges()) if(((IEntity)e).Select4(true,sd)) c++;
 object fl=d.FeatureManager.FeatureFillet3(195,0.001,0,0,0,0,0,null,null,null,null,null,null,null); Console.WriteLine("fillet edges "+c+" ok "+(fl!=null)); Kit.Sw.CloseDoc(d.GetTitle());
 // 3. real helical thread on a leadscrew
 Kit.NewPart(); d=Kit.Doc; Kit.Boss("rod",Pl.Top,0,20,delegate{Kit.Circ(0,0,2);}); 
 for(IFeature f=(IFeature)d.FirstFeature();f!=null;f=(IFeature)f.GetNextFeature()) if(f.Name=="Top Plane"){ d.ClearSelection2(true); f.Select2(false,0);} d.SketchManager.InsertSketch(true); d.SketchManager.CreateCircleByRadius(0,0,0,0.002); d.InsertHelix(false,true,false,false,0,0.020,0.001,20,0,0);
 IFeature hx=null; for(IFeature f=(IFeature)d.FirstFeature();f!=null;f=(IFeature)f.GetNextFeature()) if(f.GetTypeName2()=="Helix") hx=f; Console.WriteLine("helix "+(hx!=null));
 if(hx!=null){ d.ClearSelection2(true); hx.Select2(false,4); object q=null; try { q=d.FeatureManager.InsertCutSwept5(false,false,0,false,false,0,0,false,0,0,0,0,true,true,0,true,false,false,false,true,0.0006,0); } catch(Exception x){ Console.WriteLine(x.Message);} Console.WriteLine("thread cut "+(q!=null)); }
 Kit.Sw.CloseDoc(d.GetTitle()); }}
