using System.Collections.Generic;using System.Collections.Concurrent;using System.Web.Script.Serialization;using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Text;
static class Native {
 [StructLayout(LayoutKind.Sequential)] public struct R{
 public int l,t,r,b;
 public R(int x,int y,int w,int h){l=x;t=y;r=x+w;b=y+h;}
 public int W{get{return r-l;}} public int H{get{return b-t;}}
 }
 [StructLayout(LayoutKind.Sequential)] public struct Props{public uint flags;public R dst,src;public byte opacity; public int visible,client;}
 [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern IntPtr FindWindow(string cls,string title);
 [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h,out R r);
 [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h,out R r);
 [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h,ref Point p);
 [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h,StringBuilder b,int len);
 [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr z,int x,int y,int w,int ht,uint flags);
 [DllImport("dwmapi.dll")] public static extern int DwmRegisterThumbnail(IntPtr dst,IntPtr src,out IntPtr th);
 [DllImport("dwmapi.dll")] public static extern int DwmUnregisterThumbnail(IntPtr th);
 [DllImport("dwmapi.dll")] public static extern int DwmQueryThumbnailSourceSize(IntPtr th,out Size s);
 [DllImport("dwmapi.dll")] public static extern int DwmUpdateThumbnailProperties(IntPtr th,ref Props p);
 [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h,int attr,out R r,int size);
 public static Rectangle[] Areas(int w,int h){return new[]{new Rectangle(w-78,h-276,74,20),new Rectangle(10,15,32,20),new Rectangle(w-152,h-112,150,111)};}
 public static R Source(Rectangle a,Point offset,int correction){return new R(a.X+offset.X+correction,a.Y+offset.Y,a.Width,a.Height);}
}
class Strip:Form{
 Bitmap frame;
 [DllImport("gdi32.dll")] static extern bool BitBlt(IntPtr to,int a,int b,int w,int h,IntPtr from,int x,int y,int op);
 [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
 [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h,IntPtr dc);
 protected override void OnPaint(PaintEventArgs e){if(frame!=null)e.Graphics.DrawImageUnscaled(frame,0,0);}
  public Strip(){FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;AutoScaleMode=AutoScaleMode.None;MinimumSize=Size.Empty;BackColor=Color.Black;}
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var c=base.CreateParams;c.ExStyle|=0x08000000|0x80|0x20;return c;}}
 protected override void WndProc(ref Message m){if(m.Msg==0x84){m.Result=new IntPtr(-1);return;}base.WndProc(ref m);}
 public void Off(){Hide();if(frame!=null)frame.Dispose();frame=null;}
 public void Display(IntPtr game,Rectangle a,Point pt,Native.R w,Native.R r,int dx){
 var dst=new Rectangle(pt.X+a.X,pt.Y+a.Y,a.Width,a.Height);
 if(frame==null)frame=new Bitmap(a.Width,a.Height,System.Drawing.Imaging.PixelFormat.Format24bppRgb);
 var dc=GetDC(game);if(dc==IntPtr.Zero)throw new Exception();
 try{using(var g=Graphics.FromImage(frame)){
 var h=g.GetHdc();try{if(!BitBlt(h,0,0,a.Width,a.Height,dc,a.X+dx,a.Y,0xCC0020))throw new Exception();}finally{g.ReleaseHdc(h);}}}finally{ReleaseDC(game,dc);}
 if(Bounds!=dst)Bounds=dst;
 if(!Visible)Show();
 if(!Native.SetWindowPos(Handle,new IntPtr(-1),dst.X,dst.Y,dst.Width,dst.Height,0x10))throw new Exception();
 Refresh();
 }
}
class Reader {
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w,out uint pid);
 [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
 [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h,IntPtr dc);
 [DllImport("gdi32.dll")] static extern bool BitBlt(IntPtr to,int a,int b,int w,int h,IntPtr from,int x,int y,int op);
 static readonly string[] digits={"011111110100000001100000001011111110","000000000010000000111111111000000000","011000011100001101100010001011100001","011000110100010001100010001011101110","000001100000110100011000100111111111","111110110100100001100100001100011110","011111110100010001100010001011001110","100000000100000111100111000111000000","011101110100010001100010001011101110","011100110100010001100010001011111110"};
 static string Decode(Bitmap b,int dx,int threshold){
 var s=new StringBuilder();
 for(int i=0;i<10;i++){
 var k=new StringBuilder();int count=0;
 for(int j=0;j<4;j++)for(int y=0;y<9;y++){
 Color c=b.GetPixel(7+dx+i*6+j,4+y);bool on=c.R+c.G+c.B>threshold;k.Append(on?'1':'0');if(on)count++;}
 int n=Array.IndexOf(digits,k.ToString());s.Append(n>=0?(char)(48+n):count<=10?' ':'!');
 }
 string v=s.ToString().TrimStart(' ');
 if(!System.Text.RegularExpressions.Regex.IsMatch(v,@"^[0-9]{1,5} [0-9]{1,4}$"))return null;
 string[] p=v.Split(' ');if(int.Parse(p[0])>=16384||int.Parse(p[1])>8192)return null;return v.Replace(' ',',');
 }
 [DllImport("user32.dll")]static extern IntPtr WindowFromPoint(Point p);
 static Strip[] strips;
 static IntPtr game;static uint pid;static bool show=true,enabled=true;static int dx=1;
 static object target;static JavaScriptSerializer json=new JavaScriptSerializer();
 static ConcurrentQueue<string> lines=new ConcurrentQueue<string>();static bool quit;
 static void Write(object o){Console.WriteLine(json.Serialize(o));Console.Out.Flush();}
 static void Clear(){foreach(var s in strips)s.Off();}
 static bool nativeLive;static string last="",source="";static DateTime next;
 static int width,height;static bool auto=true;
 static void Log(string msg){
 try{if(last==msg&&DateTime.UtcNow<next)return;
 last=msg;next=DateTime.UtcNow.AddSeconds(10);
 var dir=Environment.GetEnvironmentVariable("DHO_SIDECAR_DATA_DIR");if(String.IsNullOrEmpty(dir))return;
 var path=System.IO.Path.Combine(dir,"survey-status.txt");
 if(System.IO.File.Exists(path)&&new System.IO.FileInfo(path).Length>32768)System.IO.File.WriteAllText(path,"");
 System.IO.File.AppendAllText(path,DateTime.Now.ToString("s")+" "+msg+Environment.NewLine);}catch{}}
 static string Scan(Bitmap b,int shift){
 foreach(int d in auto?new int[]{dx,0,1,-1,2}:new int[]{dx}){
 int x=d-shift;
 string v=Decode(b,x,720)??Decode(b,x,600);
 if(v!=null){dx=d;return v;}}
 return null;}
 static void Send(string status,string xy,bool visible){
 Log(status+" nativeLive="+nativeLive+" "+source+" offset="+dx+" overlay="+visible+" read="+(xy!=null));
 if(target==null)return;
 Write(new {t="emit",target=target,data=new {status=status,xy=xy,visible=visible,dx=auto?99:dx,offset=dx,show=show,enabled=enabled}});}
 static void OnLine(string line){
 var o=json.Deserialize<Dictionary<string,object>>(line);string kind=o["t"] as string;
 if(kind=="stop"){quit=true;return;}
 if(kind=="target"){
 Clear();game=IntPtr.Zero;target=null;
 string role=o.ContainsKey("survey")&&o["survey"]!=null?"survey":"hud";
 if(!o.ContainsKey(role)||o[role]==null)return;
 var g=(Dictionary<string,object>)o[role];
 width=Convert.ToInt32(g["clientWidth"]);height=Convert.ToInt32(g["clientHeight"]);pid=Convert.ToUInt32(g["pid"]);game=new IntPtr(Convert.ToInt64((string)g["hwnd"],16));
 target=new {role=role,generation=o[role+"Generation"]};}
 if(kind=="message"){var c=(Dictionary<string,object>)o["data"];
 if(c.ContainsKey("nativeLive")){nativeLive=(bool)c["nativeLive"];return;}if(c.ContainsKey("dx"))auto=Convert.ToInt32(c["dx"])==99;if(!auto&&c.ContainsKey("dx"))dx=Math.Min(2,Math.Max(-1,Convert.ToInt32(c["dx"])));
 if(c.ContainsKey("show"))show=(bool)c["show"];if(c.ContainsKey("enabled"))enabled=(bool)c["enabled"];Clear();}
 }
 [DllImport("dwmapi.dll")]static extern int DwmFlush();
 static void Read(){
 uint actual;Native.R r,w;Point pt=Point.Empty;
 if(!enabled){Clear();Send("off",null,false);return;}
 source="";
 if(game==IntPtr.Zero){Clear();Log("no-target");return;}
 GetWindowThreadProcessId(game,out actual);
 if(actual!=0&&actual!=pid){Clear();Send("pid",null,false);return;}
 if(Native.IsIconic(game)||!Native.IsWindowVisible(game)||!Native.GetClientRect(game,out r)||!Native.ClientToScreen(game,ref pt)||!Native.GetWindowRect(game,out w)||r.W<640||r.H<480){Clear();Send("waiting",null,false);return;}
 if(actual==0||pid==0){var t=new StringBuilder(128);Native.GetWindowText(game,t,128);
 if(t.ToString().Trim()!="대항해시대 온라인"||width!=r.W||height!=r.H){Clear();Send("identity",null,false);return;}}
 source=r.W+"x"+r.H+" dc";
 var a=Native.Areas(r.W,r.H);string xy=null;bool ok=false;
 using(var b=new Bitmap(74,20))using(var g=Graphics.FromImage(b)){
 var dc=GetDC(game);if(dc!=IntPtr.Zero){try{var h=g.GetHdc();try{ok=BitBlt(h,0,0,74,20,dc,a[0].X,a[0].Y,0x00CC0020);}finally{g.ReleaseHdc(h);}}finally{ReleaseDC(game,dc);}}
 if(ok)xy=Scan(b,0);
 if(xy==null){
  Rectangle box=new Rectangle(pt.X+a[0].X,pt.Y+a[0].Y,74,20);
  bool clean=true;
  for(int x=0;x<74&&clean;x+=3)for(int y=0;y<20;y+=3){
   var hit=WindowFromPoint(new Point(box.X+x,box.Y+y));
   if(hit!=game&&(!strips[0].Visible||hit!=strips[0].Handle)){clean=false;break;}}
  if(!clean)source+=" covered";if(clean)try{source+=" screen";
   g.CopyFromScreen(box.Location,Point.Empty,box.Size);ok=true;
   int off=strips[0].Visible?dx:0;
   xy=Scan(b,off);
  }catch(System.ComponentModel.Win32Exception){}
 }
 }
 var fg=Native.GetForegroundWindow();var title=new StringBuilder(128);Native.GetWindowText(fg,title,128);
 bool active=fg==game||title.ToString().StartsWith("DHO Navigator");
 bool visible=show&&dx!=0&&active&&xy!=null&&source.EndsWith(" dc");
 if(visible&&!strips[0].Visible)foreach(Rectangle area in new[]{a[0],a[1]}){
 foreach(int x in new[]{0,area.Width/2,area.Width-1})foreach(int y in new[]{0,area.Height-1})
 if(WindowFromPoint(new Point(pt.X+area.X+x,pt.Y+area.Y+y))!=game)visible=false;}
 if(visible){try{for(int i=0;i<2;i++)strips[i].Display(game,a[i],pt,w,r,dx);}catch{Clear();Send("overlayError",xy,false);return;}}else Clear();
 if(visible)try{
 DwmFlush();
 using(var check=new Bitmap(74,20))using(var cg=Graphics.FromImage(check)){
 cg.CopyFromScreen(pt.X+a[0].X,pt.Y+a[0].Y,0,0,check.Size);
 string test=Decode(check,0,720)??Decode(check,0,600);
 source+=test==xy?" screen-match":" screen-miss";
 }}catch{source+=" screen-error";}
 Send(!ok?"capture":xy==null?"unreadable":"ok",xy,visible);
 }
 [STAThread] static int Main(string[] args){
 if(args.Length>0){foreach(string file in args)using(var b=new Bitmap(file)){int x=(b.Width-1768)/2,y=b.Height-992-1;using(var crop=b.Clone(new Rectangle(x+1768-78,y+992-276,74,20),System.Drawing.Imaging.PixelFormat.Format32bppArgb)){Console.WriteLine("0="+Decode(crop,0,720)+" +1="+Decode(crop,1,720)+" auto="+Scan(crop,0));}}return 0;}
 Console.InputEncoding=new UTF8Encoding(false);Console.OutputEncoding=new UTF8Encoding(false);
 var hello=Console.ReadLine();if(hello==null||json.Deserialize<Dictionary<string,object>>(hello)["t"].ToString()!="hello")return 2;
 Native.SetProcessDPIAware();strips=new[]{new Strip(),new Strip()};
 var input=new System.Threading.Thread(delegate(){string line;while((line=Console.ReadLine())!=null){lines.Enqueue(line);if(lines.Count>200)break;}lines.Enqueue("{\"t\":\"stop\"}");});input.IsBackground=true;input.Start();
 var timer=new Timer{Interval=350};timer.Tick+=delegate{
 try{string line;while(lines.TryDequeue(out line)){OnLine(line);if(quit){timer.Stop();Clear();Application.ExitThread();return;}}Read();}
 catch(Exception ex){source=ex.GetType().Name;Clear();try{Send("error",null,false);}catch{Application.ExitThread();}}};
 Log("ready");Write(new {t="ready"});timer.Start();Application.Run();Clear();foreach(var s in strips)s.Dispose();return 0;}
}


