using System.Diagnostics;
using System.Text;
namespace LocalChat;
/// <summary>Soup (github.com/MakazhanAlpamys/Soup, Apache-2.0) fine-tunes a model from one soup.yaml.
/// Its layer streaming keeps the frozen base in system RAM and sends it to the GPU one decoder layer at a time,
/// which lets a 4 GB laptop GPU train a LoRA adapter on an 8B model. Soup's streamed mode cannot generate text
/// (no KV cache), so chat always runs on the app's own GGUF engine (llama.cpp with --fit splitting layers between
/// VRAM and RAM); Soup is the training engine and hands its result back as GGUF.
/// Every base model here is ungated on Hugging Face: no account and no HF_TOKEN are needed.</summary>
static class Soup {
 public const string Version="0.78.1";
 public const string Package="soup-cli[train]=="+Version;
 public const string Repository="https://github.com/MakazhanAlpamys/Soup";
 public sealed record Model(string Id,string Name,string Repo,string Params,string License,long Bytes,string Gguf);
 /// <summary>Gguf is the matching entry of the app's GGUF catalog, used for chat before and after training.</summary>
 public static readonly Model[] Models={
  new("soup-qwen3-8b","Qwen3 · 8B","Qwen/Qwen3-8B","8B","Apache-2.0",16_380_000_000,"qwen3-8b"),
  new("soup-qwen25-7b","Qwen2.5 · 7B Instruct","Qwen/Qwen2.5-7B-Instruct","7B","Apache-2.0",15_230_000_000,"qwen25-7b"),
  new("soup-coder-7b","Qwen2.5 Coder · 7B","Qwen/Qwen2.5-Coder-7B-Instruct","7B","Apache-2.0",15_230_000_000,"coder-7b"),
  new("soup-mistral-7b","Mistral · 7B Instruct v0.3","mistralai/Mistral-7B-Instruct-v0.3","7B","Apache-2.0",14_500_000_000,"mistral-7b"),
  new("soup-qwen3-4b","Qwen3 · 4B","Qwen/Qwen3-4B","4B","Apache-2.0",8_040_000_000,"qwen3-4b"),
  new("soup-phi35-mini","Phi 3.5 · Mini 3.8B","microsoft/Phi-3.5-mini-instruct","3.8B","MIT",7_640_000_000,"phi35-mini"),
  new("soup-qwen3-17b","Qwen3 · 1.7B","Qwen/Qwen3-1.7B","1.7B","Apache-2.0",4_060_000_000,"qwen3-17b"),
 };
 public static Model Get(string id)=>Models.FirstOrDefault(m=>m.Id==id)??throw new ArgumentException("Нет такой модели Soup");
 static readonly Dictionary<string,string> Links=new(){
  {"site","https://trysoup.dev"},{"repo",Repository},{"tasters","https://t.me/souptasters"},
  {"paper","https://doi.org/10.5281/zenodo.21771064"},
  {"streaming",Repository+"/blob/main/docs/performance-and-quantization.md"}};
 public static string Link(string key)=>Links.TryGetValue(key,out var url)?url:throw new ArgumentException("Нет такой ссылки");

 static string UserBin=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".local","bin");
 public static string? Executable{get{var exe=Path.Combine(UserBin,"soup.exe");return File.Exists(exe)?exe:null;}}
 public static string Home(string root,Model m)=>Path.Combine(root,"soup",m.Id);
 static string Config(string root,Model m)=>Path.Combine(Home(root,m),"soup.yaml");
 public static bool Prepared(string root,Model m)=>File.Exists(Config(root,m))&&File.Exists(Path.Combine(Home(root,m),"weights-ready.txt"));
 public static bool Trained(string root,Model m)=>File.Exists(Path.Combine(Home(root,m),"output","adapter_config.json"));
 /// <summary>The chat-ready file once the app has quantized Soup's export.</summary>
 public static string Quantized(string root,Model m)=>Path.Combine(Home(root,m),"trained-q4_k_m.gguf");
 /// <summary>Soup's own f16 export (soup export --quant f16 writes output.f16.gguf next to soup.yaml).</summary>
 public static string? RawExport(string root,Model m){var home=Home(root,m);if(!Directory.Exists(home))return null;return Directory.EnumerateFiles(home,"*.gguf",SearchOption.TopDirectoryOnly).Where(p=>!string.Equals(Path.GetFullPath(p),Path.GetFullPath(Quantized(root,m)),StringComparison.OrdinalIgnoreCase)).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();}
 public static string? Exported(string root,Model m)=>File.Exists(Quantized(root,m))?Quantized(root,m):RawExport(root,m);

 /// <summary>soup.yaml for a small laptop GPU: layer streaming on, NF4 base, batch 1, short rows, plain LoRA.
 /// These are the keys trysoup.dev documents for "Llama-3.1-8B on a small card"; soup doctor checks them.</summary>
 public static string ConfigText(Model m)=>
