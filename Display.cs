using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.IO;

class Display {
 [StructLayout(LayoutKind.Sequential,Pack=4)]
 public struct End { public long adapter; public uint id,index; }
 [StructLayout(LayoutKind.Sequential,Pack=4)]
 public struct Route {
  public End source; public uint sourceFlags;
  public End target; public uint technology,rotation,scale,hz,den,scan,available,targetFlags,flags;
 }
 [StructLayout(LayoutKind.Sequential,Size=64)]
 public struct Mode {public uint type,id; public long adapter;}
 [StructLayout(LayoutKind.Sequential,Pack=4,CharSet=CharSet.Unicode)]
 struct Name {
  public uint type,size; public long adapter; public uint id,flags,tech; public ushort maker,product; public uint port;
  [MarshalAs(UnmanagedType.ByValTStr,SizeConst=64)] public string model;
  [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string path;
 }
 [DllImport("user32.dll")] static extern int GetDisplayConfigBufferSizes(uint f,out uint n,out uint m);
 [DllImport("user32.dll")] static extern int QueryDisplayConfig(uint f,ref uint n,[Out] Route[] p,ref uint m,[Out] Mode[] b,IntPtr zero);
 [DllImport("user32.dll")] static extern int DisplayConfigGetDeviceInfo(ref Name name);
 [DllImport("user32.dll")] static extern int SetDisplayConfig(uint n,Route[] p,uint m,Mode[] b,uint f);
 static void Check(int e){if(e!=0) throw new System.ComponentModel.Win32Exception(e);}
 public Route[] routes; Mode[] modes;
 public Display(uint f){
  for(int i=0;i<5;i++){
   uint n,m; Check(GetDisplayConfigBufferSizes(f,out n,out m));
   routes=new Route[n]; modes=new Mode[m];
   int e=QueryDisplayConfig(f,ref n,routes,ref m,modes,IntPtr.Zero);
   if(e==122) continue;
   Check(e); Array.Resize(ref routes,(int)n); Array.Resize(ref modes,(int)m); return;
  }
  Check(122);
 }
 public static string Model(Route r){
  Name a=new Name{type=2,size=(uint)Marshal.SizeOf(typeof(Name)),adapter=r.target.adapter,id=r.target.id};
  if(DisplayConfigGetDeviceInfo(ref a)==0 && !String.IsNullOrWhiteSpace(a.model)) return a.model;
  return "Display "+r.target.id;
 }
 public static bool Same(Route a,Route b){return a.target.adapter==b.target.adapter && a.target.id==b.target.id;}
 public IEnumerable<Route> Connected(){
  return routes.Where(r=>r.available!=0).GroupBy(r=>new{r.target.adapter,r.target.id}).Select(g=>g.OrderByDescending(r=>r.flags&1).First()).OrderBy(r=>r.target.id);
 }
 static int Set(Route[] p,Mode[] b,uint f){
  return SetDisplayConfig(p==null?0:(uint)p.Length,p,b==null?0:(uint)b.Length,b,f);
 }
 // Each selected target needs its own source for an extended desktop.
 static bool FindPaths(Route[] available,Route[] selected,Route[] paths,int i,ref int error){
  if(i==paths.Length){
   error=Set(paths,null,64|32|1024);
   return error==0;
  }
  foreach(var candidate in available.Where(x=>Same(x,selected[i]) && x.available!=0).OrderByDescending(x=>x.flags&1)){
   Route r=candidate;
   if(paths.Take(i).Any(x=>x.source.adapter==r.source.adapter && x.source.id==r.source.id))continue;
   r.flags=1;
   r.source.index=r.target.index=uint.MaxValue;
   r.hz=r.den=r.scan=0; r.scale=128;
   paths[i]=r;
   if(FindPaths(available,selected,paths,i+1,ref error))return true;
  }
  return false;
 }
 public static Route[] Validate(Route[] selected){
  if(selected.Length==0)throw new ArgumentException("Select at least one display.");
  var paths=new Route[selected.Length];
  int error=1167;
  if(!FindPaths(new Display(1).routes,selected,paths,0,ref error))Check(error);
  return paths;
 }
 public static void Activate(Route[] paths){Check(Set(paths,null,128|32|1024));}
 public void Apply(bool save){Check(Set(routes,modes,128u|32|1024|(save?512u:0u)));}
}

