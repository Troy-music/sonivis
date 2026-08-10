using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Windows.Forms;
using Microsoft.Win32;

internal static class InstallerProgram
{
    private const string AppName = "Sonivis";
    private const string Publisher = "Troy Torres";
    private const string SupportEmail = "torrestroy8@gmail.com";
    private const string Website = "tune-talk.online";
    private const string Version = "1.3.0";
    private const string RegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\Sonivis";
    private const string AppExeName = "Sonivis.exe";
    private const string UninstallExeName = "Uninstall.exe";
    private const string ReadmeFileName = "README_Sonivis.txt";

    [STAThread]
    private static void Main(string[] args)
    {
        if (HasSwitch(args, "/uninstall"))
        {
            Uninstall();
            return;
        }

        if (!IsAdministrator())
        {
            RelaunchAsAdministrator(args);
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new SetupForm());
    }

    private static bool IsAdministrator()
    {
        WindowsIdentity identity = WindowsIdentity.GetCurrent();
        WindowsPrincipal principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    private static void RelaunchAsAdministrator(string[] args)
    {
        ProcessStartInfo startInfo = new ProcessStartInfo(Application.ExecutablePath);
        startInfo.Verb = "runas";
        startInfo.UseShellExecute = true;
        if (args != null && args.Length > 0)
        {
            startInfo.Arguments = string.Join(" ", args.Select(QuoteArgument).ToArray());
        }

        try
        {
            Process.Start(startInfo);
        }
        catch
        {
        }
    }

    private static string QuoteArgument(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return "\"\"";
        }

        if (value.IndexOf(' ') >= 0 || value.IndexOf('"') >= 0)
        {
            return "\"" + value.Replace("\"", "\\\"") + "\"";
        }

        return value;
    }

