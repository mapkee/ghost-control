using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Windows.Forms;
class Setup {
 [STAThread] static int Main(){
  try{
   string folder=Path.Combine(Path.GetTempPath(),"GhostControl-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
   using(var zip=new ZipArchive(typeof(Setup).Assembly.GetManifestResourceStream("payload")))zip.ExtractToDirectory(folder);
   var start=new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),@"WindowsPowerShell\v1.0\powershell.exe"),"-NoProfile -ExecutionPolicy Bypass -File \""+Path.Combine(folder,"install.ps1")+"\""){UseShellExecute=false,CreateNoWindow=true};
   using(var p=Process.Start(start)){p.WaitForExit();if(p.ExitCode!=0)throw new Exception("Установка не завершена. Код: "+p.ExitCode);}
   MessageBox.Show("Ghost Control установлен. Ярлык добавлен на рабочий стол.\nПриложение запускается автоматически при входе в Windows.","Ghost Control",MessageBoxButtons.OK,MessageBoxIcon.Information);return 0;
  }catch(Exception e){MessageBox.Show(e.Message,"Ghost Control — ошибка установки");return 1;}
 }
}
