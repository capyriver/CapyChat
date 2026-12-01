using LocalChat;
using System.Diagnostics;
using System.Text.Json;
int passed=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);passed++;}void Reject(Action action,string name){try{action();}catch{Check(true,name);return;}throw new Exception("Not rejected: "+name);}
Check(!McpCatalog.All.Any(p=>p.Id is "github" or "vapi"),"no GitHub connection (no OAuth App) and no calling provider");Check(McpCatalog.All.Length==66,"66 explicit connector presets (CapyBrowser + 65 services)");
Check(!McpCatalog.All.Any(p=>p.Id is "stripe" or "paypal" or "square"),"no payment services: a model in auto mode must not move money");
Check(McpCatalog.All.All(p=>p.Auth is "none" or "oauth"),"every preset is public or OAuth; no API-key presets");
Check(McpCatalog.All.Select(p=>p.Id).Distinct().Count()==McpCatalog.All.Length,"connector IDs are unique");
Check(McpCatalog.All.Where(p=>p.Url!="").All(p=>{McpCatalog.ValidateUrl(p.Url);return true;}),"every remote connector has a public HTTPS URL without query or token");
Check(McpCatalog.All.Where(p=>p.Auth=="oauth").All(p=>p.Url!=""),"OAuth connectors are remote URLs signed in by mcp-remote");
Check(McpCatalog.All.All(p=>p.Category is "browser" or "cloud" or "dev" or "docs" or "search" or "work" or "design" or "data" or "memory"),"every connector has a gallery category");
string iconFile=AppContext.BaseDirectory;while(!File.Exists(Path.Combine(iconFile,"src","ui","mcp-icons.json")))iconFile=Path.GetDirectoryName(iconFile.TrimEnd(Path.DirectorySeparatorChar))??throw new Exception("mcp-icons.json not found");
using(var icons=JsonDocument.Parse(File.ReadAllText(Path.Combine(iconFile,"src","ui","mcp-icons.json")))){Check(McpCatalog.All.All(p=>p.Icon is "" or "capy"||icons.RootElement.TryGetProperty(p.Icon,out _)),"every connector icon key exists in mcp-icons.json");}
Check(Soup.ConfigText(Soup.Get("soup-qwen3-8b")).Contains("stream_layers: true")&&Soup.ConfigText(Soup.Get("soup-qwen3-8b")).Contains("batch_size: 1"),"Soup config streams layers with batch 1 for a 4 GB GPU");
Check(Soup.Models.All(m=>!m.Repo.StartsWith("meta-llama/")),"Soup models are ungated: no Hugging Face token needed");
Check(!CapyBrowser.Tools.Contains("call_tool")&&CapyBrowser.Preset.Source==CapyBrowser.Repository,"CapyBrowser: browser tools only, no retired website");
var imported=McpCatalog.Import("""{"mcpServers":{"MyDocs":{"url":"https://learn.microsoft.com/api/mcp"},"MyGitHub":{"type":"http","url":"https://api.githubcopilot.com/mcp/x/all/readonly","headers":{"X-MCP-Toolsets":"repos,issues"}},"Local":{"command":"npx","args":["-y","@modelcontextprotocol/server-memory@2.0.1"]}}}""");
Check(imported[1].Preset().Auth=="oauth"&&imported[2].Preset().Auth=="none","imported URL servers sign in through OAuth");
Reject(()=>McpCatalog.Import("""{"bad":{"url":"https://example.com/mcp","headers":{"Authorization":"Bearer ${MY_GH_PAT}"}}}"""),"Authorization header with env reference rejected");
Reject(()=>McpCatalog.Import("""{"bad":{"command":"npx","args":["-y","x"],"env":{"MEMORY_FILE_PATH":"${PATH_VAR}"}}}"""),"env block rejected: no keys in configuration");
Reject(()=>McpCatalog.Import("""{"bad":{"url":"https://example.com/mcp","headers":{"X-MCP-Toolsets":"${SECRET}"}}}"""),"env reference in public header rejected");
var legacy=new McpCustom{Name="old",Url="https://example.com/mcp",Env=new(){{"API_KEY","${X}"}},Headers=new(){{"Authorization","Bearer ${X}"},{"X-MCP-Readonly","true"}}};legacy.StripSecrets();
Check(legacy.Env.Count==0&&legacy.Headers.Count==1&&legacy.Headers.ContainsKey("X-MCP-Readonly"),"secrets from older saved configs are dropped on load");
Check(imported.Count==3&&imported[2].Command=="npx","standard remote + stdio MCP config imported");Check(imported.Select(x=>x.Id).Distinct().Count()==3,"stable independent imported IDs");Check(McpCatalog.Import("""{"servers":{"a":{"url":"https://example.com/mcp"}}}""").Count==1,"VS Code servers format supported");
Reject(()=>McpCatalog.Import("""{"mcpServers":{"bad":{"url":"https://example.com/mcp?token=abc"}}}"""),"URL credentials/query rejected");Reject(()=>McpCatalog.Import("""{"bad":{"url":"http://example.com/mcp"}}"""),"insecure HTTP config rejected");Reject(()=>McpCatalog.Import("""{"bad":{"command":"cmd.exe","args":["/c","echo hello"]}}"""),"shell wrapper config rejected");
Reject(()=>McpCatalog.Import("""{"bad":{"command":"node","env":{"API_KEY":"plaintext-secret"}}}"""),"plaintext env secrets rejected");Reject(()=>McpCatalog.Import("""{"bad":{"url":"https://example.com/mcp","headers":{"Authorization":"Bearer plaintext"}}}"""),"plaintext auth header rejected");Reject(()=>McpCatalog.Import("""{"bad":{"command":"npx","args":["package","--api-key","secret"]}}"""),"CLI secret flag rejected");
{
 var g=new LoopGuard();string looped="Opus 5.5 включает:\n"+string.Concat(Enumerable.Range(0,20).Select(i=>$"* Восстановление поддержки Linux-уровни 4.{20-i} и выше.\n"));g.Add(looped);
 Check(g.Looping&&g.Trim(looped).Split('\n').Count(l=>l.Contains("Восстановление"))==3,"a model repeating one line is stopped and trimmed to three copies");
 var ok=new LoopGuard();ok.Add(string.Concat(new[]{"1. Установите Python 3.12 с сайта python.org\n","2. Создайте виртуальное окружение командой venv\n","3. Активируйте окружение в PowerShell\n","4. Установите зависимости из requirements.txt\n","5. Запустите приложение и откройте браузер\n","6. Проверьте журнал на наличие ошибок\n","7. Остановите сервер сочетанием Ctrl+C\n"}));
 Check(!ok.Looping,"a normal numbered list is not mistaken for a loop");
 Check(ContextWindow.Estimate(new string('я',1000))<600,"Russian text is not overestimated threefold");
}
using(var schema=JsonDocument.Parse("{}")){
 var indexed=Enumerable.Range(0,450).Select(i=>("bulk","Bulk",new McpTool("test_"+i,"Test-only fixture",schema.RootElement.Clone()))).Concat(new[]{("github","GitHub",new McpTool("search_repositories","Find repository by name",schema.RootElement.Clone())),("linear","Linear",new McpTool("create_issue","Create task",schema.RootElement.Clone()))}).ToArray();
 Check(McpToolSearch.Find(indexed,"найди репозиторий").Any(t=>t.Name=="search_repositories"),"Russian query routes to real English tool name");
 Check(McpToolSearch.Find(indexed,"test_449").First().Name=="test_449","query finds function beyond 300 without loading schemas");
 using(var s=JsonDocument.Parse("""{"type":"object","properties":{"owner":{"type":"string","description":"Repository owner"},"state":{"type":"string","enum":["open","closed"]},"labels":{"type":"array","items":{"type":"string"}}},"required":["owner"]}""")){
  var view=McpModelView.Describe("github",new McpTool("list_issues","List issues in a repository",s.RootElement.Clone(),true),false);
  Check(view.Contains("owner: string (required)")&&view.Contains("state: \"open\"|\"closed\" (optional)")&&view.Contains("labels: array of string"),"compact argument list for small models");
  Check(view.Contains("\"arguments\":{\"owner\":\"<string>\"}")&&!view.Contains("FULL inputSchema"),"ready call skeleton, no raw schema for flat tools");
 }
 using(var s=JsonDocument.Parse("""{"type":"object","properties":{"filter":{"type":"object","properties":{"a":{"type":"string"}}}}}""")){Check(McpModelView.Describe("x",new McpTool("t","",s.RootElement.Clone()),false).Contains("FULL inputSchema"),"nested schema keeps the full schema");}
 Check(McpModelView.List("github",McpToolSearch.Find(indexed,"",server:"github"),1).StartsWith("[1] search_repositories — "),"numbered tool list like CapyBrowser elements");
 Check(McpToolSearch.Find(indexed,"",limit:12).Length==12,"model search bounded to 12 matches");Check(McpToolSearch.Find(indexed,"",server:"linear").Single().Name=="create_issue","server search isolation");
}
string folder=Path.Combine(Path.GetTempPath(),"nora-connectors-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
try{
 var info=McpCatalog.Start(McpCatalog.Find("notion"),folder,"",true);Check(info.Arguments.Contains("https://mcp.notion.com/mcp")&&!info.Arguments.Contains("Authorization"),"OAuth service starts through mcp-remote with no Authorization header");Check(!info.Environment.Keys.Any(k=>k.StartsWith("CAPYRIVER_MCP_AUTH")),"no auth value passed in connector env");
 string mock=Path.Combine(folder,"large.cjs");File.WriteAllText(mock,"""
const rl=require('readline').createInterface({input:process.stdin});const send=o=>process.stdout.write(JSON.stringify(o)+'\n');
rl.on('line',s=>{const q=JSON.parse(s);if(!q.id)return;if(q.method==='initialize')send({jsonrpc:'2.0',id:q.id,result:{protocolVersion:'2024-11-05',capabilities:{tools:{}},serverInfo:{name:'large-test-only',version:'1'}}});if(q.method==='tools/list'){let offset=q.params.cursor?250:0;let tools=Array.from({length:offset?200:250},(_,i)=>({name:'fixture_'+(offset+i),description:'Test-only fixture, not an advertised feature',inputSchema:{type:'object'}}));send({jsonrpc:'2.0',id:q.id,result:{tools,...(!offset?{nextCursor:'page2'}:{})}})}if(q.method==='tools/call')send({jsonrpc:'2.0',id:q.id,result:{content:[{type:'text',text:q.params.name+' executed'}]}})});
""");
 var pi=new ProcessStartInfo("node"){UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};pi.ArgumentList.Add(mock);using(var client=new McpClient(pi)){await client.Initialize(CancellationToken.None);Check(client.Tools.Count==450,"450 mock tools loaded with pagination (not counted as shipped features)");Check(client.Describe("fixture_449").Name=="fixture_449","tool past first 300 remains discoverable");using var j=JsonDocument.Parse("{}");Check((await client.Call("fixture_449",j.RootElement,CancellationToken.None)).Contains("fixture_449 executed"),"tool #450 invocable by exact schema/name");}
 {
  string? signed=null;OAuthLanding.SignedIn+=x=>signed=x;
  string page=OAuthLanding.Register("vercel","Vercel");Check(page.StartsWith("http://127.0.0.1:")&&!page.Contains('?'),"sign-in landing page is a loopback URL mcp-remote accepts");
  using var http=new HttpClient();string html=await http.GetStringAsync(page);
  Check(html.Contains("Vercel")&&signed=="vercel","landing page renders and tells the app the browser came back");
  string status=page.Replace("/signed-in/","/status/");Check((await http.GetStringAsync(status)).Contains("\"connecting\""),"landing status: connecting after sign-in");
  OAuthLanding.Connected(page,7);var done=await http.GetStringAsync(status);Check(done.Contains("\"connected\"")&&done.Contains("\"tools\":7"),"landing status: connected with tool count");
  Check((await http.GetAsync(page[..page.LastIndexOf('/')]+"/not-a-token")).StatusCode==System.Net.HttpStatusCode.NotFound,"unknown sign-in paths are refused");
  if(args.Contains("--landing-demo")){Console.WriteLine("DEMO "+page);await Task.Delay(60000);}
 }
 // Like mcp-remote during a browser sign-in: stdin is drained and dropped for 12 s, then the proxy starts answering.
 string slow=Path.Combine(folder,"signin.cjs");File.WriteAllText(slow,"""
process.stdin.resume();
setTimeout(()=>{const rl=require('readline').createInterface({input:process.stdin});rl.on('line',s=>{const q=JSON.parse(s);if(!q.id)return;const send=o=>process.stdout.write(JSON.stringify(o)+'\n');if(q.method==='initialize')send({jsonrpc:'2.0',id:q.id,result:{protocolVersion:'2025-06-18',capabilities:{tools:{}},serverInfo:{name:'signin-test',version:'1'}}});if(q.method==='tools/list')send({jsonrpc:'2.0',id:q.id,result:{tools:[{name:'after_signin',description:'',inputSchema:{type:'object'}}]}});});},12000);
""");
 var si=new ProcessStartInfo("node"){UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};si.ArgumentList.Add(slow);
 using(var late=new McpClient(si)){await late.Initialize(CancellationToken.None);Check(late.Tools.Single().Name=="after_signin","initialize is repeated until a sign-in proxy starts answering");}
 string crash=Path.Combine(folder,"crash.cjs");File.WriteAllText(crash,"process.stderr.write(\"npm error code MODULE_NOT_FOUND\\nnpm error Cannot find module '@tufjs/models' token=test-only-secret\\n\");process.exit(1);");
 var ci=new ProcessStartInfo("node"){UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};ci.ArgumentList.Add(crash);
 try{using var dead=new McpClient(ci);await dead.Initialize(CancellationToken.None);throw new Exception("crashed server not reported");}
 catch(McpRuntimeException e){Check(e.Message.Contains("Cannot find module '@tufjs/models'")&&!e.Message.Contains("test-only-secret"),"crashed MCP server shows its real reason with secrets removed");}
 if(args.Contains("--live")){
  Directory.CreateDirectory("verification-3.6");
  foreach(var id in McpCatalog.All.Where(p=>p.Url!=""&&p.Auth=="none").Select(p=>p.Id)){
   using var c=new McpClient(McpCatalog.Start(McpCatalog.Find(id),folder,"",OperatingSystem.IsWindows()));using var timeout=new CancellationTokenSource(TimeSpan.FromMinutes(3));await c.Initialize(timeout.Token);Check(c.Tools.Count>0,id+" live remote initialize + discovery");
   File.WriteAllText("verification-3.6/remote-"+id+".json",JsonSerializer.Serialize(c.Tools.Select(t=>new{t.Name,t.Description}),Disk.Json));
   if(id=="microsoft"){
    var search=c.Describe("microsoft_docs_search");Check(search.Schema.GetProperty("properties").TryGetProperty("query",out _),"Microsoft search schema exposes query");using var j=JsonDocument.Parse("{\"query\":\"C# .NET 8 getting started\"}");string result=await c.Call(search.Name,j.RootElement,timeout.Token);Check(!result.StartsWith("MCP TOOL FAILED")&&result.Contains("learn.microsoft.com"),"Microsoft actual documentation search succeeds");
   }

  }
 }
}finally{for(int attempt=0;attempt<5;attempt++){try{Directory.Delete(folder,true);break;}catch(IOException){Thread.Sleep(1000);}}}
Console.WriteLine($"{passed} connector checks passed");