    private static bool HasSwitch(string[] args, string switchName)
    {
        for (int i = 0; i < args.Length; i++)
        {
            if (string.Equals(args[i], switchName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static string DefaultInstallDirectory
    {
        get
        {
            string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            return Path.Combine(programFiles, AppName);
        }
    }

    private static string StartMenuFolder
    {
        get
        {
            string startMenu = Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms);
            return Path.Combine(startMenu, AppName);
        }
    }

    private static string DesktopFolder
    {
        get
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        }
    }

    private static void Install(string installDirectory, bool createDesktopShortcut, bool launchAfterInstall, bool viewReadmeAfterInstall, IProgress<int> progress)
    {
        progress.Report(5);

        Directory.CreateDirectory(installDirectory);

        string appPath = Path.Combine(installDirectory, AppExeName);
        ExtractEmbeddedResourceToFile(AppExeName, appPath);

        progress.Report(35);

        string ffmpegPath = Path.Combine(installDirectory, "ffmpeg.exe");
        ExtractEmbeddedResourceToFile("ffmpeg.exe", ffmpegPath);

        progress.Report(45);

        string readmePath = Path.Combine(installDirectory, ReadmeFileName);
        ExtractEmbeddedResourceToFile(ReadmeFileName, readmePath);

        progress.Report(55);

        string uninstallPath = Path.Combine(installDirectory, UninstallExeName);
        File.Copy(Application.ExecutablePath, uninstallPath, true);

        progress.Report(65);

        Directory.CreateDirectory(StartMenuFolder);
        CreateShortcut(Path.Combine(StartMenuFolder, AppName + ".lnk"), appPath, string.Empty, AppName, installDirectory);
        CreateShortcut(Path.Combine(StartMenuFolder, "Uninstall " + AppName + ".lnk"), uninstallPath, "/uninstall", "Remove " + AppName, installDirectory);

        if (createDesktopShortcut)
        {
            CreateShortcut(Path.Combine(DesktopFolder, AppName + ".lnk"), appPath, string.Empty, AppName, installDirectory);
        }

        progress.Report(80);

        using (RegistryKey key = Registry.LocalMachine.CreateSubKey(RegistryPath))
        {
            if (key == null)
            {
                throw new InvalidOperationException("Unable to write uninstall registry entry.");
            }

            key.SetValue("DisplayName", AppName, RegistryValueKind.String);
            key.SetValue("DisplayVersion", Version, RegistryValueKind.String);
            key.SetValue("Publisher", Publisher, RegistryValueKind.String);
            key.SetValue("InstallLocation", installDirectory, RegistryValueKind.String);
            key.SetValue("DisplayIcon", "\"" + appPath + "\"", RegistryValueKind.String);
            key.SetValue("UninstallString", "\"" + uninstallPath + "\" /uninstall", RegistryValueKind.String);
            key.SetValue("NoModify", 1, RegistryValueKind.DWord);
            key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
        }

        progress.Report(95);

        if (launchAfterInstall)
        {
            Process.Start(appPath);
        }

        if (viewReadmeAfterInstall)
        {
            ProcessStartInfo readmeStartInfo = new ProcessStartInfo("notepad.exe", "\"" + readmePath + "\"");
            readmeStartInfo.UseShellExecute = false;
            Process.Start(readmeStartInfo);
        }

        progress.Report(100);
    }

    private static void Uninstall()
    {
        string installDirectory = ResolveInstalledDirectory();
        if (string.IsNullOrEmpty(installDirectory) || !Directory.Exists(installDirectory))
        {
            MessageBox.Show(AppName + " does not appear to be installed.", AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult result = MessageBox.Show(
            "Remove " + AppName + " from this computer?",
            "Uninstall " + AppName,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
        {
            return;
        }

        KillRunningAppInstances();
        DeleteShortcutIfExists(Path.Combine(StartMenuFolder, AppName + ".lnk"));
        DeleteShortcutIfExists(Path.Combine(StartMenuFolder, "Uninstall " + AppName + ".lnk"));
        DeleteShortcutIfExists(Path.Combine(DesktopFolder, AppName + ".lnk"));

        try
        {
            Registry.LocalMachine.DeleteSubKeyTree(RegistryPath);
        }
        catch
        {
        }

        string cleanupCommand = "/c ping 127.0.0.1 -n 3 > nul & rmdir /s /q \"" + installDirectory + "\"";
        ProcessStartInfo cleanupStartInfo = new ProcessStartInfo("cmd.exe", cleanupCommand);
        cleanupStartInfo.CreateNoWindow = true;
        cleanupStartInfo.UseShellExecute = false;
        cleanupStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
        Process.Start(cleanupStartInfo);

        MessageBox.Show(AppName + " has been uninstalled.", AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void KillRunningAppInstances()
    {
        Process[] processes = Process.GetProcessesByName("Sonivis");
        for (int i = 0; i < processes.Length; i++)
        {
            try
            {
                if (!processes[i].HasExited)
                {
                    processes[i].CloseMainWindow();
                    if (!processes[i].WaitForExit(2000))
                    {
                        processes[i].Kill();
                    }
                }
            }
            catch
            {
            }
            finally
            {
                processes[i].Dispose();
            }
        }
    }

    private static void DeleteShortcutIfExists(string shortcutPath)
    {
        try
        {
            if (File.Exists(shortcutPath))
            {
                File.Delete(shortcutPath);
            }
        }
        catch
        {
        }
    }

    private static string ResolveInstalledDirectory()
    {
        try
        {
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(RegistryPath))
            {
                if (key != null)
                {
                    object value = key.GetValue("InstallLocation");
                    if (value is string && !string.IsNullOrWhiteSpace((string)value))
                    {
                        return (string)value;
                    }
                }
            }
        }
        catch
        {
        }

        string executableDirectory = Path.GetDirectoryName(Application.ExecutablePath);
        return executableDirectory ?? string.Empty;
    }

    private static void ExtractEmbeddedResourceToFile(string fileName, string destinationPath)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        string resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(name => name.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));

        if (resourceName == null)
        {
            throw new FileNotFoundException("Embedded resource was not found: " + fileName);
        }

        using (Stream sourceStream = assembly.GetManifestResourceStream(resourceName))
        {
            if (sourceStream == null)
            {
                throw new FileNotFoundException("Embedded resource stream was not found: " + fileName);
            }

            using (FileStream targetStream = File.Create(destinationPath))
            {
                sourceStream.CopyTo(targetStream);
            }
        }
    }

    private static void CreateShortcut(string shortcutPath, string targetPath, string arguments, string description, string workingDirectory)
    {
        Type shellType = Type.GetTypeFromProgID("WScript.Shell");
        if (shellType == null)
        {
            throw new InvalidOperationException("WScript.Shell is not available.");
        }

        object shellObject = Activator.CreateInstance(shellType);
        if (shellObject == null)
        {
            throw new InvalidOperationException("Unable to create WScript.Shell.");
        }

        object shortcutObject = shellType.InvokeMember(
            "CreateShortcut",
            BindingFlags.InvokeMethod,
            null,
            shellObject,
            new object[] { shortcutPath });

        Type shortcutType = shortcutObject.GetType();
        shortcutType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcutObject, new object[] { targetPath });
        shortcutType.InvokeMember("Arguments", BindingFlags.SetProperty, null, shortcutObject, new object[] { arguments });
        shortcutType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcutObject, new object[] { description });
        shortcutType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcutObject, new object[] { workingDirectory });
        shortcutType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcutObject, null);
    }

