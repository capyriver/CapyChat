using System.Diagnostics;
using System.Runtime.InteropServices;
namespace LocalChat;
/// <summary>CPU, RAM and NVIDIA GPU load for the load panel, plus the processes using the most memory and CPU.
/// CPU comes from GetSystemTimes deltas, RAM from GlobalMemoryStatusEx and the GPU from nvidia-smi
/// (other GPU vendors show no GPU figures rather than a guess).</summary>
sealed class SystemStats {
 [StructLayout(LayoutKind.Sequential)] struct FileTime{public uint Low,High;public ulong Value=>((ulong)High<<32)|Low;}
 [DllImport("kernel32.dll",SetLastError=true)] static extern bool GetSystemTimes(out FileTime idle,out FileTime kernel,out FileTime user);
 [StructLayout(LayoutKind.Sequential)] struct MemoryStatus{public uint Length,Load;public ulong TotalPhys,AvailPhys,TotalPage,AvailPage,TotalVirtual,AvailVirtual,AvailExtended;}
 [DllImport("kernel32.dll",SetLastError=true)] static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);
 ulong lastIdle,lastTotal;readonly Dictionary<int,TimeSpan> lastCpu=new();DateTime lastSample=DateTime.UtcNow;
 static readonly string Smi=Path.Combine(Environment.SystemDirectory,"nvidia-smi.exe");
 public sealed record Gpu(string Name,int Load,long UsedMb,long TotalMb);
 public sealed record Proc(string Name,long Mb,double Cpu);
 public sealed record Sample(double Cpu,long RamUsedMb,long RamTotalMb,Gpu? Gpu,Proc[] Top);
 public Sample Read(){
  double cpu=0;if(GetSystemTimes(out var idle,out var kernel,out var user)){ulong total=kernel.Value+user.Value,dt=total-lastTotal,di=idle.Value-lastIdle;if(lastTotal!=0&&dt>0)cpu=Math.Clamp(100.0*(dt-di)/dt,0,100);lastTotal=total;lastIdle=idle.Value;}
  var mem=new MemoryStatus{Length=(uint)Marshal.SizeOf<MemoryStatus>()};GlobalMemoryStatusEx(ref mem);
  return new(Math.Round(cpu,1),(long)((mem.TotalPhys-mem.AvailPhys)>>20),(long)(mem.TotalPhys>>20),ReadGpu(),TopProcesses());
 }
 static Gpu? ReadGpu(){
  if(!File.Exists(Smi))return null;
  try{
   var info=new ProcessStartInfo(Smi){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
   foreach(var a in new[]{"--query-gpu=name,utilization.gpu,memory.used,memory.total","--format=csv,noheader,nounits"})info.ArgumentList.Add(a);
   using var p=Process.Start(info);if(p==null)return null;string line=p.StandardOutput.ReadLine()??"";if(!p.WaitForExit(3000)){try{p.Kill();}catch{}return null;}
   var f=line.Split(',').Select(x=>x.Trim()).ToArray();
   return f.Length==4&&int.TryParse(f[1],out int load)&&long.TryParse(f[2],out long used)&&long.TryParse(f[3],out long total)?new(f[0],load,used,total):null;
  }catch{return null;}
 }
 Proc[] TopProcesses(){
  var now=DateTime.UtcNow;double span=Math.Max(0.2,(now-lastSample).TotalSeconds)*Environment.ProcessorCount;lastSample=now;
  var seen=new Dictionary<int,TimeSpan>();var list=new List<Proc>();
  foreach(var p in Process.GetProcesses()){
   using(p){try{
    if(p.Id==0||p.Id==4)continue;var cpu=p.TotalProcessorTime;seen[p.Id]=cpu;
    double share=lastCpu.TryGetValue(p.Id,out var before)?Math.Clamp((cpu-before).TotalSeconds/span*100,0,100):0;
    list.Add(new(p.ProcessName,p.WorkingSet64>>20,Math.Round(share,1)));
   }catch{}}
  }
  lastCpu.Clear();foreach(var kv in seen)lastCpu[kv.Key]=kv.Value;
  // Group by name (Chrome, python and similar run many processes), heaviest first by memory and CPU together.
  return list.GroupBy(x=>x.Name,StringComparer.OrdinalIgnoreCase).Select(g=>new Proc(g.Key,g.Sum(x=>x.Mb),Math.Round(g.Sum(x=>x.Cpu),1)))
   .OrderByDescending(x=>x.Mb/64.0+x.Cpu).Take(5).ToArray();
 }
}
