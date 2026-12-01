using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
namespace LocalChat;
/// <summary>The page the browser lands on after an OAuth sign-in. mcp-remote is started with
/// --auth-success-url pointing here (HTTP on 127.0.0.1 is allowed for loopback), so instead of its plain
/// "return to the CLI" text the user sees a CapyChat page that follows the connection live: signing in,
/// connecting, "Vercel is connected · N tools". Arriving here also brings the app window to the front.
/// The server listens on 127.0.0.1 only, answers GET only, and each sign-in gets an unguessable path.
/// Nothing secret passes through: the OAuth code goes to mcp-remote's own callback, not here.</summary>
static class OAuthLanding {
 sealed class Entry(string id,string name){public string Id=id;public string Name=name;public volatile string State="signing";public int Tools;public string Error="";public DateTime Created=DateTime.UtcNow;}
 static readonly ConcurrentDictionary<string,Entry> entries=new();
 static TcpListener? listener;static int port;static readonly object gate=new();
 /// <summary>Raised on a thread-pool thread with the connector ID when the browser reaches the page.</summary>
 public static event Action<string>? SignedIn;

 public static string Register(string id,string name){
  Start();
  foreach(var old in entries.Where(e=>DateTime.UtcNow-e.Value.Created>TimeSpan.FromHours(1)).Select(e=>e.Key).ToArray())entries.TryRemove(old,out _);
  string token=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
  entries[token]=new Entry(id,name);
  return $"http://127.0.0.1:{port}/signed-in/{token}";
 }
 static Entry? Find(string url){var token=url.TrimEnd('/').Split('/').Last();return entries.TryGetValue(token,out var e)?e:null;}
 public static void Connected(string url,int tools){if(Find(url) is Entry e){e.Tools=tools;e.State="connected";}}
 public static void Failed(string url,string error){if(Find(url) is Entry e){e.Error=error;e.State="error";}}