    private sealed class SetupForm : Form
    {
        private readonly TextBox installPathTextBox;
        private readonly CheckBox desktopShortcutCheckBox;
        private readonly CheckBox launchCheckBox;
        private readonly CheckBox viewReadmeCheckBox;
        private readonly ProgressBar progressBar;
        private readonly Label statusLabel;
        private readonly Button installButton;
        private readonly Button cancelButton;

        public SetupForm()
        {
            Text = "Sonivis Setup - Created by Troy Torres";
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(620, 340);
            BackColor = Color.White;

            Label titleLabel = new Label();
            titleLabel.AutoSize = false;
            titleLabel.Location = new Point(24, 20);
            titleLabel.Size = new Size(560, 32);
            titleLabel.Font = new Font(Font.FontFamily, 16F, FontStyle.Bold);
            titleLabel.Text = "Install Sonivis";

            Label descriptionLabel = new Label();
            descriptionLabel.AutoSize = false;
            descriptionLabel.Location = new Point(24, 58);
            descriptionLabel.Size = new Size(560, 42);
            descriptionLabel.Text = "Choose where Sonivis should be installed. Created by Troy Torres. Support: torrestroy8@gmail.com. Website: tune-talk.online. Administrator permission is required.";

            Label creatorLabel = new Label();
            creatorLabel.AutoSize = true;
            creatorLabel.Location = new Point(24, 104);
            creatorLabel.Text = "Created by: Troy Torres";

            Label emailLabel = new Label();
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(24, 122);
            emailLabel.Text = "Email: torrestroy8@gmail.com";

            Label websiteLabel = new Label();
            websiteLabel.AutoSize = true;
            websiteLabel.Location = new Point(24, 140);
            websiteLabel.Text = "Website: tune-talk.online";

            Label pathLabel = new Label();
            pathLabel.AutoSize = true;
            pathLabel.Location = new Point(24, 168);
            pathLabel.Text = "Install folder";

            installPathTextBox = new TextBox();
            installPathTextBox.Location = new Point(24, 190);
            installPathTextBox.Size = new Size(470, 23);
            installPathTextBox.Text = DefaultInstallDirectory;

            Button browseButton = new Button();
            browseButton.Location = new Point(505, 188);
            browseButton.Size = new Size(80, 27);
            browseButton.Text = "Browse";
            browseButton.Click += BrowseButton_Click;

            desktopShortcutCheckBox = new CheckBox();
            desktopShortcutCheckBox.Location = new Point(24, 232);
            desktopShortcutCheckBox.Size = new Size(300, 24);
            desktopShortcutCheckBox.Text = "Create a desktop shortcut";
            desktopShortcutCheckBox.Checked = true;

            launchCheckBox = new CheckBox();
            launchCheckBox.Location = new Point(24, 258);
            launchCheckBox.Size = new Size(300, 24);
            launchCheckBox.Text = "Launch Sonivis after install";
            launchCheckBox.Checked = true;

            viewReadmeCheckBox = new CheckBox();
            viewReadmeCheckBox.Location = new Point(24, 284);
            viewReadmeCheckBox.Size = new Size(300, 24);
            viewReadmeCheckBox.Text = "View documentation after install";
            viewReadmeCheckBox.Checked = true;

            progressBar = new ProgressBar();
            progressBar.Location = new Point(24, 312);
            progressBar.Size = new Size(561, 20);

            statusLabel = new Label();
            statusLabel.AutoSize = false;
            statusLabel.Location = new Point(24, 338);
            statusLabel.Size = new Size(561, 20);
            statusLabel.Text = "Ready to install.";

            installButton = new Button();
            installButton.Location = new Point(430, 362);
            installButton.Size = new Size(75, 28);
            installButton.Text = "Install";
            installButton.Click += InstallButton_Click;

            cancelButton = new Button();
            cancelButton.Location = new Point(510, 362);
            cancelButton.Size = new Size(75, 28);
            cancelButton.Text = "Cancel";
            cancelButton.Click += delegate { Close(); };

            Controls.Add(titleLabel);
            Controls.Add(descriptionLabel);
            Controls.Add(creatorLabel);
            Controls.Add(emailLabel);
            Controls.Add(websiteLabel);
            Controls.Add(pathLabel);
            Controls.Add(installPathTextBox);
            Controls.Add(browseButton);
            Controls.Add(desktopShortcutCheckBox);
            Controls.Add(launchCheckBox);
            Controls.Add(viewReadmeCheckBox);
            Controls.Add(progressBar);
            Controls.Add(statusLabel);
            Controls.Add(installButton);
            Controls.Add(cancelButton);
        }

