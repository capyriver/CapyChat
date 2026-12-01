namespace LocalChat;
/// <summary>Test stand-in for src/Loc.cs, which also contains WinForms message boxes.</summary>
static class Loc {
 public static string Language {get;set;}="ru";
 public static string T(string? text)=>text??"";
}
