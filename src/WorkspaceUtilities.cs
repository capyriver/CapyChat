using System.Diagnostics;
namespace LocalChat;
partial class MainWindow {
 /// <summary>Opens a fixed https page (connector documentation) in the system browser.</summary>
 static void OpenTrustedPage(string url){
  if(!Uri.TryCreate(url,UriKind.Absolute,out var u)||u.Scheme!=Uri.UriSchemeHttps)throw new Exception("Можно открыть только https-ссылку.");
  Process.Start(new ProcessStartInfo(u.AbsoluteUri){UseShellExecute=true})?.Dispose();
 }

 System.Threading.Timer? statsTimer;readonly SystemStats stats=new();
 /// <summary>The UI asks for load figures only while the load panel is visible.</summary>
 void SetStatsWatch(bool on){
  statsTimer?.Dispose();statsTimer=null;if(!on)return;
  statsTimer=new System.Threading.Timer(_=>{try{var sample=stats.Read();if(!closing&&IsHandleCreated)BeginInvoke(()=>Post("sysStats",sample));}catch{}},null,0,2000);
 }
}
