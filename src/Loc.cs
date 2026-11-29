using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
namespace LocalChat;
/// <summary>Translates host text for native Windows dialogs (file pickers, message boxes, token prompt).
/// Uses the same fragment table as the web interface (src/ui/i18n/backend-*.json, merged by tools/build-ui.cjs).
/// Text inside the WebView is translated by the interface itself.</summary>
static class Loc {
 public static string Language {get;set;}="ru";
 public static readonly string[] Supported={"ru","en","zh-CN","kk"};
 static Dictionary<string,string[]>? table;
 static Regex? pattern;
 static void Load(){
  if(table!=null)return;
  using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("LocalChat.backend-i18n.json");
  table=stream==null?new():JsonSerializer.Deserialize<Dictionary<string,string[]>>(stream)??new();
  var keys=table.Keys.OrderByDescending(k=>k.Length).Select(Regex.Escape).ToArray();
  pattern=keys.Length==0?null:new Regex(string.Join("|",keys),RegexOptions.CultureInvariant);
 }
 public static string Normalize(string? language)=>language is "en" or "zh-CN" or "kk"?language:"ru";
 public static string T(string? text){
  if(string.IsNullOrEmpty(text))return text??"";
  int column=Language switch{"en"=>0,"zh-CN"=>1,"kk"=>2,_=>-1};
  if(column<0)return text;
  Load();
  return pattern==null?text:pattern.Replace(text,m=>table!.TryGetValue(m.Value,out var row)&&row.Length>column&&row[column].Length>0?row[column]:m.Value);
 }
}
/// <summary>MessageBox that shows its text in the interface language.</summary>
static class LocBox {
 public static DialogResult Show(string text)=>MessageBox.Show(Loc.T(text));
 public static DialogResult Show(string text,string caption)=>MessageBox.Show(Loc.T(text),Loc.T(caption));
 public static DialogResult Show(string text,string caption,MessageBoxButtons buttons)=>MessageBox.Show(Loc.T(text),Loc.T(caption),buttons);
 public static DialogResult Show(string text,string caption,MessageBoxButtons buttons,MessageBoxIcon icon)=>MessageBox.Show(Loc.T(text),Loc.T(caption),buttons,icon);
 public static DialogResult Show(string text,string caption,MessageBoxButtons buttons,MessageBoxIcon icon,MessageBoxDefaultButton defaultButton)=>MessageBox.Show(Loc.T(text),Loc.T(caption),buttons,icon,defaultButton);
 public static DialogResult Show(IWin32Window owner,string text,string caption)=>MessageBox.Show(owner,Loc.T(text),Loc.T(caption));
 public static DialogResult Show(IWin32Window owner,string text,string caption,MessageBoxButtons buttons)=>MessageBox.Show(owner,Loc.T(text),Loc.T(caption),buttons);
 public static DialogResult Show(IWin32Window owner,string text,string caption,MessageBoxButtons buttons,MessageBoxIcon icon)=>MessageBox.Show(owner,Loc.T(text),Loc.T(caption),buttons,icon);
 public static DialogResult Show(IWin32Window owner,string text,string caption,MessageBoxButtons buttons,MessageBoxIcon icon,MessageBoxDefaultButton defaultButton)=>MessageBox.Show(owner,Loc.T(text),Loc.T(caption),buttons,icon,defaultButton);
}
