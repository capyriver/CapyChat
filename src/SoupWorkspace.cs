using System.Diagnostics;
namespace LocalChat;
partial class MainWindow {
 object SoupState()=>new{installed=Soup.Executable!=null,version=Soup.Version,uv=CapyBrowser.Uv!=null,
  models=Soup.Models.Select(m=>{bool gguf=false;try{gguf=ModelCatalog.Installed(root,ModelCatalog.Get(m.Gguf));}catch{}
   string? exported=Soup.Exported(root,m);
   return new{m.Id,m.Name,m.Repo,size=m.Params,m.License,bytes=m.Bytes,gguf=m.Gguf,ggufInstalled=gguf,prepared=Soup.Prepared(root,m),trained=Soup.Trained(root,m),exported=exported!=null,
    active=exported!=null&&settings.Mode==2&&ModelCatalog.SamePath(settings.GgufModel,exported)};}).ToArray()};

 /// <summary>One click: uv (if missing), the Soup engine (if missing), soup.yaml for a 4 GB GPU, soup doctor, base weights.</summary>
 async Task SoupDownload(string id){
  RequireIdle();var m=Soup.Get(id);bool engine=Soup.Executable!=null,uv=CapyBrowser.Uv!=null;
  string steps=(uv?"":"• uv — официальный установщик Astral\n")+(engine?"":"• движок Soup "+Soup.Version+": Python 3.12 и PyTorch под твою видеокарту (около 4 ГБ, один раз)\n")+$"• веса {m.Repo}: {m.Bytes/1e9:F1} ГБ с Hugging Face (без аккаунта и токенов)\n• soup.yaml для видеокарты на 4 ГБ: потоковая подгрузка слоёв, 4-бит, batch 1\n• проверка конфигурации командой soup doctor";
  if(!await ConfirmAsync(AppPaths.Product+" · Soup",$"Скачать {m.Name} для дообучения в Soup?\n\n{steps}\n\nSoup дообучает модель (LoRA) на твоих примерах. Чат с моделью работает через движок GGUF этого приложения: до обучения — обычная GGUF-версия, после — твоя обученная.\n\nКод Soup ({Soup.Repository}, Apache-2.0) запускается с правами твоего пользователя Windows. Продолжить?"))return;
  settingUp=true;setupCancel=new();var token=setupCancel.Token;Post("busy",true);Post("setupModel",m.Name+" · Soup");Post("setupBusy",true);
  var progress=new Progress<string>(text=>{if(!closing&&settingUp&&setupCancel?.Token==token){Post("status",text);Post("setupProgress",text);}});Action<string> report=t=>((IProgress<string>)progress).Report(t);
  try{
   if(!uv){report("Soup · устанавливаю uv…");await CapyBrowser.EnsureUv(true,token);}
   if(!engine)await Soup.Install(report,token);
   await Soup.Prepare(root,m,report,token);
   Post("toast",m.Name+" готова к дообучению в Soup. Замени примеры в data/train.jsonl на свои и нажми «Обучить».");Post("status","Soup · "+m.Name+" готова");
  }catch(OperationCanceledException){Post("status","Soup · остановлено. Скачанная часть сохранится.");}
  catch(Exception e){Post("toast","Soup: "+e.Message);Post("status","Soup · не завершено");}
  finally{settingUp=false;setupCancel.Dispose();setupCancel=null;if(!closing){State();Post("setupBusy",false);Post("busy",false);OpenModelCatalog();}}
 }
 /// <summary>Puts the GGUF exported by Soup into the chat, on the llama.cpp engine the app already installed.</summary>
 /// <summary>Soup exports f16 (its own 4-bit step needs a cmake build of llama.cpp); the llama-quantize that ships
 /// with the app's llama.cpp engine turns it into Q4_K_M, which fits a small GPU plus RAM.</summary>
 async Task SoupUseTrained(string id){
  RequireIdle();var m=Soup.Get(id);
  if(string.IsNullOrWhiteSpace(settings.LlamaServer)||!File.Exists(settings.LlamaServer))throw new Exception("Сначала скачай GGUF-версию "+m.Name+" для чата: так установится движок, на котором запустится и обученная модель.");
  string quantized=Soup.Quantized(root,m);
  if(!File.Exists(quantized)){
   string raw=Soup.RawExport(root,m)??throw new Exception("Сначала обучи модель и нажми «В GGUF».");
   string? quantize=new[]{settings.CpuFallbackServer,settings.LlamaServer,settings.VulkanFallbackServer}.Where(s=>!string.IsNullOrWhiteSpace(s)).Select(s=>Path.Combine(Path.GetDirectoryName(s)!,"llama-quantize.exe")).FirstOrDefault(File.Exists);
   if(quantize==null)throw new Exception("Не найден llama-quantize.exe рядом с движком llama.cpp. Скачай GGUF-версию "+m.Name+" для чата и повтори.");
   busy=true;Post("busy",true);Post("status","Soup · сжимаю обученную модель в 4 бита (Q4_K_M)…");
   try{
    var r=await SafeProcess.Run(quantize,new[]{raw,quantized,"Q4_K_M"},3600,CancellationToken.None);
    if(r.Exit!=0||!File.Exists(quantized)){try{File.Delete(quantized);}catch{}throw new Exception("llama-quantize не сжал модель (код "+r.Exit+").");}
    try{File.Delete(raw);}catch{}
   }finally{busy=false;Post("busy",false);}
  }
  string path=quantized;
  StopAir();StopServer();settings.Mode=2;settings.GgufModel=path;settings.FastQwenMode=true;if(settings.ContextTokens<4096)settings.ContextTokens=4096;SaveSettings();State();Post("catalogChanged");
  Post("toast","Обученная модель "+m.Name+" выбрана для чата: "+Path.GetFileName(path));
 }
 void SoupFolder(string id){var home=Soup.Home(root,Soup.Get(id));Directory.CreateDirectory(home);Process.Start(new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),"\""+home+"\""))?.Dispose();}
 async Task SoupDelete(string id){
  RequireIdle();var m=Soup.Get(id);string home=Soup.Home(root,m);if(!Directory.Exists(home))return;
  if(!await ConfirmAsync(AppPaths.Product+" · Soup","Удалить папку Soup для "+m.Name+"?\n\n"+home+"\n\nУдалятся конфиг, твои данные для обучения, обученный адаптер и экспортированный GGUF. Без корзины.\n\nСкачанные веса базы остаются в общем кэше Hugging Face (%USERPROFILE%\\.cache\\huggingface) и используются заново при следующем скачивании."))return;
  string? exported=Soup.Exported(root,m);if(exported!=null&&settings.Mode==2&&ModelCatalog.SamePath(settings.GgufModel,exported)){StopServer();settings.GgufModel="";SaveSettings();}
  Directory.Delete(home,true);State();Post("toast","Папка Soup для "+m.Name+" удалена.");
 }
 /// <summary>Opens a fixed https page (connector documentation, Soup links) in the system browser.</summary>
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