        private void BrowseButton_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Choose the Sonivis installation folder.";
                folderDialog.SelectedPath = installPathTextBox.Text;

                if (folderDialog.ShowDialog(this) == DialogResult.OK)
                {
                    installPathTextBox.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void InstallButton_Click(object sender, EventArgs e)
        {
            string installDirectory = installPathTextBox.Text.Trim();
            if (string.IsNullOrEmpty(installDirectory))
            {
                MessageBox.Show(this, "Please choose an install folder.", AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SetBusyState(true);
                statusLabel.Text = "Installing...";
                progressBar.Value = 0;

                Install(installDirectory, desktopShortcutCheckBox.Checked, launchCheckBox.Checked, viewReadmeCheckBox.Checked, new Progress<int>(UpdateProgress));

                statusLabel.Text = "Installation complete.";
                MessageBox.Show(this, "Sonivis was installed successfully.", AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Installation failed.";
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private void UpdateProgress(int value)
        {
            if (value < progressBar.Minimum)
            {
                value = progressBar.Minimum;
            }

            if (value > progressBar.Maximum)
            {
                value = progressBar.Maximum;
            }

            progressBar.Value = value;
            Application.DoEvents();
        }

        private void SetBusyState(bool busy)
        {
            installButton.Enabled = !busy;
            cancelButton.Enabled = !busy;
            installPathTextBox.Enabled = !busy;
            desktopShortcutCheckBox.Enabled = !busy;
            launchCheckBox.Enabled = !busy;
            viewReadmeCheckBox.Enabled = !busy;
        }
    }
}
