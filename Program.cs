using System;
using System.Management;
using System.Runtime.InteropServices;

namespace SystemInfoCLI
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--help")
            {
                PrintHelp();
                return;
            }

            Console.WriteLine("=== Windows System Information ===\n");
            
            PrintSystemInfo();
            PrintProcessorInfo();
            PrintMemoryInfo();
            PrintOSInfo();
            PrintDiskInfo();
            PrintNetworkInfo();
        }

        static void PrintHelp()
        {
            Console.WriteLine("SystemInfoCLI - Windows System Information Tool");
            Console.WriteLine("\nUsage: SystemInfoCLI");
            Console.WriteLine("       SystemInfoCLI --help");
            Console.WriteLine("\nShows detailed system information including:");
            Console.WriteLine("  - System (Computer name, domain)");
            Console.WriteLine("  - Processor (Name, cores, threads)");
            Console.WriteLine("  - Memory (Total, available)");
            Console.WriteLine("  - Operating System");
            Console.WriteLine("  - Disk drives");
            Console.WriteLine("  - Network adapters");
        }

        static void PrintSystemInfo()
        {
            Console.WriteLine("[System]");
            Console.WriteLine($"  Computer Name: {Environment.MachineName}");
            Console.WriteLine($"  User Name: {Environment.UserName}");
            Console.WriteLine($"  Domain: {Environment.UserDomainName}");
            Console.WriteLine($"  Processor Count: {Environment.ProcessorCount}");
            Console.WriteLine($"  System Directory: {Environment.SystemDirectory}");
            Console.WriteLine();
        }

        static void PrintProcessorInfo()
        {
            Console.WriteLine("[Processor]");
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
                foreach (ManagementObject obj in searcher.Get())
                {
                    Console.WriteLine($"  Name: {obj["Name"]}");
                    Console.WriteLine($"  Manufacturer: {obj["Manufacturer"]}");
                    Console.WriteLine($"  Architecture: {GetArchitecture((ushort)obj["Architecture"])}");
                    Console.WriteLine($"  Max Clock Speed: {obj["MaxClockSpeed"]} MHz");
                    Console.WriteLine($"  Current Clock Speed: {obj["CurrentClockSpeed"]} MHz");
                    Console.WriteLine($"  Number of Cores: {obj["NumberOfCores"]}");
                    Console.WriteLine($"  Number of Logical Processors: {obj["NumberOfLogicalProcessors"]}");
                    Console.WriteLine($"  L2 Cache Size: {obj["L2CacheSize"]} KB");
                    Console.WriteLine($"  L3 Cache Size: {obj["L3CacheSize"]} KB");
                    Console.WriteLine($"  Processor ID: {obj["ProcessorId"]}");
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
            Console.WriteLine();
        }

        static string GetArchitecture(ushort arch)
        {
            return arch switch
            {
                0 => "x86",
                1 => "MIPS",
                2 => "Alpha",
                3 => "PowerPC",
                5 => "ARM",
                6 => "ia64",
                9 => "x64",
                _ => "Unknown"
            };
        }

        static void PrintMemoryInfo()
        {
            Console.WriteLine("[Memory]");
            var totalMemory = GetTotalPhysicalMemory();
            var availableMemory = GetAvailablePhysicalMemory();
            var usedMemory = totalMemory - availableMemory;
            
            Console.WriteLine($"  Total Physical Memory: {FormatBytes(totalMemory)}");
            Console.WriteLine($"  Available Physical Memory: {FormatBytes(availableMemory)}");
            Console.WriteLine($"  Used Physical Memory: {FormatBytes(usedMemory)}");
            Console.WriteLine($"  Usage: {(double)usedMemory / totalMemory * 100:F1}%");
            Console.WriteLine();
        }

        static long GetTotalPhysicalMemory()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");
                foreach (ManagementObject obj in searcher.Get())
                {
                    return Convert.ToInt64(obj["TotalPhysicalMemory"]);
                }
            }
            catch { }
            return 0;
        }

        static long GetAvailablePhysicalMemory()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT FreePhysicalMemory FROM Win32_OperatingSystem");
                foreach (ManagementObject obj in searcher.Get())
                {
                    return Convert.ToInt64(obj["FreePhysicalMemory"]) * 1024;
                }
            }
            catch { }
            return 0;
        }

        static void PrintOSInfo()
        {
            Console.WriteLine("[Operating System]");
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
                foreach (ManagementObject obj in searcher.Get())
                {
                    Console.WriteLine($"  Caption: {obj["Caption"]}");
                    Console.WriteLine($"  Version: {obj["Version"]}");
                    Console.WriteLine($"  Build Number: {obj["BuildNumber"]}");
                    Console.WriteLine($"  Architecture: {obj["OSArchitecture"]}");
                    Console.WriteLine($"  Install Date: {obj["InstallDate"]}");
                    Console.WriteLine($"  Last Boot Up Time: {obj["LastBootUpTime"]}");
                    Console.WriteLine($"  Windows Directory: {obj["WindowsDirectory"]}");
                    Console.WriteLine($"  System Directory: {obj["SystemDirectory"]}");
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
            Console.WriteLine();
        }

        static void PrintDiskInfo()
        {
            Console.WriteLine("[Disk Drives]");
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_LogicalDisk WHERE DriveType=3");
                foreach (ManagementObject obj in searcher.Get())
                {
                    var total = Convert.ToInt64(obj["Size"]);
                    var free = Convert.ToInt64(obj["FreeSpace"]);
                    var used = total - free;
                    
                    Console.WriteLine($"  Drive {obj["DeviceID"]}");
                    Console.WriteLine($"    Volume Name: {obj["VolumeName"]}");
                    Console.WriteLine($"    File System: {obj["FileSystem"]}");
                    Console.WriteLine($"    Total Size: {FormatBytes(total)}");
                    Console.WriteLine($"    Free Space: {FormatBytes(free)}");
                    Console.WriteLine($"    Used Space: {FormatBytes(used)}");
                    if (total > 0)
                        Console.WriteLine($"    Usage: {(double)used / total * 100:F1}%");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
            Console.WriteLine();
        }

        static void PrintNetworkInfo()
        {
            Console.WriteLine("[Network Adapters]");
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapter WHERE PhysicalAdapter=True");
                foreach (ManagementObject obj in searcher.Get())
                {
                    Console.WriteLine($"  Name: {obj["Name"]}");
                    Console.WriteLine($"  Description: {obj["Description"]}");
                    Console.WriteLine($"  MAC Address: {obj["MACAddress"]}");
                    Console.WriteLine($"  Status: {obj["Status"]}");
                    Console.WriteLine($"  Speed: {obj["Speed"]}");
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
            Console.WriteLine();
        }

        static string FormatBytes(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:F2} {sizes[order]}";
        }
    }
}
