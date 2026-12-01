using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using Microsoft.Win32;

namespace Mirrivo.Installer;

public static class InstallManager
{
    public const string AppVersion = "1.0.4";
    public const string AppName = "Mirro";

    public static string GetDefaultInstallDir()
    {
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Mirro");
    }

    public static bool IsMirrivoRunning()
    {
        return Process.GetProcessesByName("Mirro").Length > 0 || Process.GetProcessesByName("Mirrivo").Length > 0;
    }

    public static void KillRunningMirrivo()
    {
        try
        {
            foreach (var procName in new[] { "Mirro", "Mirrivo" })
            {
                var processes = Process.GetProcessesByName(procName);
                foreach (var p in processes)
                {
                    try
                    {
                        p.Kill();
                        p.WaitForExit(2000);
                    }
                    catch { }
                }
            }
        }
        catch { }
    }

    public static async Task InstallAsync(
        string destinationDir,
        bool createDesktopShortcut,
        bool pinToTaskbar,
        bool createStartMenuShortcut,
        bool launchAfterInstall,
        IProgress<(int Progress, string Status)> progress)
    {
        await Task.Run(async () =>
        {
            progress.Report((5, "Closing any running instances of Mirro..."));
            KillRunningMirrivo();
            await Task.Delay(300);

            progress.Report((10, "Preparing installation directory..."));
            Directory.CreateDirectory(destinationDir);

            // Locate payload zip (embedded resource or adjacent)
            Stream? zipStream = null;
            var assembly = Assembly.GetExecutingAssembly();
            string resourceName = assembly.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("payload.zip", StringComparison.OrdinalIgnoreCase)) ?? "";

            if (!string.IsNullOrEmpty(resourceName))
            {
                zipStream = assembly.GetManifestResourceStream(resourceName);
            }

            if (zipStream == null)
            {
                // Fallback to file adjacent to setup
                string adjacentZip = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "payload.zip");
                if (File.Exists(adjacentZip))
                {
                    zipStream = File.OpenRead(adjacentZip);
                }
            }

            if (zipStream == null)
            {
                throw new FileNotFoundException("Installation payload (payload.zip) not found.");
            }

            using (zipStream)
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                int totalEntries = archive.Entries.Count;
                int current = 0;

                foreach (var entry in archive.Entries)
                {
                    current++;
                    string destinationPath = Path.GetFullPath(Path.Combine(destinationDir, entry.FullName));

                    if (!destinationPath.StartsWith(Path.GetFullPath(destinationDir), StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (string.IsNullOrEmpty(entry.Name))
                    {
                        Directory.CreateDirectory(destinationPath);
                        continue;
                    }

                    Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);

                    int pct = 15 + (int)((current / (double)totalEntries) * 60);
                    progress.Report((pct, $"Extracting {entry.Name}..."));

                    entry.ExtractToFile(destinationPath, overwrite: true);
                }
            }

            // Copy self as uninstall.exe for clean removal later
            try
            {
                string currentExe = Process.GetCurrentProcess().MainModule?.FileName ?? "";
                if (!string.IsNullOrEmpty(currentExe) && File.Exists(currentExe))
                {
                    string uninstallerPath = Path.Combine(destinationDir, "uninstall.exe");
                    File.Copy(currentExe, uninstallerPath, overwrite: true);
                }
            }
            catch { }

            string targetExe = Path.Combine(destinationDir, "Mirro.exe");

            // Create Shortcuts
            if (createDesktopShortcut)
            {
                progress.Report((80, "Creating Desktop shortcut..."));
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string desktopLnk = Path.Combine(desktopPath, "Mirro.lnk");
                CreateShortcut(desktopLnk, targetExe, destinationDir, "Mirro - Ultra-Fast Android Mirroring & Dual Display");
            }

            if (createStartMenuShortcut)
            {
                progress.Report((85, "Adding to Start Menu..."));
                string startMenuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Mirro");
                Directory.CreateDirectory(startMenuDir);
                string startMenuLnk = Path.Combine(startMenuDir, "Mirro.lnk");
                CreateShortcut(startMenuLnk, targetExe, destinationDir, "Mirro - Ultra-Fast Android Mirroring & Dual Display");
            }

            if (pinToTaskbar)
            {
                progress.Report((90, "Pinning to Windows Taskbar..."));
                PinToTaskbar(targetExe, destinationDir);
            }

            // Register with Windows Uninstall registry
            progress.Report((95, "Registering in Windows Installed Apps..."));
            RegisterUninstaller(destinationDir);

            progress.Report((100, "Installation complete!"));
            await Task.Delay(400);

            if (launchAfterInstall && File.Exists(targetExe))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(targetExe)
                    {
                        WorkingDirectory = destinationDir,
                        UseShellExecute = true
                    });
                }
                catch { }
            }
        });
    }

    public static void CreateShortcut(string shortcutPath, string targetPath, string workingDir, string description)
    {
        try
        {
            Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;

            dynamic? shell = Activator.CreateInstance(shellType);
            if (shell == null) return;

            dynamic? shortcut = shell.CreateShortcut(shortcutPath);
            if (shortcut == null) return;

            shortcut.TargetPath = targetPath;
            shortcut.WorkingDirectory = workingDir;
            shortcut.Description = description;
            shortcut.IconLocation = $"{targetPath},0";
            shortcut.Save();
        }
        catch { }
    }

    public static void PinToTaskbar(string targetExe, string destinationDir)
    {
        try
        {
            // 1. Copy shortcut into Taskbar pinned folder
            string taskbarDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar");
            if (Directory.Exists(taskbarDir))
            {
                string taskbarLnk = Path.Combine(taskbarDir, "Mirro.lnk");
                CreateShortcut(taskbarLnk, targetExe, destinationDir, "Mirro");
            }

            // 2. Shell.Application Taskbar Pin verb
            Type? shellAppType = Type.GetTypeFromProgID("Shell.Application");
            if (shellAppType != null)
            {
                dynamic? shellApp = Activator.CreateInstance(shellAppType);
                string dir = Path.GetDirectoryName(targetExe)!;
                string file = Path.GetFileName(targetExe);
                dynamic? folder = shellApp?.NameSpace(dir);
                dynamic? item = folder?.ParseName(file);
                dynamic? verbs = item?.Verbs();
                if (verbs != null)
                {
                    foreach (dynamic verb in verbs)
                    {
                        string name = ((string)verb.Name()).Replace("&", "").ToLower();
                        if (name.Contains("pin to taskbar") || name.Contains("taskbarpin") || name.Contains("टास्कबार"))
                        {
                            verb.DoIt();
                            break;
                        }
                    }
                }
            }
        }
        catch { }
    }

    public static void RegisterUninstaller(string installDir)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Mirro");
            if (key == null) return;

            string uninstallerPath = Path.Combine(installDir, "uninstall.exe");
            string mainExePath = Path.Combine(installDir, "Mirro.exe");

            key.SetValue("DisplayName", "Mirro");
            key.SetValue("DisplayVersion", AppVersion);
            key.SetValue("Publisher", "Mirro Team");
            key.SetValue("DisplayIcon", $"{mainExePath},0");
            key.SetValue("InstallLocation", installDir);
            key.SetValue("UninstallString", $"\"{uninstallerPath}\" --uninstall");
            key.SetValue("QuietUninstallString", $"\"{uninstallerPath}\" --uninstall --silent");
            key.SetValue("EstimatedSize", 240000, RegistryValueKind.DWord);
            key.SetValue("NoModify", 1, RegistryValueKind.DWord);
            key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            key.SetValue("HelpLink", "https://github.com/anmoldev06/MIRRIVO");
            key.SetValue("URLInfoAbout", "https://github.com/anmoldev06/MIRRIVO");
        }
        catch { }
    }

    public static void UnregisterUninstaller()
    {
        try
        {
            Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Mirro", throwOnMissingSubKey: false);
            Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Mirrivo", throwOnMissingSubKey: false);
        }
        catch { }
    }

    public static async Task UninstallAsync(IProgress<(int Progress, string Status)> progress)
    {
        await Task.Run(async () =>
        {
            progress.Report((10, "Closing running instances of Mirro..."));
            KillRunningMirrivo();
            await Task.Delay(300);

            progress.Report((30, "Removing Desktop shortcut..."));
            try
            {
                string desktopLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Mirro.lnk");
                if (File.Exists(desktopLnk)) File.Delete(desktopLnk);
            }
            catch { }

            progress.Report((50, "Removing Start Menu shortcut..."));
            try
            {
                string startMenuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Mirro");
                if (Directory.Exists(startMenuDir)) Directory.Delete(startMenuDir, recursive: true);
            }
            catch { }

            progress.Report((70, "Unpinning from Taskbar..."));
            try
            {
                string taskbarLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar\Mirro.lnk");
                if (File.Exists(taskbarLnk)) File.Delete(taskbarLnk);
            }
            catch { }

            progress.Report((85, "Removing Windows registration..."));
            UnregisterUninstaller();

            progress.Report((100, "Uninstallation completed successfully!"));
            await Task.Delay(400);

            // Self-delete install directory on exit
            try
            {
                string currentDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
                if (Directory.Exists(currentDir))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c timeout /t 1 /nobreak > nul & rmdir /s /q \"{currentDir}\"",
                        CreateNoWindow = true,
                        UseShellExecute = false
                    });
                }
            }
            catch { }
        });
    }

    public static void PerformInstallSilent()
    {
        string dest = GetDefaultInstallDir();
        var dummyProgress = new Progress<(int, string)>();
        InstallAsync(dest, true, true, true, true, dummyProgress).GetAwaiter().GetResult();
    }

    public static void PerformUninstallSilent()
    {
        var dummyProgress = new Progress<(int, string)>();
        UninstallAsync(dummyProgress).GetAwaiter().GetResult();
    }
}
