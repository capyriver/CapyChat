using System.Diagnostics;
using System.Text;
using System.Text.Json;
namespace LocalChat;
sealed record McpTool(string Name,string Description,JsonElement Schema,bool ReadOnlyHint=false);
sealed class McpClient:IDisposable {
 readonly Process process;readonly SemaphoreSlim gate=new(1,1);int id;bool disposed;
 // stdout is read by one background loop into a queue, so a request that times out never leaves a half-finished
 // read on the stream and the same client can simply ask again.
 readonly System.Threading.Channels.Channel<string> lines=System.Threading.Channels.Channel.CreateUnbounded<string>();
 public bool Active {get{try{return !disposed&&!process.HasExited;}catch{return false;}}}
 public List<McpTool> Tools {get;}=new();
 public McpClient(ProcessStartInfo info,Action<Process>? attach=null){process=Process.Start(info)??throw new Exception("MCP процесс не запущен");attach?.Invoke(process);_ = DrainErrors();_ = ReadLoop();}
 async Task ReadLoop(){try{string? line;while((line=await process.StandardOutput.ReadLineAsync())!=null)if(line.Length<=1_000_000)await lines.Writer.WriteAsync(line);}catch{}finally{lines.Writer.TryComplete();}}
 // stderr is kept only as a short tail in memory and is never logged; Reason() redacts anything token-like.
 readonly StringBuilder errors=new();
 async Task DrainErrors(){try{char[] b=new char[1024];int n;while((n=await process.StandardError.ReadAsync(b))>0)lock(errors){errors.Append(b,0,n);if(errors.Length>4000)errors.Remove(0,errors.Length-4000);}}catch{} }
 /// <summary>The most telling line of the server's stderr ("Cannot find module …", "ECONNREFUSED …"), with credentials removed.</summary>
 public string Reason(){
  string tail;lock(errors)tail=errors.ToString();
  var lines=tail.Split('\n').Select(l=>l.Trim()).Where(l=>l.Length>0).ToArray();
  string? pick=lines.LastOrDefault(l=>System.Text.RegularExpressions.Regex.IsMatch(l,"(?i)cannot find|not found|error:|err_|econn|enotfound|etimedout|denied|invalid|failed|unauthorized|forbidden"))??lines.LastOrDefault();
  if(pick==null)return "";
  pick=System.Text.RegularExpressions.Regex.Replace(pick,@"(?i)(bearer\s+|token[=:]\s*|code[=:]\s*|secret[=:]\s*|authorization[=:]\s*)\S+","$1[•••]");
  pick=System.Text.RegularExpressions.Regex.Replace(pick,@"\b(gh[pousr]_|github_pat_|sk-|hf_)[A-Za-z0-9_\-]+","[•••]");
  pick=System.Text.RegularExpressions.Regex.Replace(pick,@"(https?://[^\s?#]+)\?\S*","$1?[•••]");
  pick=System.Text.RegularExpressions.Regex.Replace(pick,@"^npm error\s*","");
  return pick.Length>220?pick[..220]+"…":pick;
 }
 async Task<string> Line(CancellationToken ct){
  try{return await lines.Reader.ReadAsync(ct);}
  catch(System.Threading.Channels.ChannelClosedException){await Task.Delay(300,CancellationToken.None);string why=Reason();throw new McpRuntimeException("MCP-сервер завершился"+(why!=""?": "+why:". Проверь интернет и повтори подключение."));}
 }
 async Task Send(object value,CancellationToken ct){string json=JsonSerializer.Serialize(value);await process.StandardInput.WriteLineAsync(json.AsMemory(),ct);await process.StandardInput.FlushAsync(ct);}
 /// <summary>retryable: a timeout leaves the process running so the caller can ask again (see Initialize).</summary>
 public async Task<JsonElement> Request(string method,object args,CancellationToken ct,int timeoutSeconds=120,bool retryable=false){
  await gate.WaitAsync(ct);try{
   using var timeout=CancellationTokenSource.CreateLinkedTokenSource(ct);timeout.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));var token=timeout.Token;int request=++id;
   await Send(new{jsonrpc="2.0",id=request,method,@params=args},token);
   for(int records=0;records<500;records++){
    var line=await Line(token);if(string.IsNullOrWhiteSpace(line))continue;
    using var doc=JsonDocument.Parse(line);var root=doc.RootElement;
    if(root.TryGetProperty("method",out _)){ // No sampling, elicitation, roots or nested capabilities.
     if(root.TryGetProperty("id",out var incoming))await Send(new{jsonrpc="2.0",id=incoming,error=new{code=-32601,message="Client capability not supported"}},token);continue;
    }
    if(!root.TryGetProperty("id",out var rid)||!rid.TryGetInt32(out int actual)||actual!=request)continue;
    if(root.TryGetProperty("error",out _))throw new Exception("MCP вернул ошибку протокола для "+method+". Секреты и детали провайдера не записаны в чат.");
    if(!root.TryGetProperty("result",out var result))throw new Exception("Нет result в ответе MCP");return result.Clone();
   }throw new Exception("Слишком много служебных сообщений MCP");
  }catch(OperationCanceledException)when(!ct.IsCancellationRequested&&retryable&&Active){throw new TimeoutException("retry");}
  catch(OperationCanceledException)when(!ct.IsCancellationRequested){Dispose();throw new TimeoutException("MCP не ответил за "+timeoutSeconds+" секунд. Подключи сервер заново.");}catch{Dispose();throw;}finally{gate.Release();}
 }
 public async Task Initialize(CancellationToken ct){
  // mcp-remote reads stdin only after the browser sign-in has finished and its proxy is up; anything sent earlier is
  // dropped. So initialize is repeated every 10 seconds until the proxy answers (up to the 5-minute sign-in window).
  JsonElement init;var deadline=DateTime.UtcNow.AddSeconds(300);
  while(true){
   try{init=await Request("initialize",new{protocolVersion="2025-06-18",capabilities=new{},clientInfo=new{name="CapyChat AI",version=AppPaths.Version}},ct,10,retryable:DateTime.UtcNow.AddSeconds(10)<deadline);break;}
   catch(TimeoutException)when(Active&&DateTime.UtcNow<deadline){}
  }
  if(!init.TryGetProperty("protocolVersion",out var v)||!new[]{"2024-11-05","2025-03-26","2025-06-18","2025-11-25"}.Contains(v.GetString()))throw new Exception("Несовместимая версия протокола MCP");
  await Send(new{jsonrpc="2.0",method="notifications/initialized"},ct);
  string? cursor=null;var cursors=new HashSet<string>();
  do{
   var result=await Request("tools/list",cursor==null?new{}:(object)new{cursor},ct);
   foreach(var tool in result.GetProperty("tools").EnumerateArray()){
    string name=tool.GetProperty("name").GetString()??"";if(name.Length==0||name.Length>180||Tools.Any(t=>t.Name==name))throw new Exception("Некорректный список MCP tools");
    Tools.Add(new(name,tool.TryGetProperty("description",out var d)?d.GetString()??"":"",tool.GetProperty("inputSchema").Clone(),tool.TryGetProperty("annotations",out var annotations)&&annotations.ValueKind==JsonValueKind.Object&&annotations.TryGetProperty("readOnlyHint",out var readOnly)&&readOnly.ValueKind==JsonValueKind.True));if(Tools.Count>5000)throw new Exception("Слишком много инструментов MCP");
   }
   cursor=result.TryGetProperty("nextCursor",out var next)?next.GetString():null;if(cursor!=null&&!cursors.Add(cursor))throw new Exception("MCP повторяет страницу инструментов");
  }while(cursor!=null);
 }
 public McpTool Describe(string name)=>Tools.SingleOrDefault(t=>t.Name==name)??throw new Exception("Инструмент отсутствует в tools/list: "+name);
 public async Task<string> Call(string name,JsonElement args,CancellationToken ct){
  var tool=Describe(name);if(args.ValueKind!=JsonValueKind.Object)throw new Exception("arguments должен быть JSON-объектом");
  if(tool.Schema.TryGetProperty("required",out var req))foreach(var key in req.EnumerateArray())if(!args.TryGetProperty(key.GetString()!,out _))throw new Exception("Отсутствует обязательный аргумент: "+key.GetString());
  var result=await Request("tools/call",new{name,arguments=args},ct);var output=new StringBuilder();
  bool error=result.TryGetProperty("isError",out var e)&&e.ValueKind==JsonValueKind.True;output.AppendLine(error?"MCP TOOL FAILED":"MCP TOOL RESULT (not proof of a real-world outcome beyond the provider response)");
  if(result.TryGetProperty("content",out var content))foreach(var c in content.EnumerateArray()){
   if(c.TryGetProperty("type",out var type)&&type.GetString()=="text"&&c.TryGetProperty("text",out var text))output.AppendLine(text.GetString());else output.AppendLine("[нетекстовое содержимое не передано модели]");
   if(output.Length>12000)break;
  }
  // structuredContent usually repeats the text content as JSON. Sending both doubles the tool result in a small
  // context and small models then copy the raw JSON into their answer, so it is only used when there is no text.
  bool hasText=content.ValueKind==JsonValueKind.Array&&content.EnumerateArray().Any(c=>c.TryGetProperty("type",out var ty)&&ty.GetString()=="text");
  if(!hasText&&result.TryGetProperty("structuredContent",out var structured)&&output.Length<12000)output.AppendLine(structured.ToString());
  string answer=output.ToString();return answer.Length>12000?answer[..12000]+"\n[Ответ ограничен; используй более точный запрос]":answer;
 }
 public void Dispose(){if(disposed)return;disposed=true;try{if(!process.HasExited)process.Kill(true);}catch{}process.Dispose();}
}
