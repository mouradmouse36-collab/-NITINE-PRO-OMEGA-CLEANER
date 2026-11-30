using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using System.Xml;
using Microsoft.Win32;

namespace NitineEngine
{
    public class DriveStatusItem
    {
        public string DriveLetter { get; set; }
        public string VolumeLabel { get; set; }
        public string FileSystem { get; set; }
        public double TotalGB { get; set; }
        public double FreeGB { get; set; }
    }

    public class StartupItem
    {
        public string Name { get; set; }
        public string Command { get; set; }
        public string Location { get; set; }
        public RegistryKey RootHive { get; set; }
        public string RegPath { get; set; }
    }

    public class ProcItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double MemoryMB { get; set; }
    }

    public class ServiceInfoItem
    {
        public string ServiceName { get; set; }
        public string DisplayName { get; set; }
        public string Status { get; set; }
    }

    public class LargeFileItem
    {
        public string FileName { get; set; }
        public string FullPath { get; set; }
        public double SizeMB { get; set; }
    }

    public class IniHelper
    {
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        public static string ReadValue(string filePath, string section, string key, string defaultValue)
        {
            if (!File.Exists(filePath)) return defaultValue;
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(section, key, defaultValue, temp, 255, filePath);
            return temp.ToString();
        }

        public static void WriteValue(string filePath, string section, string key, string value)
        {
            WritePrivateProfileString(section, key, value, filePath);
        }
    }

    public class XmlRuleLoader
    {
        public static List<string> GetCleanPaths(string xmlPath)
        {
            List<string> paths = new List<string>();
            if (!File.Exists(xmlPath)) return paths;
            XmlDocument doc = new XmlDocument();
            doc.Load(xmlPath);
            XmlNodeList nodes = doc.SelectNodes("//CleanTargets/Folder");
            if (nodes != null)
            {
                foreach (XmlNode node in nodes)
                    paths.Add(Environment.ExpandEnvironmentVariables(node.InnerText.Trim()));
            }
            return paths;
        }

        public static List<string> GetProtectedApps(string xmlPath)
        {
            List<string> list = new List<string>();
            if (!File.Exists(xmlPath)) return list;
            XmlDocument doc = new XmlDocument();
            doc.Load(xmlPath);
            XmlNodeList nodes = doc.SelectNodes("//ProtectedApps/App");
            if (nodes != null)
            {
                foreach (XmlNode node in nodes)
                    list.Add(node.InnerText.Trim());
            }
            return list;
        }
    }

    public class DefragTrimManager
    {
        public static List<DriveStatusItem> GetSystemDrives()
        {
            List<DriveStatusItem> list = new List<DriveStatusItem>();
            foreach (DriveInfo d in DriveInfo.GetDrives())
            {
                if (d.IsReady && d.DriveType == DriveType.Fixed)
                {
                    list.Add(new DriveStatusItem
                    {
                        DriveLetter = d.Name.Replace("\\", ""),
                        VolumeLabel = string.IsNullOrEmpty(d.VolumeLabel) ? "Local Disk" : d.VolumeLabel,
                        FileSystem = d.DriveFormat,
                        TotalGB = Math.Round(d.TotalSize / (1024.0 * 1024.0 * 1024.0), 1),
                        FreeGB = Math.Round(d.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0), 1)
                    });
                }
            }
            return list;
        }

        public static string RunDiskOperation(string driveLetter, string mode)
        {
            // mode: "ANALYZE", "DEFRAG", "TRIM"
            string args = driveLetter + " /U /V";
            if (mode == "ANALYZE") args = driveLetter + " /A /V";
            else if (mode == "TRIM") args = driveLetter + " /L /U /V"; // ??? Retrim ?????? SSD

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("defrag.exe", args);
                psi.RedirectStandardOutput = true;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;

                Process p = Process.Start(psi);
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();

                // ??? ??? ???? ?????? 7 ?? ???? /L ?????? ?? ??? ?????? ???? ????? ??????? ????? /X
                if (mode == "TRIM" && (output.Contains("Invalid") || output.Contains("???")))
                {
                    ProcessStartInfo psiFallback = new ProcessStartInfo("defrag.exe", driveLetter + " /X /U /V");
                    psiFallback.RedirectStandardOutput = true;
                    psiFallback.UseShellExecute = false;
                    psiFallback.CreateNoWindow = true;
                    Process p2 = Process.Start(psiFallback);
                    output = p2.StandardOutput.ReadToEnd();
                    p2.WaitForExit();
                }

                return output;
            }
            catch (Exception ex)
            {
                return "??? ??? ????? ????? ???????: " + ex.Message;
            }
        }
    }

    public class ServicesManager
    {
        public static List<ServiceInfoItem> GetWindowsServices()
        {
            List<ServiceInfoItem> list = new List<ServiceInfoItem>();
            try
            {
                foreach (ServiceController sc in ServiceController.GetServices())
                {
                    list.Add(new ServiceInfoItem
                    {
                        ServiceName = sc.ServiceName,
                        DisplayName = sc.DisplayName,
                        Status = sc.Status == ServiceControllerStatus.Running ? "???? (Running)" : "?????? (Stopped)"
                    });
                }
            }
            catch { }
            list.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
            return list;
        }

        public static bool ToggleService(string serviceName, bool start)
        {
            try
            {
                ServiceController sc = new ServiceController(serviceName);
                if (start && sc.Status != ServiceControllerStatus.Running)
                {
                    sc.Start();
                    sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));
                }
                else if (!start && sc.Status == ServiceControllerStatus.Running && sc.CanStop)
                {
                    sc.Stop();
                    sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                }
                return true;
            }
            catch { return false; }
        }
    }

    public class DiskAnalyzer
    {
        public static List<LargeFileItem> FindLargeFiles(string rootFolder, int minSizeMB)
        {
            List<LargeFileItem> results = new List<LargeFileItem>();
            long minBytes = (long)minSizeMB * 1024 * 1024;
            ScanDirectory(rootFolder, minBytes, results);
            results.Sort((a, b) => b.SizeMB.CompareTo(a.SizeMB));
            return results;
        }

        private static void ScanDirectory(string dir, long minBytes, List<LargeFileItem> results)
        {
            try
            {
                foreach (string file in Directory.GetFiles(dir))
                {
                    try
                    {
                        FileInfo fi = new FileInfo(file);
                        if (fi.Length >= minBytes)
                        {
                            results.Add(new LargeFileItem
                            {
                                FileName = fi.Name,
                                FullPath = fi.FullName,
                                SizeMB = Math.Round(fi.Length / (1024.0 * 1024.0), 1)
                            });
                        }
                    }
                    catch { }
                }

                foreach (string subDir in Directory.GetDirectories(dir))
                {
                    ScanDirectory(subDir, minBytes, results);
                }
            }
            catch { }
        }
    }

    public class ProcessManager
    {
        public static List<ProcItem> GetRunningProcesses()
        {
            List<ProcItem> list = new List<ProcItem>();
            foreach (Process p in Process.GetProcesses())
            {
                try
                {
                    list.Add(new ProcItem
                    {
                        Id = p.Id,
                        Name = p.ProcessName,
                        MemoryMB = Math.Round(p.WorkingSet64 / (1024.0 * 1024.0), 1)
                    });
                }
                catch { }
            }
            list.Sort((a, b) => b.MemoryMB.CompareTo(a.MemoryMB));
            return list;
        }

        public static bool KillProcessById(int pid)
        {
            try
            {
                Process p = Process.GetProcessById(pid);
                p.Kill();
                return true;
            }
            catch { return false; }
        }
    }