 static void Start(){
  lock(gate){
   if(listener!=null)return;
   listener=new TcpListener(IPAddress.Loopback,0);listener.Start();port=((IPEndPoint)listener.LocalEndpoint).Port;
   _=Task.Run(Accept);
  }
 }
 static async Task Accept(){
  while(true){
   TcpClient client;try{client=await listener!.AcceptTcpClientAsync();}catch{return;}
   _=Task.Run(()=>Serve(client));
  }
 }
 static async Task Serve(TcpClient client){
  using(client){
   try{
    client.ReceiveTimeout=5000;client.SendTimeout=5000;var stream=client.GetStream();
    var buffer=new byte[8192];int read=0;
    while(read<buffer.Length){int n=await stream.ReadAsync(buffer.AsMemory(read));if(n==0)break;read+=n;if(Encoding.ASCII.GetString(buffer,0,read).Contains("\r\n\r\n"))break;}
    string head=Encoding.ASCII.GetString(buffer,0,read);string[] first=head.Split("\r\n")[0].Split(' ');
    if(first.Length<2||first[0]!="GET"){await Send(stream,405,"text/plain","Method not allowed");return;}
    string[] parts=first[1].Split('?')[0].Trim('/').Split('/');
    if(parts.Length==2&&entries.TryGetValue(parts[1],out var e)){
     if(parts[0]=="signed-in"){
      if(e.State=="signing"){e.State="connecting";try{SignedIn?.Invoke(e.Id);}catch{}}
      await Send(stream,200,"text/html; charset=utf-8",Page(e,parts[1]));return;
     }
     if(parts[0]=="status"){await Send(stream,200,"application/json",JsonSerializer.Serialize(new{state=e.State,tools=e.Tools,error=e.Error}));return;}
    }
    if(parts.Length==1&&parts[0]=="logo.png"){await Send(stream,200,"image/png",Logo());return;}
    await Send(stream,404,"text/plain","Not found");
   }catch{}
  }
 }
 static byte[] Logo(){
  using var s=typeof(OAuthLanding).Assembly.GetManifestResourceStream("LocalChat.capychat-logo.png");
  if(s==null)return Array.Empty<byte>();using var m=new MemoryStream();s.CopyTo(m);return m.ToArray();
 }
 static Task Send(NetworkStream stream,int code,string type,string body)=>Send(stream,code,type,Encoding.UTF8.GetBytes(body));
 static async Task Send(NetworkStream stream,int code,string type,byte[] body){
  string reason=code switch{200=>"OK",404=>"Not Found",_=>"Method Not Allowed"};
  string headers=$"HTTP/1.1 {code} {reason}\r\nContent-Type: {type}\r\nContent-Length: {body.Length}\r\nCache-Control: no-store\r\nX-Content-Type-Options: nosniff\r\nReferrer-Policy: no-referrer\r\n"+
   "Content-Security-Policy: default-src 'none'; style-src 'unsafe-inline'; script-src 'unsafe-inline'; connect-src 'self'; img-src 'self'\r\nConnection: close\r\n\r\n";
  await stream.WriteAsync(Encoding.ASCII.GetBytes(headers));await stream.WriteAsync(body);
 }
 static string Html(string text)=>WebUtility.HtmlEncode(text);
 static string Page(Entry e,string token){
  string name=Html(Loc.T(e.Name));
  var text=new{
   connecting=Loc.T("Подключаю")+" "+Loc.T(e.Name)+"…",
   connected=Loc.T(e.Name)+" "+Loc.T("подключён к CapyChat AI"),
   tools=Loc.T("Инструментов:"),
   back=Loc.T("Можно вернуться в CapyChat AI — эту вкладку можно закрыть."),
   failed=Loc.T("Подключение не завершено"),
   close=Loc.T("Закрыть вкладку"),
   closeHint=Loc.T("Браузер не дал закрыть вкладку сам — закройте её вручную."),
  };
  string lang=Loc.Language;
  return $$$"""
<!doctype html><html lang="{{{lang}}}"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>{{{name}}} · CapyChat AI</title>
<style>
:root{--bg:#f7f7f5;--card:#fff;--text:#0d0d0d;--muted:#5d5d5d;--line:#0000001a;--ok:#1a7f37;--err:#c5221f;--accent:#b9711c}
@media (prefers-color-scheme:dark){:root{--bg:#171717;--card:#212121;--text:#ececec;--muted:#b4b4b4;--line:#ffffff1a;--ok:#7bd88f;--err:#f28b82;--accent:#e9a94f}}
*{box-sizing:border-box}body{margin:0;min-height:100vh;display:grid;place-items:center;padding:16px;background:var(--bg);color:var(--text);font:15px/1.55 "Segoe UI",system-ui,sans-serif}
.card{width:min(440px,100%);background:var(--card);border:1px solid var(--line);border-radius:22px;padding:36px 32px 30px;text-align:center;box-shadow:0 18px 50px #0000001f}
.logo{width:64px;height:64px;border-radius:18px;display:block;margin:0 auto 18px}
.badge{width:46px;height:46px;border-radius:50%;margin:0 auto 14px;display:grid;place-items:center;border:2px solid var(--line)}
.spin{border-top-color:var(--accent);animation:r 0.9s linear infinite}@keyframes r{to{transform:rotate(360deg)}}
.ok{border-color:var(--ok);color:var(--ok)}.err{border-color:var(--err);color:var(--err)}
.badge svg{width:24px;height:24px;display:none}.ok svg.c,.err svg.x{display:block}
h1{font-size:21px;margin:0 0 6px;font-weight:600}p{margin:0;color:var(--muted)}
button{margin-top:24px;height:42px;padding:0 22px;border-radius:999px;border:0;background:var(--text);color:var(--card);font:600 14px "Segoe UI",system-ui,sans-serif;cursor:pointer}
button:focus-visible{outline:2px solid var(--accent);outline-offset:2px}.hint{margin-top:12px;font-size:13px;min-height:1em}
@media (prefers-reduced-motion:reduce){.spin{animation:none}}
</style></head><body><main class="card" aria-live="polite">
<img class="logo" src="/logo.png" alt="CapyChat AI">
<div class="badge spin" id="badge"><svg class="c" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M5 12.5l4.5 4.5L19 7.5"/></svg><svg class="x" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" aria-hidden="true"><path d="M7 7l10 10M17 7L7 17"/></svg></div>
<h1 id="title"></h1><p id="sub"></p>
<button id="close" type="button"></button><p class="hint" id="hint"></p>
</main><script>
const T={{{JsonSerializer.Serialize(text)}}};
const $=id=>document.getElementById(id);
$('close').textContent=T.close;$('title').textContent=T.connecting;
$('close').onclick=()=>{window.close();setTimeout(()=>{$('hint').textContent=T.closeHint},300)};
async function poll(){
 try{const r=await fetch('/status/{{{token}}}',{cache:'no-store'});const s=await r.json();
  if(s.state==='connected'){$('badge').className='badge ok';$('title').textContent=T.connected;$('sub').textContent=T.tools+' '+s.tools+'. '+T.back;return}
  if(s.state==='error'){$('badge').className='badge err';$('title').textContent=T.failed;$('sub').textContent=s.error||'';return}
 }catch(e){}
 setTimeout(poll,1000)}
poll();
</script></body></html>
""";
 }
}
