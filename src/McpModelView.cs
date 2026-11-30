using System.Text;
using System.Text.Json;
namespace LocalChat;
/// <summary>CapyBrowser-style view of MCP tools for small local models. CapyBrowser compresses a web page into
/// short text plus a numbered list of elements; this does the same for MCP: a numbered tool list and a plain
/// argument list with a ready call skeleton, instead of raw JSON Schema that a 4B model tends to misread.
/// The full schema is appended only when the plain list would lose structure (nested objects, unions).</summary>
static class McpModelView {
 static string Cut(string text,int max){text=string.Join(' ',text.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries));return text.Length>max?text[..max]+"…":text;}
 static string TypeOf(JsonElement s){
  if(s.ValueKind!=JsonValueKind.Object)return "any";
  if(s.TryGetProperty("enum",out var e)&&e.ValueKind==JsonValueKind.Array)return string.Join("|",e.EnumerateArray().Take(8).Select(v=>v.ValueKind==JsonValueKind.String?"\""+v.GetString()+"\"":v.GetRawText()))+(e.GetArrayLength()>8?"|…":"");
  string type=s.TryGetProperty("type",out var t)?t.ValueKind==JsonValueKind.Array?string.Join("|",t.EnumerateArray().Select(x=>x.GetString())):t.GetString()??"any":s.TryGetProperty("anyOf",out _)||s.TryGetProperty("oneOf",out _)?"one of several types":"any";
  if(type=="array"&&s.TryGetProperty("items",out var items))return "array of "+TypeOf(items);
  return type;
 }
 static string Placeholder(JsonElement s){
  string type=TypeOf(s);
  if(s.TryGetProperty("enum",out var e)&&e.ValueKind==JsonValueKind.Array&&e.GetArrayLength()>0)return e[0].GetRawText();
  return type switch{"string"=>"\"<string>\"","integer"=>"0","number"=>"0","boolean"=>"false",_ when type.StartsWith("array")=>"[]","object"=>"{}",_=>"\"<value>\""};
 }
 /// <summary>True when the plain argument list cannot express the schema faithfully.</summary>
 static bool Lossy(JsonElement schema){
  if(schema.ValueKind!=JsonValueKind.Object)return true;
  if(!schema.TryGetProperty("properties",out var props)||props.ValueKind!=JsonValueKind.Object)return false;
  foreach(var p in props.EnumerateObject()){
   var v=p.Value;if(v.ValueKind!=JsonValueKind.Object)continue;
   if(v.TryGetProperty("anyOf",out _)||v.TryGetProperty("oneOf",out _)||v.TryGetProperty("allOf",out _)||v.TryGetProperty("$ref",out _))return true;
   if(v.TryGetProperty("properties",out _))return true;
   if(v.TryGetProperty("items",out var items)&&items.ValueKind==JsonValueKind.Object&&(items.TryGetProperty("properties",out _)||items.TryGetProperty("anyOf",out _)))return true;
  }
  return false;
 }
 public static string Describe(string server,McpTool tool,bool alwaysSchema){
  var schema=tool.Schema;var sb=new StringBuilder();
  sb.AppendLine("TOOL "+server+" / "+tool.Name+(tool.ReadOnlyHint?" (read-only)":""));
  if(tool.Description!="")sb.AppendLine("WHAT: "+Cut(tool.Description,400));
  var required=schema.ValueKind==JsonValueKind.Object&&schema.TryGetProperty("required",out var r)&&r.ValueKind==JsonValueKind.Array?r.EnumerateArray().Select(x=>x.GetString()??"").ToHashSet():new HashSet<string>();
  var skeleton=new List<string>();
  if(schema.ValueKind==JsonValueKind.Object&&schema.TryGetProperty("properties",out var props)&&props.ValueKind==JsonValueKind.Object&&props.EnumerateObject().Any()){
   sb.AppendLine("ARGUMENTS:");int n=0;
   foreach(var p in props.EnumerateObject().OrderByDescending(p=>required.Contains(p.Name))){
    if(++n>40){sb.AppendLine("  … more optional arguments in the full schema");break;}
    bool must=required.Contains(p.Name);string desc=p.Value.ValueKind==JsonValueKind.Object&&p.Value.TryGetProperty("description",out var d)&&d.ValueKind==JsonValueKind.String?Cut(d.GetString()??"",120):"";
    sb.AppendLine("  "+p.Name+": "+TypeOf(p.Value)+(must?" (required)":" (optional)")+(desc!=""?" — "+desc:""));
    if(must)skeleton.Add(JsonSerializer.Serialize(p.Name)+":"+Placeholder(p.Value));
   }
  }else sb.AppendLine("ARGUMENTS: none");
  sb.AppendLine("CALL: {\"tool\":\"mcp_call\",\"server\":"+JsonSerializer.Serialize(server)+",\"name\":"+JsonSerializer.Serialize(tool.Name)+",\"arguments\":{"+string.Join(",",skeleton)+"}}");
  sb.AppendLine("Replace every <placeholder> with a real value from the user's request. Never send placeholders.");
  if(alwaysSchema||Lossy(schema))sb.AppendLine("FULL inputSchema: "+schema.GetRawText());
  return sb.ToString().TrimEnd();
 }
 public static string List(string server,IEnumerable<McpMatch> tools,int total){
  var sb=new StringBuilder();int n=0;
  foreach(var t in tools)sb.AppendLine("["+ ++n +"] "+t.Name+(t.Description!=""?" — "+Cut(t.Description,90):""));
  if(n==0)sb.AppendLine("No matching tools.");
  sb.Append("Server "+server+": "+total+" tools. Next: mcp_describe_tool(server, name) for the one you need, then mcp_call.");
  return sb.ToString();
 }
}