public class StartupManager
{
public static List<StartupItem> GetStartupPrograms()

{
List<StartupItem> items = new List<StartupItem>();

string runPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
string runPath32 = @"SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\Run";
ReadRunKey(items, Registry.CurrentUser, runPath, "???????? ?????? (HKCU)");
ReadRunKey(items, Registry.LocalMachine, runPath, "?????? 64-?? (HKLM)");
ReadRunKey(items, Registry.LocalMachine, runPath32, "?????? 32-?? (HKLM)");
return items;
}
private static void ReadRunKey(List<StartupItem> list, RegistryKey hive, string path, string label)

{
try
{
using (RegistryKey key = hive.OpenSubKey(path))
{
if (key == null) return;
foreach (string valName in key.GetValueNames())
{
object val = key.GetValue(valName);
if (val != null)
{
list.Add(new StartupItem
{
Name = valName,
Command = val.ToString(),
Location = label,
RootHive = hive,
RegPath = path
});
}
}
}
}
catch { }
}
public static bool DisableStartupItem(StartupItem item, string backupIni)
{
try
{
if (!string.IsNullOrEmpty(backupIni))
IniHelper.WriteValue(backupIni, "BackupStartup", item.Name, item.Command);
using (RegistryKey key = item.RootHive.OpenSubKey(item.RegPath, true))
{
if (key != null) { key.DeleteValue(item.Name, false); return true; }
}
}
catch { }
return false;
}
}
public class SystemOptimizer
{
[DllImport("psapi.dll")]
static extern int EmptyWorkingSet(IntPtr hwProc);
[DllImport("Shell32.dll", CharSet = CharSet.Unicode)]
static extern uint SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
private class MEMORYSTATUSEX
{
public uint dwLength;
public uint dwMemoryLoad;
public ulong ullTotalPhys;
public ulong ullAvailPhys;
public ulong ullTotalPageFile;
public ulong ullAvailPageFile;
public ulong ullTotalVirtual;
public ulong ullAvailVirtual;
public ulong ullAvailExtendedVirtual;
public MEMORYSTATUSEX() { this.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX)); }
}
[return: MarshalAs(UnmanagedType.Bool)]
[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);
public static uint GetMemoryLoadPercent()
{
MEMORYSTATUSEX memStatus = new MEMORYSTATUSEX();
if (GlobalMemoryStatusEx(memStatus)) return memStatus.dwMemoryLoad;
return 0;
}
public static void EmptyTrash()
{
try { SHEmptyRecycleBin(IntPtr.Zero, null, 7); } catch { }
}
public static int OptimizeRAM()
{
int count = 0;
foreach (Process p in Process.GetProcesses())
{
try { EmptyWorkingSet(p.Handle); count++; } catch { }
}
return count;
}
public static bool ApplyFastShutdown(string timeoutMs)
{
try
{
using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", true))
{
if (key != null)
{
key.SetValue("AutoEndTasks", "1", RegistryValueKind.String);
key.SetValue("HungAppTimeout", timeoutMs, RegistryValueKind.String);
key.SetValue("WaitToKillAppTimeout", timeoutMs, RegistryValueKind.String);
}
}
using (RegistryKey sysKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control", true))
{
if (sysKey != null) sysKey.SetValue("WaitToKillServiceTimeout", timeoutMs, RegistryValueKind.String);
}
return true;
}
catch { return false; }
}
public static void FlushNetworkCache()
{
ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c ipconfig /flushdns && netsh winsock reset");
psi.CreateNoWindow = true;
psi.UseShellExecute = false;
Process p = Process.Start(psi);
if (p != null) p.WaitForExit();
}
}
public class CoreCleaner
{
public static long CleanFolder(string folderPath)
{
long freedBytes = 0;
if (!Directory.Exists(folderPath)) return 0;
foreach (string file in Directory.GetFiles(folderPath))
{
try
{
FileInfo fi = new FileInfo(file);
long size = fi.Length;
fi.Delete();
freedBytes += size;
}
catch { }
}
foreach (string dir in Directory.GetDirectories(folderPath))
{
try { Directory.Delete(dir, true); } catch { }
}
return freedBytes;
}
public static int ForceRemoveLeftovers(string appName, RegistryKey rootHive, string baseRegPath, string subKey)
{
int removedCount = 0;
try
{
using (RegistryKey key = rootHive.OpenSubKey(baseRegPath, true))
{
if (key != null) key.DeleteSubKeyTree(subKey);
}
}
catch { }
string[] parts = appName.Split(new char[] { ' ', '-', '(', '[' }, StringSplitOptions.RemoveEmptyEntries);
string keyword = parts.Length > 0 ? parts.GetValue(0).ToString() : "";

if (keyword.Length >= 3)
{
string[] scanDirs = new string[]
{
Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + " (x86)",
Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
};
foreach (string baseDir in scanDirs)
{
if (!Directory.Exists(baseDir)) continue;
try
{
foreach (string dir in Directory.GetDirectories(baseDir))
{
if (Path.GetFileName(dir).IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
{
try { Directory.Delete(dir, true); removedCount++; } catch { }
}
}
}
catch { }
}
}
return removedCount;
}
}
}



