// StepMania Windows Builder.exe
//
// A small launcher: it opens scripts\gui.ps1 (the window) with the Windows PowerShell that comes with
// Windows, and closes. It does nothing else: it installs nothing, downloads nothing, writes no files or
// registry keys, and does not ask for administrator rights.
//
// Compile it yourself with scripts\launcher\build-launcher.ps1 (it uses the C# compiler of Windows).

using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("StepMania Windows Builder")]
[assembly: AssemblyProduct("StepMania Windows Builder")]
[assembly: AssemblyDescription("Opens the StepMania Windows Builder window (scripts\\gui.ps1)")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

static class Launcher
{
    const string AppName = "StepMania Windows Builder";

    // Long enough to notice that PowerShell could not open the window, short enough to be gone
    // before the builder updates itself (a running .exe cannot be replaced)
    const int StartupCheckMs = 4000;

    [STAThread]
    static int Main()
    {
        Application.EnableVisualStyles();

        string root = AppDomain.CurrentDomain.BaseDirectory;
        string gui = Path.Combine(root, "scripts", "gui.ps1");

        if (!File.Exists(gui))
        {
            return Fail("The \"scripts\" folder was not found next to this program:\n" + root + "\n\n" +
                        "If you opened it from inside the ZIP file, extract the whole ZIP to a folder first " +
                        "and open it from there. If you moved it, put it back in the builder's folder " +
                        "(to open it from another place, use Help > Create desktop shortcut).");
        }

        string powershell = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),
                                         "WindowsPowerShell", "v1.0", "powershell.exe");
        try
        {
            ProcessStartInfo info = new ProcessStartInfo(powershell);
            info.Arguments = "-NoProfile -ExecutionPolicy Bypass -STA -File \"" + gui + "\"";
            info.WorkingDirectory = root;
            info.UseShellExecute = false;
            info.CreateNoWindow = true;         // no console window: only the builder's own window

            using (Process process = Process.Start(info))
            {
                if (process.WaitForExit(StartupCheckMs) && process.ExitCode != 0)
                {
                    return Fail("The window could not be opened (PowerShell exit code " + process.ExitCode + ").\n\n" +
                                "Open cli\\open-window.bat to see the error.");
                }
            }
            return 0;
        }
        catch (Exception ex)
        {
            return Fail("Windows PowerShell could not be started:\n" + ex.Message + "\n\n" +
                        "An antivirus or a policy on this PC may be blocking it.");
        }
    }

    static int Fail(string message)
    {
        MessageBox.Show(message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return 1;
    }
}