$@"# CapyChat AI · Soup · {m.Name}
# Layer streaming (BETA): the frozen base stays in RAM and reaches the GPU one decoder layer
# at a time, so peak VRAM follows one layer, not the whole model. Slower than a resident run.
# Put your own rows into data/train.jsonl (one JSON object per line), then press Train.
base: {m.Repo}
task: sft

data:
  train: ./data/train.jsonl
  format: alpaca
  max_length: 512

training:
  stream_layers: true
  quantization: 4bit
  batch_size: 1
  epochs: 1
  lora:
    r: 16
    target_modules: [q_proj, v_proj]

output: ./output
";
 const string SampleData=
"""
{"instruction": "Ответь кратко: что такое LoRA?", "input": "", "output": "LoRA — небольшой адаптер, который дообучает модель без изменения её основных весов."}
{"instruction": "Translate to English.", "input": "Привет, как дела?", "output": "Hi, how are you?"}
{"instruction": "Сделай из списка одну строку через запятую.", "input": "яблоко\nгруша\nслива", "output": "яблоко, груша, слива"}

""";

 /// <summary>Installs or updates the Soup engine with uv: Python 3.12 and the PyTorch build that matches this GPU.</summary>
 public static async Task<string> Install(Action<string> report,CancellationToken ct){
  string uv=CapyBrowser.Uv??throw new McpRuntimeException("uv не найден.");
  report("Soup · устанавливаю движок: Python 3.12, PyTorch под твою видеокарту и soup-cli "+Version+" (несколько ГБ, один раз)…");
  // sentencepiece and protobuf are needed by llama.cpp's converter behind "soup export --format gguf".
  var r=await Stream(uv,new[]{"tool","install","--force","--python","3.12","--torch-backend","auto","--with","sentencepiece","--with","protobuf",Package},UserBin,report,"Soup · ",3600,ct);
  if(r!=0)throw new McpRuntimeException("Движок Soup не установлен (uv вернул "+r+"). Проверь интернет и место на диске и повтори.");
  return Executable??throw new McpRuntimeException("uv завершился без ошибки, но soup.exe не найден в "+UserBin);
 }
 /// <summary>Python of Soup's own uv tool environment (huggingface_hub comes with soup-cli[train]).</summary>
 static async Task<string> ToolPython(CancellationToken ct){
  string uv=CapyBrowser.Uv??throw new McpRuntimeException("uv не найден.");
  var dir=await SafeProcess.Run(uv,new[]{"tool","dir"},60,ct);
  string python=Path.Combine(dir.Output.Trim(),"soup-cli","Scripts","python.exe");
  return File.Exists(python)?python:throw new McpRuntimeException("Не найдена среда Python движка Soup. Переустанови движок.");
 }
 /// <summary>Writes soup.yaml and sample data, checks the config with soup doctor and downloads the base weights.</summary>
 public static async Task Prepare(string root,Model m,Action<string> report,CancellationToken ct){
  string soup=Executable??throw new McpRuntimeException("Движок Soup не установлен.");
  string home=Home(root,m);Directory.CreateDirectory(Path.Combine(home,"data"));
  File.WriteAllText(Config(root,m),ConfigText(m),new UTF8Encoding(false));
  string data=Path.Combine(home,"data","train.jsonl");if(!File.Exists(data))File.WriteAllText(data,SampleData,new UTF8Encoding(false));
  report("Soup · проверяю конфигурацию (soup doctor)…");
  var doctor=await Stream(soup,new[]{"doctor","--config","soup.yaml"},home,report,"Soup · ",600,ct);
  if(doctor!=0)throw new McpRuntimeException("soup doctor нашёл проблему в конфигурации или окружении. Подробности — в "+Path.Combine(home,"soup-log.txt"));
  long free=new DriveInfo(Path.GetPathRoot(Path.GetFullPath(home))!).AvailableFreeSpace;
  if(free<m.Bytes+5_000_000_000)throw new IOException($"Недостаточно места: для весов {m.Name} нужно около {(m.Bytes+5_000_000_000)/1e9:F0} ГБ.");
  report("Soup · скачиваю веса "+m.Repo+" с Hugging Face…");
  string script="import sys\nfrom huggingface_hub import snapshot_download\nprint(snapshot_download(repo_id=sys.argv[1],allow_patterns=['*.json','model*.safetensors','tokenizer*','*.model','*.txt','*.jinja']))";
  var get=await Stream(await ToolPython(ct),new[]{"-c",script,m.Repo},home,report,m.Name+" · ",6*3600,ct);
  if(get!=0)throw new McpRuntimeException("Веса не скачаны. Повтори: уже скачанная часть сохранится.");
  File.WriteAllText(Path.Combine(home,"weights-ready.txt"),m.Repo+"\n"+DateTime.UtcNow.ToString("O"));
 }
 /// <summary>Training and export run in a visible console window: they take a long time and Soup prints its own progress.</summary>
 public static void OpenConsole(string root,Model m,params string[] args){
  string soup=Executable??throw new McpRuntimeException("Движок Soup не установлен.");
  var info=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"cmd.exe")){UseShellExecute=false,CreateNoWindow=false,WorkingDirectory=Home(root,m)};
  info.ArgumentList.Add("/k");info.ArgumentList.Add(soup);foreach(var a in args)info.ArgumentList.Add(a);
  Process.Start(info)?.Dispose();
 }
 /// <summary>Runs a process, passes its last progress line (tqdm writes with \r) to report, and keeps a log in the working folder.</summary>
 static async Task<int> Stream(string file,IEnumerable<string> args,string folder,Action<string> report,string prefix,int seconds,CancellationToken ct){
  Directory.CreateDirectory(folder);
  var info=new ProcessStartInfo(file){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=folder,StandardOutputEncoding=new UTF8Encoding(false),StandardErrorEncoding=new UTF8Encoding(false)};
  foreach(var a in args)info.ArgumentList.Add(a);
  info.Environment["PYTHONIOENCODING"]="utf-8";info.Environment["NO_COLOR"]="1";info.Environment["TERM"]="dumb";info.Environment["COLUMNS"]="100";info.Environment["HF_HUB_DISABLE_TELEMETRY"]="1";info.Environment["SOUP_TELEMETRY"]="0";
  using var p=Process.Start(info)??throw new McpRuntimeException("Не удалось запустить "+Path.GetFileName(file));
  using var timeout=CancellationTokenSource.CreateLinkedTokenSource(ct);timeout.CancelAfter(TimeSpan.FromSeconds(seconds));
  using var stop=timeout.Token.Register(()=>{try{if(!p.HasExited)p.Kill(true);}catch{}});
  using var log=new StreamWriter(Path.Combine(folder,"soup-log.txt"),true,new UTF8Encoding(false));var gate=new object();
  async Task Pump(StreamReader reader){var line=new StringBuilder();char[] b=new char[2048];int n;
   while((n=await reader.ReadAsync(b))>0)for(int i=0;i<n;i++){char c=b[i];if(c=='\r'||c=='\n'){var raw=line.ToString();line.Clear();if(raw.Trim().Length==0)continue;lock(gate)log.WriteLine(raw.TrimEnd());
     // Rich (soup doctor) and tqdm draw tables and bars with box and block characters; keep only readable text.
     var text=System.Text.RegularExpressions.Regex.Replace(raw,@"[─-▟■-◿]+"," ");
     text=System.Text.RegularExpressions.Regex.Replace(text,@"\s{2,}"," ").Trim(' ','|',':','-');
     if(!text.Any(char.IsLetterOrDigit))continue;
     report(prefix+(text.Length>140?text[..140]+"…":text));}else line.Append(c);}}
  var pumps=Task.WhenAll(Pump(p.StandardOutput),Pump(p.StandardError));
  try{await p.WaitForExitAsync(timeout.Token);await pumps;}catch{try{if(!p.HasExited)p.Kill(true);}catch{}throw;}
  return p.ExitCode;
 }
}
