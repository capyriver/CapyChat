using System.Diagnostics;
namespace LocalChat;
/// <summary>CapyBrowser (github.com/capyriver/CapyBrowser) is the browser for the local model: a stdio MCP server
/// that drives the user's own Chrome / Edge / Brave / Chromium / Vivaldi over CDP and turns every page into a short
/// text view with numbered elements, so even a 4B model can click and type precisely.
/// The project website and its one-line web installers were retired; install comes straight from the GitHub repository.
/// CapyBrowser's own local web panel ("capybrowser ui", 127.0.0.1) and its capy.yaml secrets are not used by the app:
/// other MCP services are connected in the app itself through OAuth.</summary>
static class CapyBrowser {
 public const string Id="capybrowser";
 public const string Repository="https://github.com/capyriver/CapyBrowser";
 public const string Archive="https://github.com/capyriver/CapyBrowser/archive/refs/heads/main.zip";
 public const string GitSource="git+https://github.com/capyriver/CapyBrowser";
 public const string UvInstaller="https://astral.sh/uv/install.ps1";
 public static readonly string[] Tools={"web_search","open_url","click","type_text","scroll","go_back"};
 public static readonly McpPreset Preset=new(Id,"CapyBrowser · браузер для модели",
  "Поиск в интернете, открытие страниц, клики, ввод текста и прокрутка в твоём Chrome, Edge, Brave, Chromium или Vivaldi. Каждая страница сжимается в короткий текст с пронумерованными элементами, чтобы даже маленькая локальная модель точно нажимала нужное.",
  Repository,"capybrowser","main",
  "Нужны uv и браузер на Chromium (Chrome, Edge, Brave, Chromium, Vivaldi). Firefox и Safari не поддерживаются. Код: "+Repository+" · MIT.","","none","browser","capy");

 static string UserBin=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".local","bin");
 static string? OnPath(string name){
  foreach(var dir in (Environment.GetEnvironmentVariable("PATH")??"").Split(Path.PathSeparator,StringSplitOptions.RemoveEmptyEntries)){
   try{var candidate=Path.Combine(dir.Trim('"'),name);if(File.Exists(candidate))return candidate;}catch(ArgumentException){}
  }
  return null;
 }
 static string? Find(string exe){var local=Path.Combine(UserBin,exe);return File.Exists(local)?local:OnPath(exe);}
 public static string? Uv=>Find("uv.exe");
 public static string? Uvx=>Find("uvx.exe");
 public static string? Executable=>Find("capybrowser.exe");
 public static object Status()=>new{installed=Executable!=null,uv=Uv!=null,path=Executable??"",repository=Repository,tools=Tools};

 static ProcessStartInfo Stdio(string file,string root){
  var info=new ProcessStartInfo(file){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=root,
   StandardInputEncoding=new System.Text.UTF8Encoding(false),StandardOutputEncoding=new System.Text.UTF8Encoding(false),StandardErrorEncoding=new System.Text.UTF8Encoding(false)};
  info.Environment["CAPYBROWSER_CONFIG"]=ConfigPath;
  return info;
 }
 /// <summary>Start command for the MCP connection: the installed tool, or uvx from the official repository.</summary>
 public static ProcessStartInfo Start(string root){
  if(Executable is string exe)return Stdio(exe,root);
  if(Uvx is string uvx){var info=Stdio(uvx,root);info.ArgumentList.Add("--from");info.ArgumentList.Add(GitSource);info.ArgumentList.Add("capybrowser");return info;}
  throw new McpRuntimeException("CapyBrowser не установлен. Открой окно CapyBrowser и нажми «Установить».");
 }
 /// <summary>Installs or updates CapyBrowser with uv straight from the GitHub repository.</summary>
 /// <summary>Returns uv, installing it with Astral's official installer when allowed and missing.</summary>
 public static async Task<string> EnsureUv(bool installUv,CancellationToken ct){
  if(Uv is string found)return found;
  if(!installUv)throw new McpRuntimeException("uv не найден.");
  var shell=Path.Combine(Environment.SystemDirectory,"WindowsPowerShell","v1.0","powershell.exe");
  var setup=await SafeProcess.Run(shell,new[]{"-NoProfile","-ExecutionPolicy","ByPass","-Command","irm "+UvInstaller+" | iex"},300,ct);
  return setup.Exit==0&&Uv is string uv?uv:throw new McpRuntimeException("Не удалось установить uv. Установи его вручную: https://docs.astral.sh/uv/ и повтори.");
 }
 public static async Task<string> Install(bool installUv,CancellationToken ct){
  string uv=await EnsureUv(installUv,ct);
  var install=await SafeProcess.Run(uv,new[]{"tool","install","--force","--quiet",Archive},600,ct);
  if(install.Exit!=0)throw new McpRuntimeException("Установка CapyBrowser не завершена: "+Tail(install.Error.Length>0?install.Error:install.Output));
  await SafeProcess.Run(uv,new[]{"tool","update-shell"},60,ct);
  return Executable??throw new McpRuntimeException("uv завершился без ошибки, но capybrowser.exe не найден в "+UserBin);
 }
 /// <summary>Browser settings only (headed mode, language, page size); kept in the app data folder.</summary>
 public static string ConfigPath=>Path.Combine(AppPaths.Root,"capy.yaml");
 static string Tail(string text){text=text.Trim();return text.Length>400?"…"+text[^400..]:text;}
}
