namespace LocalChat;
/// <summary>Single place for the product name and the local data folder.
/// Data written by the previous product name is moved once, never deleted.</summary>
static class AppPaths {
 public const string Product="CapyChat AI";
 public const string Version="2.0.4";
 const string LegacyFolder="NORA";
 static string? root;
 static string LocalData=>Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
 public static string Root=>root??=Resolve();
 static string Resolve(){
  string current=Path.Combine(LocalData,Product),legacy=Path.Combine(LocalData,LegacyFolder);
  if(Directory.Exists(current)||!Directory.Exists(legacy))return current;
  // The previous build may still be running and holding files: keep using its folder in that case.
  if(Mutex.TryOpenExisting("Local\\NORA-"+Environment.UserName,out var running)){running.Dispose();return legacy;}
  try{Directory.Move(legacy,current);return current;}catch(Exception){return legacy;}
 }
}
