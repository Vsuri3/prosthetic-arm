// Turns each driven side by a known angle and reads how far its pinion really turned.
using System; using SolidWorks.Interop.sldworks;
class GearCheck {
 static double[] M(IAssemblyDoc a,string n){ return (double[])((IComponent2)a.GetComponentByName(n)).Transform2.ArrayData; }
 // signed turn (degrees) of component c relative to base b, about base axis ax (0=X,1=Y)
 static double Turn(IAssemblyDoc a,string b,string c,int ax){ double[] p=M(a,b),q=M(a,c); int u=(ax+1)%3,v=(ax+2)%3; double[] s={0,0,0};
  for(int k=0;k<3;k++) s[k]=p[3*k]*q[3*u]+p[3*k+1]*q[3*u+1]+p[3*k+2]*q[3*u+2]; return Math.Atan2(s[v],s[u])*180/Math.PI; }
 static double W(double d){ while(d>180)d-=360; while(d<-180)d+=360; return d; }
 static void Main(){ Kit.Connect(); int e=0,w=0; string T="ProArm_";
 var d=(IModelDoc2)Kit.Sw.OpenDoc6(@"C:\Users\vansh_suri\ProstheticArm\Pro\ProArm.SLDASM",2,1,"",ref e,ref w); var a=(IAssemblyDoc)d; Kit.Sw.ActivateDoc3(d.GetTitle(),false,0,ref e);
 string home=((IConfiguration)d.GetActiveConfiguration()).Name;
 object[][] g={ new object[]{"Elbow","Humerus","Forearm","ElbowPinion",0,"Elbow - bend limit",2.5}, new object[]{"Thumb","Hand","ThumbBase","ThumbPinion",1,"Thumb opposition - bend limit",2.0} };
 foreach(object[] r in g){ var f=(IFeature)a.FeatureByName((string)r[5]); var q=(IDimension)((IDisplayDimension)f.GetFirstDisplayDimension()).GetDimension2(0);
  string b=T+r[1]+"-1",x=T+r[2]+"-1",y=T+r[3]+"-1"; int ax=(int)r[4]; double tx=0,ty=0,lx=Turn(a,b,x,ax),ly=Turn(a,b,y,ax);
  for(int s=1;s<=4;s++){ q.SystemValue=(90-10*s)*Math.PI/180; d.EditRebuild3(); double nx=Turn(a,b,x,ax),ny=Turn(a,b,y,ax); tx+=W(nx-lx); ty+=W(ny-ly); lx=nx; ly=ny; }
  Console.WriteLine("{0}: driven side turned {1:0.0}, pinion turned {2:0.0}, ratio {3:0.00} (want -{4:0.00})",r[0],tx,ty,ty/tx,r[6]);
  q.SystemValue=Math.PI/2; d.EditRebuild3(); }
}}
