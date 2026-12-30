using System;
using System.Linq;
using System.IO;
class Probe {
 static void Main(){
  using(var w=new StreamWriter("check.txt")){
   var screens=new Display(1).Connected().ToArray();
   for(int mask=1;mask<(1<<screens.Length);mask++){
    var selected=screens.Where((r,i)=>(mask&(1<<i))!=0).ToArray();
    try{
     var paths=Display.Validate(selected);
     w.WriteLine("Validated "+String.Join(", ",paths.Select(p=>Display.Model(p)+" source "+p.source.id)));
    }catch(Exception ex){w.WriteLine(ex.Message);}
   }
  }
 }
}
