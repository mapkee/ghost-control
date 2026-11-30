using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace GhostControl {
static class Native {
 [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr window,out uint process);
 [DllImport("shell32.dll",CharSet=CharSet.Unicode)] public static extern int SetCurrentProcessExplicitAppUserModelID(string id);
 [DllImport("hid.dll")] public static extern void HidD_GetHidGuid(out Guid guid);
 [DllImport("setupapi.dll",CharSet=CharSet.Unicode)] public static extern IntPtr SetupDiGetClassDevs(ref Guid g,string e,IntPtr p,uint f);
 [DllImport("setupapi.dll")] public static extern bool SetupDiEnumDeviceInterfaces(IntPtr s,IntPtr d,ref Guid g,uint i,ref Iface f);
 [DllImport("setupapi.dll",CharSet=CharSet.Unicode,SetLastError=true)] public static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr s,ref Iface f,IntPtr detail,uint size,out uint required,IntPtr d);
 [DllImport("setupapi.dll")] public static extern bool SetupDiDestroyDeviceInfoList(IntPtr s);
 [StructLayout(LayoutKind.Sequential)] public struct Iface {public int size;public Guid guid;public int flags;public IntPtr reserved;}
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] public static extern SafeFileHandle CreateFile(string p,uint access,uint share,IntPtr sec,uint disposition,uint flags,IntPtr t);
 [DllImport("hid.dll")] public static extern bool HidD_GetPreparsedData(SafeFileHandle h,out IntPtr p);
 [DllImport("hid.dll")] public static extern bool HidD_FreePreparsedData(IntPtr p);
 [DllImport("hid.dll")] public static extern int HidP_GetCaps(IntPtr p,out Caps c);
 [StructLayout(LayoutKind.Sequential)] public struct Caps {public ushort usage,page,input,output,feature;[MarshalAs(UnmanagedType.ByValArray,SizeConst=17)]public ushort[] reserved;public ushort a,b,c,d,e,f,g,h,i,j;}
 [DllImport("hid.dll")] public static extern bool HidD_GetFeature(SafeFileHandle h,byte[] b,int n);
 [DllImport("hid.dll")] public static extern bool HidD_SetOutputReport(SafeFileHandle h,byte[] b,int n);
 [DllImport("kernel32.dll",SetLastError=true)] public static extern bool WriteFile(SafeFileHandle h,byte[] b,int n,out int written,IntPtr o);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern IntPtr vigem_alloc();
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void Feedback(IntPtr c,IntPtr t,byte large,byte small,byte led,IntPtr user);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern uint vigem_target_x360_register_notification(IntPtr c,IntPtr t,Feedback callback,IntPtr user);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern void vigem_target_x360_unregister_notification(IntPtr t);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern uint vigem_connect(IntPtr c);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern void vigem_disconnect(IntPtr c);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern void vigem_free(IntPtr c);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern IntPtr vigem_target_x360_alloc();
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern void vigem_target_free(IntPtr t);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern uint vigem_target_add(IntPtr c,IntPtr t);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern uint vigem_target_remove(IntPtr c,IntPtr t);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern uint vigem_target_x360_update(IntPtr c,IntPtr t,Report r);
 [DllImport("ViGEmClient.dll",CallingConvention=CallingConvention.Cdecl)] public static extern uint vigem_target_x360_get_user_index(IntPtr c,IntPtr t,out uint i);
 [StructLayout(LayoutKind.Sequential)] public struct Vibration {public ushort large,small;}
 [DllImport("xinput1_4.dll")] public static extern uint XInputSetState(uint i,ref Vibration v);
 [DllImport("xinput1_4.dll")] public static extern uint XInputGetState(uint i,out XState s);
 [StructLayout(LayoutKind.Sequential)] public struct Report {public ushort buttons;public byte lt,rt;public short lx,ly,rx,ry;}
 [StructLayout(LayoutKind.Sequential)] public struct XState {public uint packet;public Report report;}
 public static string Find() {
  Guid g; HidD_GetHidGuid(out g); IntPtr s=SetupDiGetClassDevs(ref g,null,IntPtr.Zero,18);
  try { for(uint i=0;;i++) {Iface f=new Iface();f.size=Marshal.SizeOf(f);if(!SetupDiEnumDeviceInterfaces(s,IntPtr.Zero,ref g,i,ref f))break;
   uint n;SetupDiGetDeviceInterfaceDetail(s,ref f,IntPtr.Zero,0,out n,IntPtr.Zero);IntPtr p=Marshal.AllocHGlobal((int)n);
   try {Marshal.WriteInt32(p,IntPtr.Size==8?8:6);if(!SetupDiGetDeviceInterfaceDetail(s,ref f,p,n,out n,IntPtr.Zero))continue;string path=Marshal.PtrToStringUni(IntPtr.Add(p,4));
    string lo=path.ToLowerInvariant();if(!lo.Contains("vid&0002054c_pid&09cc")&&!lo.Contains("vid_054c&pid_09cc")&&!lo.Contains("vid_054c&pid_05c4"))continue;
    using(SafeFileHandle h=CreateFile(path,0,3,IntPtr.Zero,3,0,IntPtr.Zero)){IntPtr pp; if(h.IsInvalid||!HidD_GetPreparsedData(h,out pp))continue;try{Caps caps;HidP_GetCaps(pp,out caps);if(caps.page==1&&(caps.usage==5||caps.usage==4))return path;}finally{HidD_FreePreparsedData(pp);}}
   }finally{Marshal.FreeHGlobal(p);}
  }}finally{SetupDiDestroyDeviceInfoList(s);}return null;
 }
}
class Options {
 public int Color=ColorTranslator.ToWin32(System.Drawing.Color.FromArgb(110,80,255)); public int Deadzone=8;public bool Bridge=true; public bool InvertX=false,InvertY=false;
 public static string Dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GhostControl");
 public static string FileName=Path.Combine(Dir,"settings.txt");
 public static Options Load(){Options o=new Options();try{foreach(string l in File.ReadAllLines(FileName)){string[] a=l.Split('=');if(a.Length!=2)continue;int n;if(a[0]=="color"&&int.TryParse(a[1],out n))o.Color=n;if(a[0]=="deadzone"&&int.TryParse(a[1],out n))o.Deadzone=Math.Max(0,Math.Min(30,n));if(a[0]=="invertX")o.InvertX=a[1]=="true";if(a[0]=="invertY")o.InvertY=a[1]=="true";if(a[0]=="bridge")o.Bridge=a[1]=="true";}}catch{}return o;}
 public void Save(){Directory.CreateDirectory(Dir);File.WriteAllLines(FileName,new[]{"invertX="+InvertX.ToString().ToLowerInvariant(),"invertY="+InvertY.ToString().ToLowerInvariant(),"color="+Color,"deadzone="+Deadzone,"bridge="+Bridge.ToString().ToLowerInvariant()});}
}
class PadState {public byte lx=128,ly=128,rx=128,ry=128,lt,rt;public ushort buttons;public int battery=-1;public byte reportId;public long packets;}
class Engine : IDisposable {
 public readonly Options Options; public volatile PadState State=new PadState();public volatile string Status="Поиск контроллера…",OutputStatus="Xbox-режим выключен",LightStatus="Цвет ещё не отправлен";public volatile bool Connected,Running=true;public volatile int Slot=-1; public string DevicePath="";
 FileStream input;SafeFileHandle output;IntPtr client,target;readonly object gate=new object(); bool lightDirty=true;int testRumble; public int FeedbackCount,NonzeroFeedback; long pulseUntil; int pulseMotors; public volatile bool FortniteFallback=true; bool fortniteActive; DateTime foregroundCheck=DateTime.MinValue; public volatile bool Continuous; public volatile int Strength=35; int gameMotors; int lastMotors=-1; Native.Feedback feedback;Task worker;DateTime lastSeen=DateTime.MinValue;
 public int ReadGameMotors(){int m=Interlocked.CompareExchange(ref gameMotors,0,0);if(m==0&&DateTime.UtcNow.Ticks<Interlocked.Read(ref pulseUntil))m=Interlocked.CompareExchange(ref pulseMotors,0,0);return m;} public void FeedTest(byte large,byte small){feedback(IntPtr.Zero,IntPtr.Zero,large,small,0,IntPtr.Zero);} public Engine(Options o){Options=o;feedback=(c,t,large,small,led,user)=>{Interlocked.Increment(ref FeedbackCount);int motors=(large<<8)|small;if(motors!=0){Interlocked.Increment(ref NonzeroFeedback);Log("Xbox rumble large="+large+" small="+small);Interlocked.Exchange(ref pulseMotors,motors);Interlocked.Exchange(ref pulseUntil,DateTime.UtcNow.AddMilliseconds(65).Ticks);}Interlocked.Exchange(ref gameMotors,motors);};}
 public void Start(){worker=Task.Run((Action)Loop);}
 public void SetColor(Color c){lock(gate){Options.Color=ColorTranslator.ToWin32(c);lightDirty=true;Options.Save();}}
 public void Rumble(){Interlocked.Exchange(ref testRumble,1);}
 public void SetBridge(bool value){lock(gate){Options.Bridge=value;Options.Save();if(!value)RemoveTarget();}}
 public void SetDeadzone(int n){lock(gate){Options.Deadzone=n;Options.Save();}}
 static bool Ok(uint r){return r==0x20000000;}
 void AddTarget(){if(target!=IntPtr.Zero)return;try{if(client==IntPtr.Zero){client=Native.vigem_alloc();uint e=Native.vigem_connect(client);if(!Ok(e)){Native.vigem_free(client);client=IntPtr.Zero;throw new Exception("ViGEmBus: 0x"+e.ToString("X"));}}
  target=Native.vigem_target_x360_alloc();uint r=Native.vigem_target_add(client,target);if(!Ok(r)){Native.vigem_target_free(target);target=IntPtr.Zero;throw new Exception("Xbox: 0x"+r.ToString("X"));}uint notification=Native.vigem_target_x360_register_notification(client,target,feedback,IntPtr.Zero);if(!Ok(notification))Log("Rumble registration: "+notification.ToString("X"));uint slot;Slot=Ok(Native.vigem_target_x360_get_user_index(client,target,out slot))?(int)slot:-1;OutputStatus="Xbox 360 активен · слот "+(Slot+1);
 }catch(Exception ex){OutputStatus="Не удалось включить: "+ex.Message;}}
 void RemoveTarget(){if(target!=IntPtr.Zero){Native.vigem_target_x360_update(client,target,new Native.Report());Native.vigem_target_x360_unregister_notification(target);Interlocked.Exchange(ref gameMotors,0);Native.vigem_target_remove(client,target);Native.vigem_target_free(target);target=IntPtr.Zero;}Slot=-1;OutputStatus="Xbox-режим выключен";}
 public static bool Parse(byte[] b,int n,long count,out PadState s){s=null;if(n<10)return false;int o=b[0]==0x11?3:b[0]==1?1:-1;if(o<0||n<o+9)return false;
  s=new PadState();s.reportId=b[0];s.packets=count+1;s.lx=b[o];s.ly=b[o+1];s.rx=b[o+2];s.ry=b[o+3];s.lt=b[o+7];s.rt=b[o+8];byte a=b[o+4],c=b[o+5];ushort k=0;
  int hat=a&15;if(hat==0||hat==1||hat==7)k|=1;if(hat>=3&&hat<=5)k|=2;if(hat>=5&&hat<=7)k|=4;if(hat>=1&&hat<=3)k|=8;
  if((a&32)!=0)k|=0x1000;if((a&64)!=0)k|=0x2000;if((a&16)!=0)k|=0x4000;if((a&128)!=0)k|=0x8000;
  if((c&1)!=0)k|=0x100;if((c&2)!=0)k|=0x200;if((c&16)!=0)k|=0x20;if((c&32)!=0)k|=0x10;if((c&64)!=0)k|=0x40;if((c&128)!=0)k|=0x80;
  if((b[o+6]&1)!=0)k|=0x400;s.buttons=k;
  if(n>o+29){int level=b[o+29]&15;if(level<=10)s.battery=Math.Min(100,level*10);}return true;
 }
 public static void Axis(byte x,byte y,int dz,out short ox,out short oy){double a=(x-127.5)/127.5,b=(127.5-y)/127.5,m=Math.Sqrt(a*a+b*b),d=dz/100.0;if(m<=d){ox=oy=0;return;}double scale=Math.Min(1,(m-d)/(1-d))/m;ox=(short)Math.Round(a*scale*32767);oy=(short)Math.Round(b*scale*32767);}
 public static Native.Report Map(PadState s,int dz,bool invertX=false,bool invertY=false){Native.Report r=new Native.Report();r.buttons=s.buttons;r.lt=s.lt;r.rt=s.rt;Axis(s.lx,s.ly,dz,out r.lx,out r.ly);Axis(s.rx,s.ry,dz,out r.rx,out r.ry);if(invertX)r.rx=(short)-r.rx;if(invertY)r.ry=(short)-r.ry;return r;}
 public static byte[] Output(bool bt,Color c,byte motor){byte[] b=new byte[bt?78:32];int o;if(bt){b[0]=0x11;b[1]=0xC0;b[3]=3;o=6;}else{b[0]=5;b[1]=3;o=4;}b[o]=motor;b[o+1]=motor;b[o+2]=c.R;b[o+3]=c.G;b[o+4]=c.B;if(bt){uint crc=0xFFFFFFFF;crc=Crc(crc,0xA2);for(int i=0;i<74;i++)crc=Crc(crc,b[i]);crc=~crc;Array.Copy(BitConverter.GetBytes(crc),0,b,74,4);}return b;}
 static uint Crc(uint c,byte v){c^=v;for(int j=0;j<8;j++)c=(c&1)!=0?(c>>1)^0xEDB88320:c>>1;return c;}
 bool SendLight(byte motor){return SendMotors(motor,motor);} bool SendMotors(byte large,byte small){lock(gate){if(output==null||output.IsInvalid||output.IsClosed)return false;byte[] b=Output(DevicePath.Contains("00001124"),ColorTranslator.FromWin32(Options.Color),0);int off=b[0]==0x11?6:4;b[off]=small;b[off+1]=large;if(b[0]==0x11){uint crc=0xFFFFFFFF;crc=Crc(crc,0xA2);for(int i=0;i<74;i++)crc=Crc(crc,b[i]);Array.Copy(BitConverter.GetBytes(~crc),0,b,74,4);}bool ok=Native.HidD_SetOutputReport(output,b,b.Length);LightStatus=ok?"Команда цвета отправлена · проверь подсветку":"Устройство отклонило команду цвета ("+Marshal.GetLastWin32Error()+")";return ok;}}
 void Loop(){while(Running){try{string p=Native.Find();if(p==null){Status="Подключи Magic Ghost P4 по Bluetooth или USB";Thread.Sleep(1200);continue;}DevicePath=p;
   SafeFileHandle h=Native.CreateFile(p,0x80000000,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero);if(h.IsInvalid){h.Dispose();Status="Нет доступа к контроллеру. Закрой DS4Windows и повтори";Thread.Sleep(1500);continue;}
   int reportLength=547;IntPtr prep;if(Native.HidD_GetPreparsedData(h,out prep)){try{Native.Caps caps;Native.HidP_GetCaps(prep,out caps);reportLength=caps.input;}finally{Native.HidD_FreePreparsedData(prep);}}
   input=new FileStream(h,FileAccess.Read,reportLength,true);lock(gate){output=Native.CreateFile(p,0xC0000000,3,IntPtr.Zero,3,0,IntPtr.Zero);lightDirty=true;}
   byte[] buffer=new byte[reportLength];lastSeen=DateTime.UtcNow;DateTime lastLight=DateTime.MinValue,rumbleUntil=DateTime.MinValue;Task<int> read=input.ReadAsync(buffer,0,buffer.Length);bool neutral=false;
   while(Running){if(read.Wait(20)){int n=read.Result;if(n==0)break;PadState s;if(Parse(buffer,n,State.packets,out s)){State=s;Connected=true;Status="Magic Ghost P4 · "+(p.Contains("00001124")?"Bluetooth":"USB")+" · HID 054C:09CC";lastSeen=DateTime.UtcNow;neutral=false;
      lock(gate){if(Options.Bridge){AddTarget();if(target!=IntPtr.Zero){uint r=Native.vigem_target_x360_update(client,target,Map(s,Options.Deadzone,Options.InvertX,Options.InvertY));if(!Ok(r)){RemoveTarget();OutputStatus="Сбой передачи Xbox: 0x"+r.ToString("X");}else if(s.packets%128==0){uint index;if(Ok(Native.vigem_target_x360_get_user_index(client,target,out index))){Slot=(int)index;OutputStatus="Xbox 360 активен · слот "+(Slot+1);}}}}else RemoveTarget();}}
     read=input.ReadAsync(buffer,0,buffer.Length);}
    if((DateTime.UtcNow-lastSeen).TotalMilliseconds>500&&!neutral){lock(gate){if(target!=IntPtr.Zero)Native.vigem_target_x360_update(client,target,new Native.Report());}neutral=true;}
    if((DateTime.UtcNow-lastSeen).TotalSeconds>4){Status="Нет данных от контроллера · переподключение…";break;}
    if(Interlocked.Exchange(ref testRumble,0)==1){rumbleUntil=DateTime.UtcNow.AddMilliseconds(350);SendLight(100);lastLight=DateTime.UtcNow;}
    if(rumbleUntil!=DateTime.MinValue&&DateTime.UtcNow>=rumbleUntil){SendLight(0);lastMotors=-1;rumbleUntil=DateTime.MinValue;}
    if((DateTime.UtcNow-foregroundCheck).TotalMilliseconds>250){foregroundCheck=DateTime.UtcNow;uint process;Native.GetWindowThreadProcessId(Native.GetForegroundWindow(),out process);try{fortniteActive=Process.GetProcessById((int)process).ProcessName.StartsWith("FortniteClient");}catch{fortniteActive=false;}}int motors=ReadGameMotors();if(motors==0&&FortniteFallback&&fortniteActive&&State.rt>30){int power=Math.Max(65,Strength*255/100);motors=(power<<8)|(power/2);}if(Continuous){int power=Strength*255/100;motors=(power<<8)|power;}if(neutral)motors=0;if(rumbleUntil==DateTime.MinValue&&motors!=lastMotors){if(SendMotors((byte)(motors>>8),(byte)motors)){lastMotors=motors;if(motors!=0)Log("HID rumble sent="+motors);}}if(lightDirty&&(DateTime.UtcNow-lastLight).TotalMilliseconds>500){SendMotors((byte)(motors>>8),(byte)motors);lightDirty=false;lastLight=DateTime.UtcNow;}
   }
  }catch(Exception ex){Status="Переподключение: "+ex.GetBaseException().Message;Log(ex.GetBaseException().Message);}finally{Connected=false;Continuous=false;lock(gate){SendMotors(0,0);lastMotors=-1;RemoveTarget();if(output!=null){output.Dispose();output=null;}}if(input!=null){input.Dispose();input=null;}}if(Running)Thread.Sleep(800);}
  lock(gate){RemoveTarget();if(client!=IntPtr.Zero){Native.vigem_disconnect(client);Native.vigem_free(client);client=IntPtr.Zero;}}
 }
 public static void Log(string s){try{Directory.CreateDirectory(Options.Dir);string p=Path.Combine(Options.Dir,"log.txt");if(File.Exists(p)&&new FileInfo(p).Length>500000)File.WriteAllText(p,"");File.AppendAllText(p,DateTime.Now.ToString("s")+" "+s+Environment.NewLine);}catch{}}
 public string Diagnostic(){StringBuilder b=new StringBuilder();b.AppendLine("Ghost Control 1.2 / "+DateTime.Now.ToString("s"));b.AppendLine("Устройство: "+Status);b.AppendLine("Путь: "+DevicePath);b.AppendLine("Выход: "+OutputStatus);b.AppendLine("Подсветка: "+LightStatus);b.AppendLine("Ненулевых импульсов: "+NonzeroFeedback);b.AppendLine("Команд вибрации Xbox: "+FeedbackCount+"; motors="+gameMotors+"; continuous="+Continuous);PadState s=State;b.AppendLine("Отчёт HID: "+s.reportId+"; пакетов: "+s.packets+"; батарея: "+s.battery);b.AppendLine("LX="+s.lx+" LY="+s.ly+" RX="+s.rx+" RY="+s.ry+" LT="+s.lt+" RT="+s.rt+" buttons="+s.buttons.ToString("X4"));Native.Report expected=Map(s,Options.Deadzone,Options.InvertX,Options.InvertY);b.AppendLine("Ожидаемый Xbox: LX="+expected.lx+" LY="+expected.ly+" RX="+expected.rx+" RY="+expected.ry);for(uint i=0;i<4;i++){Native.XState x;uint result=Native.XInputGetState(i,out x);b.AppendLine("XInput "+(i+1)+": "+(result==0?"подключён, buttons="+x.report.buttons.ToString("X4")+", packet="+x.packet+", LX="+x.report.lx+" LY="+x.report.ly+" RX="+x.report.rx+" RY="+x.report.ry:"не подключён"));}b.AppendLine("Steam: "+Process.GetProcessesByName("steam").Length);b.AppendLine("XOutput: "+Process.GetProcessesByName("XOutput").Length);return b.ToString();}
 public void Dispose(){Continuous=false;SendMotors(0,0);Running=false;FileStream f=input;if(f!=null)try{f.Dispose();}catch{}if(worker!=null)try{worker.Wait(4000);}catch{}}
}
class PadView : Control {
 public PadState State=new PadState();public int Deadzone=8;
 public PadView(){DoubleBuffered=true;Height=210;BackColor=Color.FromArgb(31,35,49);}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var pen=new Pen(Color.FromArgb(79,87,113),2))using(var brush=new SolidBrush(Color.FromArgb(141,122,255)))using(var text=new SolidBrush(Color.White)){
  for(int i=0;i<2;i++){int cx=115+i*210,cy=93;g.DrawEllipse(pen,cx-62,cy-62,124,124);g.DrawLine(pen,cx-62,cy,cx+62,cy);g.DrawLine(pen,cx,cy-62,cx,cy+62);float d=62*Deadzone/100f;g.DrawEllipse(pen,cx-d,cy-d,d*2,d*2);byte x=i==0?State.lx:State.rx,y=i==0?State.ly:State.ry;g.FillEllipse(brush,cx+(x-127.5f)/127.5f*57-7,cy+(y-127.5f)/127.5f*57-7,14,14);g.DrawString(i==0?"Левый стик":"Правый стик",Font,text,cx-43,165);}
  g.DrawString("L2  "+State.lt+" / 255\nR2  "+State.rt+" / 255",Font,text,438,40);
  string[] names={"↑","↓","←","→","Options","Share","L3","R3","L1","R1","PS","","×","○","□","△"};StringBuilder s=new StringBuilder();for(int i=0;i<16;i++)if((State.buttons&(1<<i))!=0)s.Append(names[i]+"  ");g.DrawString("Нажато: "+s,Font,text,438,103);
 }}
}
class Navigation : Panel {
 public class Pages {
  Navigation owner;public Pages(Navigation o){owner=o;}
  public void AddRange(TabPage[] pages){foreach(var page in pages)owner.Add(page);}
 }
 public readonly Pages TabPages;FlowLayoutPanel sidebar;Panel content;Button active;
 public Navigation(){TabPages=new Pages(this);BackColor=Color.FromArgb(22,25,36);sidebar=new FlowLayoutPanel{Dock=DockStyle.Left,Width=170,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(0,0,10,0)};content=new Panel{Dock=DockStyle.Fill,BackColor=Color.FromArgb(31,35,49)};Controls.Add(content);Controls.Add(sidebar);}
 void Add(TabPage page){var button=new Button{Text=page.Text,Width=158,Height=49,FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=Color.FromArgb(31,35,49),TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(12,0,0,0),Margin=new Padding(0,0,0,8)};button.FlatAppearance.BorderSize=0;sidebar.Controls.Add(button);var body=new Panel{Dock=DockStyle.Fill,Visible=false,Padding=new Padding(14)};while(page.Controls.Count>0)body.Controls.Add(page.Controls[0]);content.Controls.Add(body);button.Click+=(sender,a)=>{foreach(Control c in content.Controls)c.Visible=false;body.Visible=true;if(active!=null)active.BackColor=Color.FromArgb(31,35,49);button.BackColor=Color.FromArgb(71,61,126);active=button;};if(active==null){body.Visible=true;button.BackColor=Color.FromArgb(71,61,126);active=button;}}
}
class MainForm : Form {
 Engine engine;Options options;NotifyIcon tray;System.Windows.Forms.Timer timer;Label status,output,details,led,steam;PadView pad;bool quitting;CheckBox bridge,startup;const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
 public MainForm(Engine e,bool minimized){engine=e;options=e.Options;Text="Ghost Control · Magic Ghost P4";Size=new Size(1100,850);MinimumSize=new Size(1060,800);StartPosition=FormStartPosition.CenterScreen;BackColor=Color.FromArgb(22,25,36);ForeColor=Color.White;Font=new Font("Segoe UI",10.5f);Icon=File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"GhostControl.ico"))?new Icon(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"GhostControl.ico"),32,32):SystemIcons.Application;
  var root=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(20),RowCount=4,ColumnCount=1};root.RowStyles.Add(new RowStyle(SizeType.Absolute,66));root.RowStyles.Add(new RowStyle(SizeType.Absolute,58));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,64));Controls.Add(root);
  root.Controls.Add(new Label{Text="GHOST CONTROL",Font=new Font("Segoe UI",23,FontStyle.Bold),Dock=DockStyle.Fill},0,0);
  status=new Label{Dock=DockStyle.Fill,ForeColor=Color.FromArgb(177,163,255)};root.Controls.Add(status,0,1);
  var tabs=new Navigation{Dock=DockStyle.Fill};root.Controls.Add(tabs,0,2);TabPage game=Page("Контроллер"),lighting=Page("Подсветка"),vibration=Page("Вибрация"),help=Page("Помощь");
  var gp=Flow(game);bridge=new CheckBox{Text="Xbox-режим для игр (ViGEmBus)",Checked=options.Bridge,AutoSize=true,Margin=new Padding(8,15,8,8)};bridge.CheckedChanged+=(s,a)=>engine.SetBridge(bridge.Checked);gp.Controls.Add(bridge);
  output=TextLabel("",38);gp.Controls.Add(output);pad=new PadView{Width=740};gp.Controls.Add(pad);details=TextLabel("",30);gp.Controls.Add(details);
  var row=new FlowLayoutPanel{Width=740,Height=45};row.Controls.Add(new Label{Text="Мёртвая зона:",AutoSize=true,Padding=new Padding(0,7,0,0)});var dz=new NumericUpDown{Minimum=0,Maximum=30,Value=options.Deadzone,Width=65};dz.ValueChanged+=(s,a)=>engine.SetDeadzone((int)dz.Value);row.Controls.Add(dz);row.Controls.Add(new Label{Text="% · применяется к виртуальному Xbox",AutoSize=true,Padding=new Padding(0,7,0,0)});gp.Controls.Add(row);
  var axes=new FlowLayoutPanel{Width=740,Height=45};var ix=new CheckBox{Text="Инверсия правого X",Checked=options.InvertX,AutoSize=true};var iy=new CheckBox{Text="Инверсия правого Y",Checked=options.InvertY,AutoSize=true};ix.CheckedChanged+=(sender,a)=>{options.InvertX=ix.Checked;options.Save();};iy.CheckedChanged+=(sender,a)=>{options.InvertY=iy.Checked;options.Save();};axes.Controls.Add(ix);axes.Controls.Add(iy);gp.Controls.Add(axes);
  startup=new CheckBox{Text="Запускать при входе в Windows · в трее",AutoSize=true,Checked=IsStartup()};startup.CheckedChanged+=(s,a)=>{try{using(var key=Registry.CurrentUser.CreateSubKey(RunKey)){if(startup.Checked)key.SetValue("GhostControl","\""+Application.ExecutablePath+"\" --minimized");else key.DeleteValue("GhostControl",false);}}catch(Exception ex){MessageBox.Show(ex.Message);}};gp.Controls.Add(startup);
  var lp=Flow(lighting);lp.Controls.Add(TextLabel("Выбери цвет. Он сохранится и отправится после подключения.\nПоддержка зависит от электроники конкретного P4.",65));var colors=new FlowLayoutPanel{Width=740,Height=60};foreach(Color c in new[]{Color.FromArgb(110,80,255),Color.Blue,Color.Cyan,Color.Lime,Color.Red,Color.HotPink,Color.White,Color.Black}){Color cc=c;Button b=new Button{BackColor=c,Width=65,Height=40,FlatStyle=FlatStyle.Flat,Text=c==Color.Black?"Выкл":""};b.Click+=(s,a)=>engine.SetColor(cc);colors.Controls.Add(b);}lp.Controls.Add(colors);lp.Controls.Add(Button("Свой цвет…",()=>{using(var d=new ColorDialog{Color=ColorTranslator.FromWin32(options.Color),FullOpen=true})if(d.ShowDialog()==DialogResult.OK)engine.SetColor(d.Color);}));led=TextLabel("",70);lp.Controls.Add(led);lp.Controls.Add(TextLabel("Выбранный цвет сохраняется автоматически.",65));
  var vp=Flow(vibration);var fallback=new CheckBox{Text="Вибрация от R2 в Fortnite (запасной режим)",AutoSize=true,Checked=true};fallback.CheckedChanged+=(sender,a)=>engine.FortniteFallback=fallback.Checked;vp.Controls.Add(fallback);vp.Controls.Add(TextLabel("Если Fortnite не присылает эффекты, нажатие R2 включает моторы.\nРаботает только в активном окне Fortnite. Это отклик на курок.",65));vp.Controls.Add(TextLabel("ВИБРАЦИЯ / СВОЙ РЕЖИМ",40));vp.Controls.Add(TextLabel("Непрерывная вибрация работает, пока ты её не остановишь.\nПосле отключения контроллера режим сбрасывается.",65));var strength=new TrackBar{Minimum=0,Maximum=100,Value=35,TickFrequency=10,Width=700};var strengthLabel=TextLabel("Сила: 35%",35);strength.ValueChanged+=(sender,a)=>{engine.Strength=strength.Value;strengthLabel.Text="Сила: "+strength.Value+"%";};vp.Controls.Add(strengthLabel);vp.Controls.Add(strength);var continuous=new CheckBox{Text="Непрерывная вибрация",AutoSize=true};continuous.CheckedChanged+=(sender,a)=>engine.Continuous=continuous.Checked;vp.Controls.Add(continuous);vp.Controls.Add(Button("■ ОСТАНОВИТЬ ВИБРАЦИЮ",()=>{continuous.Checked=false;engine.Continuous=false;engine.Strength=0;strength.Value=0;}));vp.Controls.Add(Button("Короткий тест",()=>engine.Rumble()));var feedbackLabel=TextLabel("",40);vp.Controls.Add(feedbackLabel);var feedbackTimer=new System.Windows.Forms.Timer{Interval=300};feedbackTimer.Tick+=(sender,a)=>{feedbackLabel.Text="Xbox: "+engine.FeedbackCount+" · ненулевых импульсов: "+engine.NonzeroFeedback;if(!engine.Continuous&&continuous.Checked)continuous.Checked=false;};feedbackTimer.Start();FormClosed+=(sender,a)=>feedbackTimer.Dispose();vp.Controls.Add(TextLabel("В обычном режиме вибрацией управляет игра.\nНепрерывный режим временно заменяет команды игры.",70));
  var hp=Flow(help);steam=TextLabel("",60);hp.Controls.Add(steam);hp.Controls.Add(Button("Закрыть Steam штатно",()=>{if(Process.GetProcessesByName("steam").Length>0){string p;using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam")){p=k==null?null:k.GetValue("SteamExe") as string;}if(p!=null)Process.Start(p,"-shutdown");}}));hp.Controls.Add(TextLabel("Для Fortnite:\n1. Закрой другие программы переназначения (DS4Windows, reWASD).\n2. Включи Xbox-режим здесь. Нажатия должны отображаться на вкладке «Контроллер».\n3. В Fortnite → Мышь и клавиатура: Ignore Controller Input = Off;\n    Lock Input Method as Mouse = Off.\n4. Если курсор всё ещё двигается от геймпада, закрой Steam и перезапусти игру.\n5. При двойных нажатиях потребуется настройка HidHide; автоматически\n    скрывать физический контроллер эта версия не будет.",205));hp.Controls.Add(Button("Открыть проверку Windows (joy.cpl)",()=>Process.Start("control.exe","joy.cpl")));hp.Controls.Add(Button("Сохранить диагностику на рабочий стол",()=>{string p=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"GhostControl-diagnostic.txt");File.WriteAllText(p,engine.Diagnostic(),Encoding.UTF8);MessageBox.Show("Сохранено: "+p);}));
  tabs.TabPages.AddRange(new[]{game,lighting,vibration,help});
  var footer=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft,WrapContents=false,Padding=new Padding(0,12,0,0),Margin=new Padding(0)};var exit=Button("Завершить",()=>{quitting=true;Close();});var minimize=Button("Свернуть в трей",()=>Hide());foreach(var b in new[]{exit,minimize}){b.AutoSize=false;b.Size=new Size(158,38);b.FlatAppearance.BorderSize=0;b.Margin=new Padding(10,0,0,0);}exit.BackColor=Color.FromArgb(38,42,58);footer.Controls.Add(exit);footer.Controls.Add(minimize);root.Controls.Add(footer,0,3);
  tray=new NotifyIcon{Icon=Icon,Text="Ghost Control · Magic Ghost P4",Visible=true};var menu=new ContextMenuStrip();menu.Items.Add("Открыть",null,(s,a)=>ShowWindow());menu.Items.Add("Завершить",null,(s,a)=>{quitting=true;Close();});tray.ContextMenuStrip=menu;tray.DoubleClick+=(s,a)=>ShowWindow();FormClosing+=(s,a)=>{if(!quitting&&a.CloseReason==CloseReason.UserClosing){a.Cancel=true;Hide();}};FormClosed+=(s,a)=>{timer.Stop();tray.Dispose();};
  timer=new System.Windows.Forms.Timer{Interval=100};timer.Tick+=(s,a)=>RefreshState();timer.Start();if(minimized)Shown+=(s,a)=>Hide();
 }
 void ShowWindow(){Show();WindowState=FormWindowState.Normal;Activate();}
 static bool IsStartup(){using(var k=Registry.CurrentUser.OpenSubKey(RunKey))return k!=null&&k.GetValue("GhostControl")!=null;}
 static TabPage Page(string title){return new TabPage(title){BackColor=Color.FromArgb(31,35,49),ForeColor=Color.White,Padding=new Padding(10)};}
 static FlowLayoutPanel Flow(TabPage page){var p=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true};page.Controls.Add(p);return p;}
 static Label TextLabel(string s,int height){return new Label{Text=s,Width=740,Height=height,Margin=new Padding(8,5,8,3)};}
 static Button Button(string s,Action action){var b=new Button{Text=s,AutoSize=true,Height=32,BackColor=Color.FromArgb(65,57,104),ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Margin=new Padding(6)};b.Click+=(sender,args)=>{try{action();}catch(Exception ex){MessageBox.Show(ex.Message,"Ghost Control");}};return b;}
 int ticks;
 void RefreshState(){status.Text=engine.Status;output.Text=engine.OutputStatus;PadState s=engine.State;pad.State=engine.Connected?s:new PadState();pad.Deadzone=options.Deadzone;pad.Invalidate();details.Text="Пакетов: "+s.packets+" · батарея: "+(s.battery<0?"нет данных":s.battery+"% (данные контроллера)");led.Text=engine.LightStatus;if(ticks++%20==0){string conflicts=string.Join(", ",new[]{"XOutput","DS4Windows","reWASD"}.Where(n=>Process.GetProcessesByName(n).Length>0));steam.Text=conflicts.Length>0?"Другие программы: "+conflicts+". Останови в них эмуляцию.\nSteam тоже может двигать курсор через раскладку рабочего стола.":Process.GetProcessesByName("steam").Length>0?"Steam запущен. Его раскладка рабочего стола может двигать курсор.\nЕсли это мешает игре, закрой Steam кнопкой ниже.":"Другие известные эмуляторы не обнаружены. Можно запускать игру.";}}
}
static class Program {
 [STAThread] static int Main(string[] args){Native.SetCurrentProcessExplicitAppUserModelID("Mapkee.GhostControl");Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Options o=Options.Load();
  if(args.Contains("--self-test")){try{SelfTest();File.WriteAllText("self-test.txt","PASS: parsing, buttons, axes, output report CRC\r\n");return 0;}catch(Exception ex){File.WriteAllText("self-test.txt",ex.ToString());return 1;}}
  using(var mutex=new Mutex(false,@"Local\MagicGhostControl")){bool acquired;try{acquired=mutex.WaitOne(0);}catch(AbandonedMutexException){acquired=true;}if(!acquired){if(!args.Contains("--minimized"))MessageBox.Show("Ghost Control уже работает. Открой значок в трее.");return 0;}
   using(Engine e=new Engine(o)){e.Start();if(args.Contains("--diagnose")||args.Contains("--rumble-diagnose")){Thread.Sleep(5000);if(args.Contains("--rumble-diagnose")&&e.Slot>=0){var v=new Native.Vibration{large=40000,small=40000};uint result=Native.XInputSetState((uint)e.Slot,ref v);Thread.Sleep(500);v.large=v.small=0;Native.XInputSetState((uint)e.Slot,ref v);Thread.Sleep(500);Engine.Log("XInputSetState test result="+result+" callbacks="+e.FeedbackCount);}Thread.Sleep(3000);File.WriteAllText("diagnostic.txt",e.Diagnostic(),Encoding.UTF8);}else Application.Run(new MainForm(e,args.Contains("--minimized")));}mutex.ReleaseMutex();}return 0;
 }
 static void Assert(bool b,string m){if(!b)throw new Exception(m);}
 static void SelfTest(){using(var engine=new Engine(new Options())){engine.FeedTest(100,50);engine.FeedTest(0,0);Assert(engine.ReadGameMotors()!=0,"short pulse retained");Thread.Sleep(85);Assert(engine.ReadGameMotors()==0,"pulse stops after hold");}Assert(!new Options().InvertX&&!new Options().InvertY,"default inversion off");var stick=new PadState{rx=255,ry=0};var normal=Engine.Map(stick,8);var inverted=Engine.Map(stick,8,true,true);Assert(inverted.rx==-normal.rx&&inverted.ry==-normal.ry,"right stick inversion");byte[] p=new byte[64];p[0]=1;p[1]=p[2]=p[3]=p[4]=128;p[5]=0x28;p[8]=42;p[9]=255;PadState s;Assert(Engine.Parse(p,p.Length,0,out s),"USB parse");Assert(s.buttons==0x1000&&s.lt==42&&s.rt==255,"cross and triggers");var r=Engine.Map(s,8);Assert(r.lx==0&&r.ly==0,"center deadzone");short x,y;Engine.Axis(255,0,0,out x,out y);Assert(x>23000&&y>23000,"diagonal normalized");Engine.Axis(0,128,8,out x,out y);Assert(x< -32700,"full range");p[5]=1;Engine.Parse(p,p.Length,0,out s);Assert(s.buttons==9,"hat diagonal");byte[] bt=new byte[78];bt[0]=0x11;Array.Copy(p,1,bt,3,63);Engine.Parse(bt,bt.Length,0,out s);Assert(s.buttons==9,"BT offset");Assert(!Engine.Parse(new byte[5],5,0,out s),"short report");byte[] b=Engine.Output(true,Color.FromArgb(10,20,30),0);Assert(b.Length==78&&b[8]==10&&b[9]==20&&b[10]==30,"BT RGB offset");uint crc=0xFFFFFFFF;byte[] all=new byte[75];all[0]=0xA2;Array.Copy(b,0,all,1,74);foreach(byte v in all){crc^=v;for(int j=0;j<8;j++)crc=(crc&1)!=0?(crc>>1)^0xEDB88320:crc>>1;}Assert(BitConverter.ToUInt32(b,74)==~crc,"CRC");b=Engine.Output(false,Color.Red,0);Assert(b[0]==5&&b[6]==255,"USB RGB offset");}
}
}
