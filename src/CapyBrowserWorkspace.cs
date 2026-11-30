using System.Text.Json;
namespace LocalChat;
partial class MainWindow {
 bool CapyBrowserActive=>mcpConfig.Enabled.Contains(CapyBrowser.Id)&&mcpClients.TryGetValue(CapyBrowser.Id,out var c)&&c.Active;

 /// <summary>Maps the agent's browser_* tools onto CapyBrowser MCP tools. Returns null for tools CapyBrowser has no equivalent for.</summary>
 static ToolCall? CapyBrowserRoute(ToolCall call){
  (string? name,object? args)=call.tool switch{
   "browser_search"=>("web_search",(object)new{query=call.query}),
   "browser_open"=>("open_url",new{url=call.url}),
   "browser_click"=>("click",new{element_id=call.index}),
   "browser_link"=>("click",new{element_id=call.index}),
   "browser_type"=>("type_text",new{element_id=call.index,text=call.text}),
   "browser_scroll"=>("scroll",new{direction=call.index<0?"up":"down"}),
   "browser_back"=>("go_back",new{}),
   _=>((string?)null,(object?)null)};
  if(name==null)return null;
  return new ToolCall("mcp_call",server:CapyBrowser.Id,name:name,arguments:JsonSerializer.SerializeToElement(args));
 }

 /// <summary>All browser work goes to the user's real browser through CapyBrowser; the old embedded browser is not opened.</summary>
 async Task<string?> TryCapyBrowser(ToolCall call,CancellationToken ct){
  if(!call.tool.StartsWith("browser_"))return null;
  if(!CapyBrowserActive)return "CapyBrowser не подключён. Открой CapyBrowser и нажми «Подключить», затем повтори задачу.";
  var routed=CapyBrowserRoute(call);
  if(routed==null)return "В CapyBrowser этого действия нет. Используй browser_search, browser_open, browser_click, browser_type, browser_scroll или browser_back.";
  mcpDescribed.Add(CapyBrowser.Id+"/"+routed.name);
  return await ExecuteMcp(routed,ct);
 }

 async Task InstallCapyBrowser(){
  bool hasUv=CapyBrowser.Uv!=null;
  string plan=hasUv
   ?"Будет выполнено:\nuv tool install --force "+CapyBrowser.Archive
   :"uv не найден. Сначала будет установлен uv официальным установщиком:\nirm "+CapyBrowser.UvInstaller+" | iex\n\nЗатем:\nuv tool install --force "+CapyBrowser.Archive;
  if(!await ConfirmAsync(AppPaths.Product+" · CapyBrowser","Установить или обновить CapyBrowser?\n\n"+plan+"\n\nПакет берётся из репозитория "+CapyBrowser.Repository+". Код запускается с правами твоего пользователя Windows."))return;
  var cancel=new CancellationTokenSource();busy=true;setupCancel=cancel;Post("busy",true);Post("status","Устанавливаю CapyBrowser…");
  try{
   string exe=await CapyBrowser.Install(!hasUv,cancel.Token);
   Post("toast","CapyBrowser установлен: "+exe+". Теперь нажми «Подключить».");Post("status","CapyBrowser установлен");
  }catch(OperationCanceledException){Post("toast","Установка CapyBrowser отменена.");}
  catch(Exception ex){Post("toast",ex.Message);Post("status","CapyBrowser не установлен");}
  finally{busy=false;cancel.Dispose();setupCancel=null;Post("busy",false);State();}
 }
}
