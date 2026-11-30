using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace LocalChat;
/// <summary>GitHub sign-in for the GitHub MCP server through the OAuth device flow.
/// GitHub's MCP endpoint supports OAuth, but GitHub has no dynamic client registration, so the generic
/// mcp-remote OAuth path cannot register itself. The device flow needs only the public client ID of a
/// GitHub OAuth App with "Enable Device Flow" switched on: no client secret, no personal access token,
/// nothing for the user to copy except the one-time code GitHub shows. The resulting OAuth token is kept
/// only on this PC, encrypted with Windows DPAPI for the current user, inside the per-connection
/// mcp-auth folder that "Forget sign-in" deletes.</summary>
static class GitHubOAuth {
 /// <summary>Client ID of a GitHub OAuth App with Device Flow enabled. Empty: GitHub sign-in is switched
 /// off in this build until a new OAuth App is registered.</summary>
 public const string ClientId="";
 public static bool Configured=>ClientId.Length>0;
 const string Scopes="repo read:org read:user";
 static readonly byte[] Entropy=Encoding.UTF8.GetBytes("CapyRiver.GitHubOAuth.v1");
 static readonly HttpClient http=CreateClient();
 static HttpClient CreateClient(){var c=new HttpClient{Timeout=TimeSpan.FromSeconds(30)};c.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));c.DefaultRequestHeaders.UserAgent.ParseAdd("CapyRiver/"+AppPaths.Version);return c;}

 public sealed record DeviceCode(string Device,string User,string VerificationUri,int Interval,DateTime Expires);

 static string TokenPath(string root)=>Path.Combine(McpRuntime.AuthDirectory(root,"github"),"oauth-token.bin");
 public static string? Saved(string root){
  try{var path=TokenPath(root);if(!File.Exists(path))return null;var token=Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(path),Entropy,DataProtectionScope.CurrentUser));return token.Length>0?token:null;}
  catch{return null;}
 }
 static void Save(string root,string token)=>File.WriteAllBytes(TokenPath(root),ProtectedData.Protect(Encoding.UTF8.GetBytes(token),Entropy,DataProtectionScope.CurrentUser));

 static async Task<JsonElement> Post(string url,Dictionary<string,string> form,CancellationToken ct){
  using var response=await http.PostAsync(url,new FormUrlEncodedContent(form),ct);
  string body=await response.Content.ReadAsStringAsync(ct);if(body.Length>20000)throw new McpRuntimeException("GitHub вернул слишком длинный ответ.");
  try{using var doc=JsonDocument.Parse(body);return doc.RootElement.Clone();}
  catch(JsonException){throw new McpRuntimeException("GitHub вернул неожиданный ответ ("+(int)response.StatusCode+"). Повтори вход позже.");}
 }
 static string Text(JsonElement e,string name)=>e.TryGetProperty(name,out var v)&&v.ValueKind==JsonValueKind.String?v.GetString()??"":"";
 static int Number(JsonElement e,string name,int fallback)=>e.TryGetProperty(name,out var v)&&v.TryGetInt32(out int n)?n:fallback;

 public static async Task<DeviceCode> Start(CancellationToken ct){
  if(!Configured)throw new McpRuntimeException("Вход в GitHub через OAuth ещё не настроен в этой сборке: нет ID OAuth-приложения CapyRiver. Остальные сервисы подключаются как обычно.");
  var r=await Post("https://github.com/login/device/code",new(){{"client_id",ClientId},{"scope",Scopes}},ct);
  string device=Text(r,"device_code"),user=Text(r,"user_code"),uri=Text(r,"verification_uri");
  if(device==""||user==""||!uri.StartsWith("https://github.com/",StringComparison.Ordinal))throw new McpRuntimeException("GitHub не выдал код входа"+(Text(r,"error")!=""?" ("+Text(r,"error")+")":"")+". Повтори позже.");
  return new(device,user,uri,Math.Clamp(Number(r,"interval",5),1,60),DateTime.UtcNow.AddSeconds(Math.Clamp(Number(r,"expires_in",900),60,1800)));
 }

 /// <summary>Waits until the user approves the code on github.com, then stores the token locally.</summary>
 public static async Task<string> Finish(string root,DeviceCode code,CancellationToken ct){
  int interval=code.Interval;
  while(DateTime.UtcNow<code.Expires){
   await Task.Delay(TimeSpan.FromSeconds(interval),ct);
   var r=await Post("https://github.com/login/oauth/access_token",new(){{"client_id",ClientId},{"device_code",code.Device},{"grant_type","urn:ietf:params:oauth:grant-type:device_code"}},ct);
   string token=Text(r,"access_token");
   if(token!=""){Save(root,token);return token;}
   switch(Text(r,"error")){
    case "authorization_pending":continue;
    case "slow_down":interval=Math.Min(60,Number(r,"interval",interval+5));continue;
    case "access_denied":throw new McpRuntimeException("Вход в GitHub отклонён на сайте GitHub.");
    case "expired_token":throw new McpRuntimeException("Код входа GitHub истёк. Нажми «Подключить» ещё раз.");
    default:throw new McpRuntimeException("GitHub не завершил вход ("+(Text(r,"error") is var e&&e!=""?e:"нет ответа")+"). Повтори позже.");
   }
  }
  throw new McpRuntimeException("Код входа GitHub истёк. Нажми «Подключить» ещё раз.");
 }
}
