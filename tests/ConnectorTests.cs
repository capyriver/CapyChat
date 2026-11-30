using LocalChat;
using System.Diagnostics;
using System.Text.Json;
int passed=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);passed++;}void Reject(Action action,string name){try{action();}catch{Check(true,name);return;}throw new Exception("Not rejected: "+name);}
Check(McpCatalog.All.Any(p=>p.Id=="github")&&!McpCatalog.All.Any(p=>p.Id=="vapi"),"GitHub added; calling provider removed");Check(McpCatalog.All.Length==17,"17 explicit connector presets (CapyBrowser + 16 services), no inflated tool count");
Check(McpCatalog.All.All(p=>p.Auth is "none" or "oauth"),"every preset is public or OAuth; no API-key presets");Check(McpCatalog.Find("github").Auth=="oauth","GitHub signs in through OAuth, not a personal token");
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
 var preset=McpCatalog.Find("github");var info=McpCatalog.Start(preset,folder,"",true,null,"test-only-not-a-real-token",false);Check(!info.Arguments.Contains("test-only"),"OAuth token absent from process command line");Check(info.Environment["CAPYRIVER_MCP_AUTH"]=="Bearer test-only-not-a-real-token","OAuth token delivered only to connector env");Check(info.Arguments.Contains("/x/all/readonly"),"GitHub read-only by default");Check(McpCatalog.Start(preset,folder,"",true,null,"test-only",true).Arguments.Contains("/x/all\""),"GitHub write requires explicit mode");
 string mock=Path.Combine(folder,"large.cjs");File.WriteAllText(mock,"""
const rl=require('readline').createInterface({input:process.stdin});const send=o=>process.stdout.write(JSON.stringify(o)+'\n');
rl.on('line',s=>{const q=JSON.parse(s);if(!q.id)return;if(q.method==='initialize')send({jsonrpc:'2.0',id:q.id,result:{protocolVersion:'2024-11-05',capabilities:{tools:{}},serverInfo:{name:'large-test-only',version:'1'}}});if(q.method==='tools/list'){let offset=q.params.cursor?250:0;let tools=Array.from({length:offset?200:250},(_,i)=>({name:'fixture_'+(offset+i),description:'Test-only fixture, not an advertised feature',inputSchema:{type:'object'}}));send({jsonrpc:'2.0',id:q.id,result:{tools,...(!offset?{nextCursor:'page2'}:{})}})}if(q.method==='tools/call')send({jsonrpc:'2.0',id:q.id,result:{content:[{type:'text',text:q.params.name+' executed'}]}})});
""");
 var pi=new ProcessStartInfo("node"){UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};pi.ArgumentList.Add(mock);using(var client=new McpClient(pi)){await client.Initialize(CancellationToken.None);Check(client.Tools.Count==450,"450 mock tools loaded with pagination (not counted as shipped features)");Check(client.Describe("fixture_449").Name=="fixture_449","tool past first 300 remains discoverable");using var j=JsonDocument.Parse("{}");Check((await client.Call("fixture_449",j.RootElement,CancellationToken.None)).Contains("fixture_449 executed"),"tool #450 invocable by exact schema/name");}
 if(args.Contains("--live")){
  foreach(var id in new[]{"deepwiki","microsoft","cloudflare-docs"}){
   using var c=new McpClient(McpCatalog.Start(McpCatalog.Find(id),folder,"",false));using var timeout=new CancellationTokenSource(TimeSpan.FromMinutes(3));await c.Initialize(timeout.Token);Check(c.Tools.Count>0,id+" live remote initialize + discovery");
   File.WriteAllText("verification-3.6/remote-"+id+".json",JsonSerializer.Serialize(c.Tools.Select(t=>new{t.Name,t.Description}),Disk.Json));
   if(id=="microsoft"){
    var search=c.Describe("microsoft_docs_search");Check(search.Schema.GetProperty("properties").TryGetProperty("query",out _),"Microsoft search schema exposes query");using var j=JsonDocument.Parse("{\"query\":\"C# .NET 8 getting started\"}");string result=await c.Call(search.Name,j.RootElement,timeout.Token);Check(!result.StartsWith("MCP TOOL FAILED")&&result.Contains("learn.microsoft.com"),"Microsoft actual documentation search succeeds");
   }

  }
 }
}finally{Directory.Delete(folder,true);}
Console.WriteLine($"{passed} connector checks passed");
