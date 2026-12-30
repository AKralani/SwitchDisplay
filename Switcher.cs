using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Markup;
using System.Windows.Input;

class Switcher : Window {
 StackPanel panel=new StackPanel{Margin=new Thickness(24)};
 DispatcherTimer timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
 Display previous;
 DateTime deadline;
 TextBlock counter;
 const string white="#F4F7FC", muted="#ACB9CC", mint="#66E4C1";
 static Brush Ink(string color){return (Brush)new BrushConverter().ConvertFromString(color);}
 static TextBlock Label(string s,double size,string color){
  return new TextBlock{Text=s,FontSize=size,Foreground=Ink(color),VerticalAlignment=VerticalAlignment.Center};
 }
 Button Tile(string title,string detail,string icon,bool active,Action action){
  var b=new Button{Background=Ink(active?"#163A39":"#222D40"),BorderBrush=Ink(active?mint:"#35435A"),Margin=new Thickness(0,0,0,10),Cursor=Cursors.Hand};
  b.Template=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
  <Border Name='box' CornerRadius='11' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1' Padding='16,13'>
  <ContentPresenter VerticalAlignment='Center'/></Border>
  <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='BorderBrush' Value='#93CBFF'/></Trigger>
  <Trigger Property='IsPressed' Value='True'><Setter TargetName='box' Property='Opacity' Value='0.7'/></Trigger></ControlTemplate.Triggers></ControlTemplate>");
  var row=new DockPanel();
  var glyph=Label(icon,22,active?mint:"#9EC9FF"); glyph.FontFamily=new FontFamily("Segoe MDL2 Assets");glyph.Width=42;row.Children.Add(glyph);
  var end=Label(active?"●  Active":"›",active?13:22,active?mint:muted);
  DockPanel.SetDock(end,Dock.Right);row.Children.Add(end);
  var lines=new StackPanel();
  var name=Label(title,16,white);name.FontWeight=FontWeights.SemiBold;name.TextTrimming=TextTrimming.CharacterEllipsis;
  lines.Children.Add(name);
  if(detail!="")lines.Children.Add(Label(detail,13,muted));
  row.Children.Add(lines);b.Content=row;b.Click+=(s,e)=>action();panel.Children.Add(b);return b;
 }
 void Heading(string s){
  var l=Label(s,12,muted);l.FontWeight=FontWeights.SemiBold;l.Margin=new Thickness(0,10,0,10);panel.Children.Add(l);
 }
 void Home(string message=""){
  panel.Children.Clear();
  var top=new DockPanel();
  var refresh=new Button{Content="Refresh",Foreground=Ink("#A8D2FF"),Background=Brushes.Transparent,BorderThickness=new Thickness(0),Padding=new Thickness(8),Cursor=Cursors.Hand};
  refresh.Click+=(s,e)=>Home();DockPanel.SetDock(refresh,Dock.Right);top.Children.Add(refresh);
  var title=Label("Displays",26,white);title.FontWeight=FontWeights.SemiBold;top.Children.Add(title);panel.Children.Add(top);
  try{
   var list=new Display(1).Connected().ToList();
   Heading("Select the screens you want to use");
   var selected=list.Select(r=>(r.flags&1)!=0).ToArray();
   var summary=Label("",14,muted);
   Action update=null;
   for(int i=0;i<list.Count;i++){
    int index=i;
    var b=new System.Windows.Controls.Primitives.ToggleButton{
     IsChecked=selected[i],Content=Display.Model(list[i]),Tag=(i+1).ToString(),
     Cursor=Cursors.Hand,Margin=new Thickness(0,0,0,10)};
    b.Template=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='ToggleButton'>
     <Border Name='box' CornerRadius='12' BorderThickness='1.5' Background='#202B3D' BorderBrush='#35435A' Padding='16,18'>
      <DockPanel>
       <StackPanel Margin='0,0,16,0'>
        <Border BorderThickness='2' CornerRadius='4' BorderBrush='{Binding BorderBrush, ElementName=box}' Width='48' Height='31'>
         <TextBlock Text='{TemplateBinding Tag}' Foreground='White' FontSize='16' FontWeight='SemiBold' HorizontalAlignment='Center' VerticalAlignment='Center'/>
        </Border>
        <Border Background='{Binding BorderBrush, ElementName=box}' Margin='0,3,0,0' Width='22' Height='3'/>
       </StackPanel>
       <Border DockPanel.Dock='Right' CornerRadius='14' Background='#35435A' Name='pill' Width='62' Height='28'>
        <TextBlock Name='state' Text='Off' Foreground='#CBD5E5' HorizontalAlignment='Center' VerticalAlignment='Center' FontSize='14' FontWeight='SemiBold'/>
       </Border>
       <TextBlock Text='{TemplateBinding Content}' Foreground='White' FontSize='17' FontWeight='SemiBold' VerticalAlignment='Center' TextTrimming='CharacterEllipsis'/>
      </DockPanel>
     </Border>
     <ControlTemplate.Triggers>
      <Trigger Property='IsChecked' Value='True'>
       <Setter TargetName='box' Property='Background' Value='#163A39'/><Setter TargetName='box' Property='BorderBrush' Value='#66E4C1'/>
       <Setter TargetName='pill' Property='Background' Value='#66E4C1'/><Setter TargetName='state' Property='Foreground' Value='#102827'/><Setter TargetName='state' Property='Text' Value='✓ On'/>
      </Trigger>
      <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='BorderBrush' Value='#BCE1FF'/></Trigger>
     </ControlTemplate.Triggers>
    </ControlTemplate>");
    RoutedEventHandler changed=(s,e)=>{selected[index]=b.IsChecked==true;update();};
    b.Checked+=changed; b.Unchecked+=changed;
    panel.Children.Add(b);
   }
   summary.Margin=new Thickness(0,5,0,14);panel.Children.Add(summary);
   var apply=Tile("Apply selection","","\uE73E",false,()=>Change(list.Where((r,i)=>selected[i]).ToArray()));
   apply.Background=Ink("#235AB5");
   update=()=>{
    var ids=Enumerable.Range(1,list.Count).Where(n=>selected[n-1]).ToArray();
    summary.Text=ids.Length==0?"Select at least one screen": "Use only  "+String.Join(" + ",ids);
    apply.IsEnabled=ids.Length>0;
    apply.Opacity=apply.IsEnabled?1:0.4;
   };
   update();
   if(list.Count==0)message="No screens detected. Check connections and refresh.";
  }catch(Exception ex){message=ex.Message;}
  var note=Label(message==""?"Changes revert after 20 seconds unless you keep them.":message,13,message==""?muted:"#FFBA98");
  note.TextWrapping=TextWrapping.Wrap;panel.Children.Add(note);
 }
 void Center(){
  UpdateLayout();
  var area=SystemParameters.WorkArea;
  Left=area.Left+Math.Max(0,(area.Width-ActualWidth)/2);
  Top=area.Top+Math.Max(0,(area.Height-ActualHeight)/2);
 }
 void Change(Display.Route[] selected){
  try{
   var snapshot=new Display(2);
   var paths=Display.Validate(selected);
   Display.Activate(paths);
   previous=snapshot;
   var actual=new Display(2).routes;
   if(actual.Length!=selected.Length || selected.Any(x=>!actual.Any(y=>Display.Same(x,y))))throw new Exception("Unexpected layout");
   deadline=DateTime.UtcNow.AddSeconds(20);timer.Start();
   panel.Children.Clear();panel.Children.Add(Label("Keep this layout?",25,white));
   counter=Label("Restoring in 20 seconds",15,muted);counter.Margin=new Thickness(0,8,0,20);panel.Children.Add(counter);
   Tile("Keep changes","","\uE73E",false,()=>Finish(true));
   Tile("Revert now","Esc","\uE7A7",false,()=>Finish(false));
   Topmost=true;Center();Activate();
  }catch(Exception e){if(previous!=null)Finish(false);else Home("Windows could not switch displays. "+e.Message);}
 }
 void Finish(bool keep){
  timer.Stop();Topmost=false;
  string error="";
  try{if(keep)new Display(2).Apply(true);else previous.Apply(false);}
  catch(Exception e){
   error=e.Message;
   try{previous.Apply(false);}catch(Exception x){error+=" Restore failed. Press Win+P to choose a layout. "+x.Message;}
  }
  previous=null;Home(error);Center();
 }
 Switcher(){
  Title="Switch Display";Width=452;SizeToContent=SizeToContent.Height;MaxHeight=SystemParameters.WorkArea.Height;
  ResizeMode=ResizeMode.CanMinimize;Background=Ink("#121B2B");FontFamily=new FontFamily("Segoe UI");
  WindowStartupLocation=WindowStartupLocation.CenterScreen;
  Content=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
  timer.Tick+=(s,e)=>{
   int left=(int)Math.Ceiling((deadline-DateTime.UtcNow).TotalSeconds);
   if(left<=0) Finish(false);else counter.Text="Restoring in "+left+" seconds";
  };
  Closing+=(s,e)=>{if(previous!=null)Finish(false);};
  PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape && previous!=null)Finish(false);};
  
  Home();
 }
 [STAThread] static void Main(){
  bool first;
  using(var gate=new System.Threading.Mutex(true,"Local\\SwitchDisplayDesktopUI",out first)){
   if(first)new Application().Run(new Switcher());
  }
 }
}

