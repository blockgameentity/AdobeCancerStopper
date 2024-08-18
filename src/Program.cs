using System.Diagnostics;
using System.Management;

var dict = new Dictionary<string, string>
{
    {"ps", @"Photoshop 2024\Photoshop.exe"},
    {"pr", @"Premiere Pro 2024\Adobe Premiere Pro.exe"},
    {"ae", @"After Effects 2024\Support Files\AfterFX.exe"},
    {"au", @"Audition 2024\Adobe Audition.exe"},
    {"ai", @"Illustrator 2024\Support Files\Contents\Windows\Illustrator.exe"}
};

string? realPath = null;

if (args.Length >= 1)
{
    foreach (var kvp in dict.Where(kvp => args[0] == $"-{kvp.Key}"))
        realPath = GetFullPath(kvp.Key);
}

var proc = Process.Start(realPath!);

proc.WaitForExit();

Thread.Sleep(8000);

foreach (var procc in GetChildProcesses(proc).ToList()) procc.Kill();
return;

string? GetFullPath(string product)
{
    return dict.Where(kvp => kvp.Key == product).Select(
        kvp => @$"C:\Program Files\Adobe\Adobe {kvp.Value}").FirstOrDefault();
}

IEnumerable<Process> GetChildProcesses(Process process) 
    => new ManagementObjectSearcher(
            $"Select * From Win32_Process Where ParentProcessID={process.Id}")
        .Get()
        .Cast<ManagementObject>()
        .Select(mo =>
            Process.GetProcessById(Convert.ToInt32(mo["ProcessID"])))
        .ToList();
