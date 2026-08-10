using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private readonly TextBox audioPathTextBox;
    private readonly TextBox imagePathTextBox;
    private readonly TextBox outputPathTextBox;
    private readonly TextBox customTextTextBox;
    private readonly RadioButton imageOnlyRadioButton;
    private readonly RadioButton imageTextRadioButton;
    private readonly RadioButton textOnlyRadioButton;
    private readonly RadioButton filenameRadioButton;
    private readonly RadioButton labelRadioButton;
    private readonly RadioButton customRadioButton;
    private readonly GroupBox textGroupBox;
    private readonly GroupBox timingGroupBox;
    private readonly TextBox startTimeTextBox;
    private readonly TextBox endTimeTextBox;
    private readonly Button renderButton;
    private readonly Label updateStatusLabel;
    private readonly Button checkUpdatesButton;

    public MainForm()
    {
        Text = "Sonivis - Created by Troy Torres";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(920, 670);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        BackColor = Color.White;

        MenuStrip menuStrip = new MenuStrip();
        ToolStripMenuItem fileMenu = new ToolStripMenuItem("&File");
        ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("E&xit", null, (s, e) => Close());
        fileMenu.DropDownItems.Add(exitMenuItem);

        ToolStripMenuItem helpMenu = new ToolStripMenuItem("&Help");
        ToolStripMenuItem checkUpdateMenuItem = new ToolStripMenuItem("&Check for Updates...", null, (s, e) => PerformUpdateCheck(false));
        ToolStripMenuItem aboutMenuItem = new ToolStripMenuItem("&About Sonivis", null, (s, e) => ShowAboutDialog());
        helpMenu.DropDownItems.Add(checkUpdateMenuItem);
        helpMenu.DropDownItems.Add(new ToolStripSeparator());
        helpMenu.DropDownItems.Add(aboutMenuItem);

        menuStrip.Items.Add(fileMenu);
        menuStrip.Items.Add(helpMenu);
        MainMenuStrip = menuStrip;
        Controls.Add(menuStrip);

        Label headerLabel = new Label();
        headerLabel.Text = "Sonivis Audio to Video Converter";
        headerLabel.Font = new Font(Font.FontFamily, 18F, FontStyle.Bold);
        headerLabel.AutoSize = true;
        headerLabel.Location = new Point(18, 36);

        Label subHeaderLabel = new Label();
        subHeaderLabel.Text = "Accessible Windows GUI for creating videos from audio, images, and captions.";
        subHeaderLabel.AutoSize = true;
        subHeaderLabel.Location = new Point(20, 72);

        Label developerLabel = new Label();
        developerLabel.Text = "Developer: Troy Torres";
        developerLabel.AutoSize = true;
        developerLabel.Location = new Point(20, 90);

        Label websiteLabel = new Label();
        websiteLabel.Text = "Website: tune-talk.online";
        websiteLabel.AutoSize = true;
        websiteLabel.Location = new Point(200, 90);

        Label emailLabel = new Label();
        emailLabel.Text = "Email: torrestroy8@gmail.com";
        emailLabel.AutoSize = true;
        emailLabel.Location = new Point(420, 90);

        GroupBox inputGroupBox = new GroupBox();
        inputGroupBox.Text = "Inputs";
        inputGroupBox.Location = new Point(18, 110);
        inputGroupBox.Size = new Size(860, 168);

        Label audioLabel = new Label();
        audioLabel.Text = "Audio file";
        audioLabel.AutoSize = true;
        audioLabel.Location = new Point(16, 32);

        audioPathTextBox = CreateTextBox(16, 52, 700);
        audioPathTextBox.AccessibleName = "Audio file path";
        audioPathTextBox.AccessibleDescription = "Path to the source audio file.";

        Button browseAudioButton = CreateButton("Browse", 726, 50, 96);
        browseAudioButton.AccessibleName = "Browse for audio file";
        browseAudioButton.Click += BrowseAudioButton_Click;

        Label imageLabel = new Label();
        imageLabel.Text = "Image file";
        imageLabel.AutoSize = true;
        imageLabel.Location = new Point(16, 84);

        imagePathTextBox = CreateTextBox(16, 104, 700);
        imagePathTextBox.AccessibleName = "Image file path";
        imagePathTextBox.AccessibleDescription = "Optional image used as the video background.";

        Button browseImageButton = CreateButton("Browse", 726, 102, 96);
        browseImageButton.AccessibleName = "Browse for image file";
        browseImageButton.Click += BrowseImageButton_Click;

        Label outputLabel = new Label();
        outputLabel.Text = "Output folder";
        outputLabel.AutoSize = true;
        outputLabel.Location = new Point(16, 136);

        outputPathTextBox = CreateTextBox(16, 156, 700);
        outputPathTextBox.AccessibleName = "Output folder path";
        outputPathTextBox.AccessibleDescription = "Folder where the generated MP4 will be saved.";

        Button browseOutputButton = CreateButton("Browse", 726, 154, 96);
        browseOutputButton.AccessibleName = "Browse for output folder";
        browseOutputButton.Click += BrowseOutputButton_Click;

        inputGroupBox.Controls.Add(audioLabel);
        inputGroupBox.Controls.Add(audioPathTextBox);
        inputGroupBox.Controls.Add(browseAudioButton);
        inputGroupBox.Controls.Add(imageLabel);
        inputGroupBox.Controls.Add(imagePathTextBox);
        inputGroupBox.Controls.Add(browseImageButton);
        inputGroupBox.Controls.Add(outputLabel);
        inputGroupBox.Controls.Add(outputPathTextBox);
        inputGroupBox.Controls.Add(browseOutputButton);

        GroupBox modeGroupBox = new GroupBox();
        modeGroupBox.Text = "Video mode";
        modeGroupBox.Location = new Point(18, 290);
        modeGroupBox.Size = new Size(430, 128);

        imageOnlyRadioButton = new RadioButton();
        imageOnlyRadioButton.Text = "Image only";
        imageOnlyRadioButton.Location = new Point(16, 30);
        imageOnlyRadioButton.AutoSize = true;
        imageOnlyRadioButton.Checked = true;
        imageOnlyRadioButton.CheckedChanged += ModeRadioButton_CheckedChanged;

        imageTextRadioButton = new RadioButton();
        imageTextRadioButton.Text = "Image with text intro";
        imageTextRadioButton.Location = new Point(16, 58);
        imageTextRadioButton.AutoSize = true;
        imageTextRadioButton.CheckedChanged += ModeRadioButton_CheckedChanged;

        textOnlyRadioButton = new RadioButton();
        textOnlyRadioButton.Text = "Text only";
        textOnlyRadioButton.Location = new Point(16, 86);
        textOnlyRadioButton.AutoSize = true;
        textOnlyRadioButton.CheckedChanged += ModeRadioButton_CheckedChanged;

        modeGroupBox.Controls.Add(imageOnlyRadioButton);
        modeGroupBox.Controls.Add(imageTextRadioButton);
        modeGroupBox.Controls.Add(textOnlyRadioButton);

        textGroupBox = new GroupBox();
        textGroupBox.Text = "Caption settings";
        textGroupBox.Location = new Point(468, 290);
        textGroupBox.Size = new Size(410, 128);

        filenameRadioButton = new RadioButton();
        filenameRadioButton.Text = "Audio filename";
        filenameRadioButton.Location = new Point(16, 30);
        filenameRadioButton.AutoSize = true;
        filenameRadioButton.Checked = true;

        labelRadioButton = new RadioButton();
        labelRadioButton.Text = "Filename with label";
        labelRadioButton.Location = new Point(16, 58);
        labelRadioButton.AutoSize = true;

        customRadioButton = new RadioButton();
        customRadioButton.Text = "Custom text";
        customRadioButton.Location = new Point(16, 86);
        customRadioButton.AutoSize = true;
        customRadioButton.CheckedChanged += CustomRadioButton_CheckedChanged;

        customTextTextBox = CreateTextBox(168, 82, 222);
        customTextTextBox.Enabled = false;
        customTextTextBox.AccessibleName = "Custom caption text";
        customTextTextBox.AccessibleDescription = "Custom text used as the overlay caption.";

        textGroupBox.Controls.Add(filenameRadioButton);
        textGroupBox.Controls.Add(labelRadioButton);
        textGroupBox.Controls.Add(customRadioButton);
        textGroupBox.Controls.Add(customTextTextBox);

        timingGroupBox = new GroupBox();
        timingGroupBox.Text = "Caption timing";
        timingGroupBox.Location = new Point(18, 432);
        timingGroupBox.Size = new Size(430, 104);

        Label startLabel = new Label();
        startLabel.Text = "Start seconds";
        startLabel.AutoSize = true;
        startLabel.Location = new Point(16, 34);

        startTimeTextBox = CreateTextBox(16, 54, 120);
        startTimeTextBox.Text = "0";
        startTimeTextBox.AccessibleName = "Caption start time";
        startTimeTextBox.AccessibleDescription = "Time in seconds when the caption starts showing.";

        Label endLabel = new Label();
        endLabel.Text = "End seconds";
        endLabel.AutoSize = true;
        endLabel.Location = new Point(160, 34);

        endTimeTextBox = CreateTextBox(160, 54, 120);
        endTimeTextBox.Text = "5";
        endTimeTextBox.AccessibleName = "Caption end time";
        endTimeTextBox.AccessibleDescription = "Time in seconds when the caption stops showing.";

        timingGroupBox.Controls.Add(startLabel);
        timingGroupBox.Controls.Add(startTimeTextBox);
        timingGroupBox.Controls.Add(endLabel);
        timingGroupBox.Controls.Add(endTimeTextBox);

        GroupBox actionsGroupBox = new GroupBox();
        actionsGroupBox.Text = "Actions";
        actionsGroupBox.Location = new Point(468, 432);
        actionsGroupBox.Size = new Size(410, 104);

        Button autoFillButton = CreateButton("Auto-fill from folder", 16, 34, 160);
        autoFillButton.AccessibleName = "Auto fill from selected folder";
        autoFillButton.Click += AutoFillButton_Click;

        renderButton = CreateButton("Render video", 184, 34, 100);
        renderButton.AccessibleName = "Render video";
        renderButton.Click += RenderButton_Click;

        Button openOutputButton = CreateButton("Open output", 292, 34, 96);
        openOutputButton.AccessibleName = "Open output folder";
        openOutputButton.Click += OpenOutputButton_Click;

        actionsGroupBox.Controls.Add(autoFillButton);
        actionsGroupBox.Controls.Add(renderButton);
        actionsGroupBox.Controls.Add(openOutputButton);

        GroupBox updaterGroupBox = new GroupBox();
        updaterGroupBox.Text = "Auto-Updater System";
        updaterGroupBox.Location = new Point(18, 546);
        updaterGroupBox.Size = new Size(860, 60);

        string verStr = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
        updateStatusLabel = new Label();
        updateStatusLabel.Text = "Version " + verStr + " | Status: Ready";
        updateStatusLabel.Location = new Point(16, 26);
        updateStatusLabel.AutoSize = true;

        checkUpdatesButton = CreateButton("Check for Updates", 700, 20, 140);
        checkUpdatesButton.Click += (s, e) => PerformUpdateCheck(false);

        updaterGroupBox.Controls.Add(updateStatusLabel);
        updaterGroupBox.Controls.Add(checkUpdatesButton);

        Controls.Add(headerLabel);
        Controls.Add(subHeaderLabel);
        Controls.Add(developerLabel);
        Controls.Add(emailLabel);
        Controls.Add(websiteLabel);
        Controls.Add(inputGroupBox);
        Controls.Add(modeGroupBox);
        Controls.Add(textGroupBox);
        Controls.Add(timingGroupBox);
        Controls.Add(actionsGroupBox);
        Controls.Add(updaterGroupBox);

        AcceptButton = renderButton;
        Shown += MainForm_Shown;
        UpdateTimingVisibility();
    }

    private static TextBox CreateTextBox(int left, int top, int width)
    {
        TextBox textBox = new TextBox();
        textBox.Location = new Point(left, top);
        textBox.Size = new Size(width, 23);
        return textBox;
    }

    private static Button CreateButton(string text, int left, int top, int width)
    {
        Button button = new Button();
        button.Text = text;
        button.Location = new Point(left, top);
        button.Size = new Size(width, 27);
        return button;
    }

    private void MainForm_Shown(object sender, EventArgs e)
    {
        string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        outputPathTextBox.Text = documents;
        PerformUpdateCheck(true);
    }

    private void PerformUpdateCheck(bool silent)
    {
        string currentVer = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
        string updateUrl = UpdateChecker.LoadUpdateUrl();
        updateStatusLabel.Text = "Version " + currentVer + " | Checking for updates...";

        UpdateChecker.CheckForUpdateAsync(updateUrl, (info, ex) =>
        {
            if (IsDisposed || !IsHandleCreated) return;

            Invoke(new Action(() =>
            {
                if (ex != null)
                {
                    updateStatusLabel.Text = "Version " + currentVer + " | Update status: Ready";
                    if (!silent)
                    {
                        MessageBox.Show(this, "Could not connect to update server:\n" + ex.Message, "Update Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }

                if (info != null && UpdateChecker.IsNewerVersion(currentVer, info.Version))
                {
                    updateStatusLabel.Text = "Version " + currentVer + " | New update available: v" + info.Version;
                    using (UpdateAvailableDialog dlg = new UpdateAvailableDialog(info, currentVer))
                    {
                        dlg.ShowDialog(this);
                    }
                }
                else
                {
                    updateStatusLabel.Text = "Version " + currentVer + " | You are up to date";
                    if (!silent)
                    {
                        MessageBox.Show(this, "Sonivis is up to date! (v" + currentVer + ")", "No Updates Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }));
        });
    }



    private void ShowAboutDialog()
    {
        string version = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
        MessageBox.Show(this,
            "Sonivis Audio to Video Converter v" + version + "\n\n" +
            "Developer: Troy Torres\n" +
            "Website: tune-talk.online\n" +
            "Email: torrestroy8@gmail.com\n\n" +
            "Built-in Auto-Updater & VPS Deployment workflow enabled.",
            "About Sonivis", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BrowseAudioButton_Click(object sender, EventArgs e)
    {
        using (OpenFileDialog openFileDialog = new OpenFileDialog())
        {
            openFileDialog.Title = "Choose audio file";
            openFileDialog.Filter = "Audio files|*.mp3;*.wav;*.m4a;*.flac;*.aac;*.ogg|All files|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                audioPathTextBox.Text = openFileDialog.FileName;
                if (string.IsNullOrEmpty(outputPathTextBox.Text))
                {
                    outputPathTextBox.Text = Path.GetDirectoryName(openFileDialog.FileName);
                }
                AutoFillFieldsFromAudio();
            }
        }
    }

    private void BrowseImageButton_Click(object sender, EventArgs e)
    {
        using (OpenFileDialog openFileDialog = new OpenFileDialog())
        {
            openFileDialog.Title = "Choose image file";
            openFileDialog.Filter = "Image files|*.jpg;*.jpeg;*.png;*.webp|All files|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                imagePathTextBox.Text = openFileDialog.FileName;
            }
        }
    }

    private void BrowseOutputButton_Click(object sender, EventArgs e)
    {
        using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
        {
            folderBrowserDialog.Description = "Choose an output folder";
            folderBrowserDialog.SelectedPath = string.IsNullOrWhiteSpace(outputPathTextBox.Text) ? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) : outputPathTextBox.Text;
            if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK)
            {
                outputPathTextBox.Text = folderBrowserDialog.SelectedPath;
            }
        }
    }

    private void AutoFillButton_Click(object sender, EventArgs e)
    {
        AutoFillFieldsFromAudio();
    }

    private void AutoFillFieldsFromAudio()
    {
        if (string.IsNullOrWhiteSpace(audioPathTextBox.Text) || !File.Exists(audioPathTextBox.Text))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(outputPathTextBox.Text))
        {
            outputPathTextBox.Text = Path.GetDirectoryName(audioPathTextBox.Text);
        }

        if (string.IsNullOrWhiteSpace(imagePathTextBox.Text))
        {
            string folder = Path.GetDirectoryName(audioPathTextBox.Text);
            if (!string.IsNullOrEmpty(folder))
            {
                string[] candidates = Directory.GetFiles(folder, "*.jpg")
                    .Concat(Directory.GetFiles(folder, "*.jpeg"))
                    .Concat(Directory.GetFiles(folder, "*.png"))
                    .Concat(Directory.GetFiles(folder, "*.webp"))
                    .ToArray();

                if (candidates.Length > 0)
                {
                    imagePathTextBox.Text = candidates[0];
                }
            }
        }
    }

    private void CustomRadioButton_CheckedChanged(object sender, EventArgs e)
    {
        customTextTextBox.Enabled = customRadioButton.Checked;
        if (customRadioButton.Checked)
        {
            customTextTextBox.Focus();
        }
    }

    private void ModeRadioButton_CheckedChanged(object sender, EventArgs e)
    {
        UpdateTimingVisibility();
    }

    private void OpenOutputButton_Click(object sender, EventArgs e)
    {
        string folder = outputPathTextBox.Text;
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            MessageBox.Show(this, "Choose a valid output folder first.", "Sonivis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Process.Start(folder);
    }

    private void RenderButton_Click(object sender, EventArgs e)
    {
        string audioPath = audioPathTextBox.Text.Trim();
        if (!File.Exists(audioPath))
        {
            MessageBox.Show(this, "Choose a valid audio file.", "Sonivis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string outputFolder = outputPathTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(outputFolder))
        {
            MessageBox.Show(this, "Choose an output folder.", "Sonivis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        bool needsImage = imageOnlyRadioButton.Checked || imageTextRadioButton.Checked;
        if (needsImage && !File.Exists(imagePathTextBox.Text.Trim()))
        {
            MessageBox.Show(this, "Choose a valid image file for the selected mode.", "Sonivis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (imageTextRadioButton.Checked)
        {
            double startSeconds;
            double endSeconds;
            if (!double.TryParse(startTimeTextBox.Text.Trim(), out startSeconds) ||
                !double.TryParse(endTimeTextBox.Text.Trim(), out endSeconds))
            {
                MessageBox.Show(this, "Start and end times must be numbers.", "Sonivis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (endSeconds <= startSeconds)
            {
                MessageBox.Show(this, "End time must be greater than start time.", "Sonivis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        string outputPath = GetDefaultOutputPath(audioPath, outputFolder);
        if (File.Exists(outputPath))
        {
            DialogResult overwrite = MessageBox.Show(this, "The output file already exists. Replace it?", "Sonivis", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (overwrite != DialogResult.Yes)
            {
                return;
            }
        }

        RenderState renderState = new RenderState();
        renderState.AudioPath = audioPath;
        renderState.ImagePath = imagePathTextBox.Text.Trim();
        renderState.OutputPath = outputPath;
        renderState.Mode = imageOnlyRadioButton.Checked ? RenderMode.ImageOnly : imageTextRadioButton.Checked ? RenderMode.ImageText : RenderMode.TextOnly;
        renderState.CaptionMode = filenameRadioButton.Checked ? CaptionMode.Filename : labelRadioButton.Checked ? CaptionMode.Label : CaptionMode.Custom;
        renderState.CustomCaption = customTextTextBox.Text;
        renderState.StartSeconds = ParseDoubleOrZero(startTimeTextBox.Text);
        renderState.EndSeconds = ParseDoubleOrZero(endTimeTextBox.Text);

        RenderProgressForm renderProgressForm = new RenderProgressForm();
        renderProgressForm.AppendLog("Preparing to render.");
        renderProgressForm.AppendLog("Output file: " + outputPath);
        renderProgressForm.Show(this);
        renderProgressForm.BringToFront();

        SetUiEnabled(false);

        BackgroundWorker worker = new BackgroundWorker();
        worker.DoWork += delegate
        {
            string errorMessage;
            if (!VideoRenderer.Render(renderState, new Progress<int>(renderProgressForm.UpdateProgress), new Progress<string>(renderProgressForm.AppendLog), out errorMessage))
            {
                throw new InvalidOperationException(errorMessage);
            }
        };

        worker.RunWorkerCompleted += delegate(object completedSender, RunWorkerCompletedEventArgs completedEventArgs)
        {
            SetUiEnabled(true);
            if (!renderProgressForm.IsDisposed)
            {
                renderProgressForm.Close();
            }

            if (completedEventArgs.Error != null)
            {
                MessageBox.Show(this, completedEventArgs.Error.Message, "Sonivis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(this, "Video created successfully.\nClick OK to continue.", "Sonivis", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        worker.RunWorkerAsync();
    }

    private static double ParseDoubleOrZero(string value)
    {
        double result;
        if (double.TryParse(value, out result))
        {
            return result;
        }

        return 0;
    }

    private static string GetDefaultOutputPath(string audioPath, string outputFolder)
    {
        string baseName = Path.GetFileNameWithoutExtension(audioPath);
        return Path.Combine(outputFolder, baseName + "_video.mp4");
    }

    private void SetUiEnabled(bool enabled)
    {
        audioPathTextBox.Enabled = enabled;
        imagePathTextBox.Enabled = enabled;
        outputPathTextBox.Enabled = enabled;
        customTextTextBox.Enabled = enabled && customRadioButton.Checked;
        imageOnlyRadioButton.Enabled = enabled;
        imageTextRadioButton.Enabled = enabled;
        textOnlyRadioButton.Enabled = enabled;
        filenameRadioButton.Enabled = enabled;
        labelRadioButton.Enabled = enabled;
        customRadioButton.Enabled = enabled;
        startTimeTextBox.Enabled = enabled;
        endTimeTextBox.Enabled = enabled;
        renderButton.Enabled = enabled;
    }

    private void UpdateTimingVisibility()
    {
        bool showTextSettings = imageTextRadioButton.Checked || textOnlyRadioButton.Checked;
        bool showTiming = imageTextRadioButton.Checked;
        textGroupBox.Visible = showTextSettings;
        timingGroupBox.Visible = showTiming;

        if (!showTiming)
        {
            startTimeTextBox.Text = "0";
            endTimeTextBox.Text = "5";
        }
    }
}

internal sealed class RenderProgressForm : Form
{
    private readonly TextBox logTextBox;
    private readonly ProgressBar progressBar;

    public RenderProgressForm()
    {
        Text = "Sonivis Render Progress";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(700, 360);
        Size = new Size(760, 460);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ControlBox = false;
        ShowInTaskbar = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

        logTextBox = new TextBox();
        logTextBox.Multiline = true;
        logTextBox.ReadOnly = true;
        logTextBox.ScrollBars = ScrollBars.Vertical;
        logTextBox.WordWrap = false;
        logTextBox.Location = new Point(16, 16);
        logTextBox.Size = new Size(716, 350);
        logTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        logTextBox.AccessibleName = "Render log";
        logTextBox.AccessibleDescription = "Read-only render progress log.";

        progressBar = new ProgressBar();
        progressBar.Location = new Point(16, 378);
        progressBar.Size = new Size(716, 24);
        progressBar.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        progressBar.Minimum = 0;
        progressBar.Maximum = 100;
        progressBar.Value = 0;
        progressBar.AccessibleName = "Render progress";
        progressBar.AccessibleDescription = "Shows render progress from zero to one hundred percent.";

        Controls.Add(logTextBox);
        Controls.Add(progressBar);
    }

    public void AppendLog(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action<string>(AppendLog), message);
            return;
        }

        if (logTextBox.TextLength > 0)
        {
            logTextBox.AppendText(Environment.NewLine);
        }

        logTextBox.AppendText(message);
        logTextBox.SelectionStart = logTextBox.TextLength;
        logTextBox.ScrollToCaret();
    }

    public void UpdateProgress(int value)
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action<int>(UpdateProgress), value);
            return;
        }

        if (value < progressBar.Minimum)
        {
            value = progressBar.Minimum;
        }

        if (value > progressBar.Maximum)
        {
            value = progressBar.Maximum;
        }

        progressBar.Value = value;
        progressBar.AccessibleDescription = "Render progress " + value + " percent.";
    }
}

internal enum RenderMode
{
    ImageOnly,
    ImageText,
    TextOnly
}

internal enum CaptionMode
{
    Filename,
    Label,
    Custom
}

internal sealed class RenderState
{
    public string AudioPath { get; set; }
    public string ImagePath { get; set; }
    public string OutputPath { get; set; }
    public RenderMode Mode { get; set; }
    public CaptionMode CaptionMode { get; set; }
    public string CustomCaption { get; set; }
    public double StartSeconds { get; set; }
    public double EndSeconds { get; set; }
}

internal static class VideoRenderer
{
    private const int VideoWidth = 1920;
    private const int VideoHeight = 1080;

    public static bool Render(RenderState state, IProgress<int> progress, IProgress<string> log, out string errorMessage)
    {
        errorMessage = string.Empty;
        string tempRoot = Path.Combine(Path.GetTempPath(), "Sonivis-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        if (log != null)
        {
            log.Report("Starting render.");
        }

        if (progress != null)
        {
            progress.Report(5);
        }

        string ffmpegPath = FindFfmpeg();
        if (string.IsNullOrEmpty(ffmpegPath))
        {
            errorMessage = "FFmpeg was not found. Place ffmpeg.exe beside Sonivis.exe or install FFmpeg in PATH.";
            if (log != null)
            {
                log.Report(errorMessage);
            }
            return false;
        }

        string fontPath = FindFontPath();
        if (string.IsNullOrEmpty(fontPath))
        {
            errorMessage = "A Windows font file could not be found. Please verify that standard Windows fonts are installed.";
            if (log != null)
            {
                log.Report(errorMessage);
            }
            return false;
        }

        string captionPath = null;
        try
        {
            if (state.Mode != RenderMode.ImageOnly)
            {
                captionPath = Path.Combine(tempRoot, "caption.txt");
                File.WriteAllText(captionPath, GetCaptionText(state), new UTF8Encoding(false));
            }

            if (log != null)
            {
                log.Report("Preparing FFmpeg command.");
            }

            if (progress != null)
            {
                progress.Report(20);
            }

            string filter = BuildFilter(state, captionPath, fontPath);
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = ffmpegPath;
            startInfo.Arguments = BuildArguments(state, filter);
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;
            startInfo.RedirectStandardError = true;
            startInfo.RedirectStandardOutput = true;

            using (Process process = new Process())
            {
                process.StartInfo = startInfo;
                StringBuilder standardError = new StringBuilder();
                StringBuilder standardOutput = new StringBuilder();
                process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs args)
                {
                    if (!string.IsNullOrWhiteSpace(args.Data))
                    {
                        standardOutput.AppendLine(args.Data);
                        if (log != null)
                        {
                            log.Report(args.Data);
                        }
                    }
                };
                process.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs args)
                {
                    if (!string.IsNullOrWhiteSpace(args.Data))
                    {
                        standardError.AppendLine(args.Data);
                        if (log != null)
                        {
                            log.Report(args.Data);
                        }
                    }
                };

                if (!process.Start())
                {
                    errorMessage = "FFmpeg could not be started.";
                    return false;
                }

                if (progress != null)
                {
                    progress.Report(40);
                }

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    string details = standardError.ToString().Trim();
                    if (string.IsNullOrWhiteSpace(details))
                    {
                        details = standardOutput.ToString().Trim();
                    }

                    if (log != null && !string.IsNullOrWhiteSpace(details))
                    {
                        log.Report(details);
                    }

                    errorMessage = "FFmpeg exited with code " + process.ExitCode + "." + (string.IsNullOrWhiteSpace(details) ? string.Empty : " " + details);
                    if (log != null)
                    {
                        log.Report(errorMessage);
                    }
                    return false;
                }

                if (progress != null)
                {
                    progress.Report(95);
                }
            }
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            if (log != null)
            {
                log.Report(errorMessage);
            }
            return false;
        }
        finally
        {
            try
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, true);
                }
            }
            catch
            {
            }
        }

        if (progress != null)
        {
            progress.Report(100);
        }

        if (log != null)
        {
            log.Report("Render complete.");
        }

        return true;
    }

    private static string GetCaptionText(RenderState state)
    {
        string baseName = Path.GetFileNameWithoutExtension(state.AudioPath);
        if (state.CaptionMode == CaptionMode.Label)
        {
            return baseName + " - Official Audio";
        }

        if (state.CaptionMode == CaptionMode.Custom && !string.IsNullOrWhiteSpace(state.CustomCaption))
        {
            return state.CustomCaption;
        }

        return baseName;
    }

    private static string BuildArguments(RenderState state, string filter)
    {
        StringBuilder builder = new StringBuilder();
        builder.Append("-hide_banner -y ");

        if (state.Mode == RenderMode.ImageOnly || state.Mode == RenderMode.ImageText)
        {
            builder.Append("-loop 1 -framerate 30 ");
            builder.Append("-i ");
            builder.Append(Quote(state.ImagePath));
            builder.Append(" -i ");
            builder.Append(Quote(state.AudioPath));
        }
        else
        {
            builder.Append("-f lavfi -i color=c=black:s=1920x1080:r=30 ");
            builder.Append("-i ");
            builder.Append(Quote(state.AudioPath));
        }

        builder.Append(" -vf ");
        builder.Append(Quote(filter));
        builder.Append(" -c:v libx264 -c:a aac -b:a 192k -pix_fmt yuv420p -movflags +faststart -shortest ");
        builder.Append(Quote(state.OutputPath));
        return builder.ToString();
    }

    private static string BuildFilter(RenderState state, string captionPath, string fontPath)
    {
        string scalePad = "scale=1920:1080:force_original_aspect_ratio=decrease,pad=1920:1080:(ow-iw)/2:(oh-ih)/2:color=black";

        if (state.Mode == RenderMode.ImageOnly)
        {
            return scalePad;
        }

        string caption = GetCaptionFilter(state, captionPath, fontPath, state.Mode == RenderMode.ImageText);
        if (state.Mode == RenderMode.ImageText)
        {
            return scalePad + ",drawbox=x=0:y=0:w=iw:h=ih:color=black@0.55:t=fill:enable='between(t,0," + state.EndSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")'," + caption;
        }

        return caption;
    }

    private static string GetCaptionFilter(RenderState state, string captionPath, string fontPath, bool timed)
    {
        string captionText = "textfile='" + QuoteForFilter(captionPath) + "'";
        string fontText = "fontfile='" + QuoteForFilter(fontPath) + "'";
        string timing = string.Empty;
        if (timed)
        {
            double start = state.StartSeconds;
            double end = state.EndSeconds;
            timing = ":enable='between(t," + start.ToString(System.Globalization.CultureInfo.InvariantCulture) + "," + end.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")'";
        }

        return "drawtext=" + fontText + ":" + captionText + ":fontcolor=white:fontsize=64:line_spacing=12:box=0:x=(w-text_w)/2:y=(h-text_h)/2" + timing;
    }

    private static string FindFfmpeg()
    {
        string local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
        if (File.Exists(local))
        {
            return local;
        }

        string path = Environment.GetEnvironmentVariable("PATH");
        if (!string.IsNullOrWhiteSpace(path))
        {
            string[] parts = path.Split(Path.PathSeparator);
            for (int i = 0; i < parts.Length; i++)
            {
                string candidate = Path.Combine(parts[i], "ffmpeg.exe");
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    private static string FindFontPath()
    {
        string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        string[] fonts = new string[]
        {
            Path.Combine(windows, "Fonts", "arial.ttf"),
            Path.Combine(windows, "Fonts", "segoeui.ttf"),
            Path.Combine(windows, "Fonts", "tahoma.ttf")
        };

        for (int i = 0; i < fonts.Length; i++)
        {
            if (File.Exists(fonts[i]))
            {
                return fonts[i];
            }
        }

        return null;
    }

    private static string Quote(string value)
    {
        return "\"" + value.Replace("\"", "\\\"") + "\"";
    }

    private static string QuoteForFilter(string value)
    {
        return value.Replace("\\", "/").Replace(":", "\\:").Replace("'", "\\'");
    }
}

internal class UpdateInfo
{
    public string Version { get; set; }
    public string ReleaseDate { get; set; }
    public string Changelog { get; set; }
    public string DownloadUrl { get; set; }
    public string PortableUrl { get; set; }
    public bool Mandatory { get; set; }
}

internal static class UpdateChecker
{
    public static string GetSettingsFilePath()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string dir = Path.Combine(appData, "Sonivis");
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        return Path.Combine(dir, "settings.json");
    }

    public static string NormalizeUpdateUrl(string rawUrl)
    {
        if (string.IsNullOrWhiteSpace(rawUrl)) return "https://tune-talk.online/sonivis/update.json";
        string url = rawUrl.Trim();
        if (!url.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            url = url.TrimEnd('/') + "/update.json";
        }
        return url;
    }

    public static string LoadUpdateUrl()
    {
        try
        {
            string path = GetSettingsFilePath();
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                string url = ExtractJsonValue(json, "updateUrl");
                if (!string.IsNullOrWhiteSpace(url))
                {
                    return NormalizeUpdateUrl(url);
                }
            }
        }
        catch { }

        return "https://tune-talk.online/sonivis/update.json";
    }

    public static void SaveUpdateUrl(string url)
    {
        try
        {
            string normalized = NormalizeUpdateUrl(url);
            string path = GetSettingsFilePath();
            string json = "{\n  \"updateUrl\": \"" + normalized.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"\n}";
            File.WriteAllText(path, json, Encoding.UTF8);
        }
        catch { }
    }

    public static void CheckForUpdateAsync(string manifestUrl, Action<UpdateInfo, Exception> callback)
    {
        ThreadPool.QueueUserWorkItem(_ =>
        {
            try
            {
                string targetUrl = NormalizeUpdateUrl(manifestUrl);
                string cacheBustedUrl = targetUrl + (targetUrl.Contains("?") ? "&" : "?") + "t=" + DateTime.UtcNow.Ticks;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls12;
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(cacheBustedUrl);
                request.CachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
                request.Headers[HttpRequestHeader.CacheControl] = "no-cache";
                request.Headers[HttpRequestHeader.Pragma] = "no-cache";
                request.UserAgent = "Sonivis-App/1.3.0";
                request.Timeout = 10000;
                request.ReadWriteTimeout = 10000;

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    string json = reader.ReadToEnd();
                    UpdateInfo info = ParseUpdateInfo(json);
                    callback(info, null);
                }
            }
            catch (Exception ex)
            {
                callback(null, ex);
            }
        });
    }

    public static UpdateInfo ParseUpdateInfo(string json)
    {
        UpdateInfo info = new UpdateInfo();
        info.Version = ExtractJsonValue(json, "version");
        info.ReleaseDate = ExtractJsonValue(json, "releaseDate");
        info.Changelog = ExtractJsonValue(json, "changelog");
        info.DownloadUrl = ExtractJsonValue(json, "downloadUrl");
        info.PortableUrl = ExtractJsonValue(json, "portableUrl");
        string mandatoryStr = ExtractJsonValue(json, "mandatory");
        bool mandatory;
        if (bool.TryParse(mandatoryStr, out mandatory))
        {
            info.Mandatory = mandatory;
        }
        return info;
    }

    public static Version ParseCanonicalVersion(string verStr)
    {
        if (string.IsNullOrWhiteSpace(verStr)) return new Version(0, 0, 0, 0);
        verStr = verStr.Trim();
        if (verStr.StartsWith("v", StringComparison.OrdinalIgnoreCase))
        {
            verStr = verStr.Substring(1).Trim();
        }

        string[] parts = verStr.Split('.');
        int p0 = 0, p1 = 0, p2 = 0, p3 = 0;
        if (parts.Length > 0) int.TryParse(parts[0], out p0);
        if (parts.Length > 1) int.TryParse(parts[1], out p1);
        if (parts.Length > 2) int.TryParse(parts[2], out p2);
        if (parts.Length > 3) int.TryParse(parts[3], out p3);

        return new Version(p0, p1, p2, p3);
    }

    public static bool IsNewerVersion(string currentVerStr, string serverVerStr)
    {
        try
        {
            Version currentVer = ParseCanonicalVersion(currentVerStr);
            Version serverVer = ParseCanonicalVersion(serverVerStr);
            return serverVer > currentVer;
        }
        catch
        {
            return false;
        }
    }

    private static string ExtractJsonValue(string json, string key)
    {
        string pattern = "\"" + key + "\"\\s*:\\s*\"?([^\",\\}\\]]+)\"?";
        Match match = Regex.Match(json, pattern, RegexOptions.IgnoreCase);
        if (match.Success)
        {
            return match.Groups[1].Value.Trim('"', ' ', '\r', '\n');
        }
        return string.Empty;
    }
}

internal class UpdateAvailableDialog : Form
{
    public UpdateAvailableDialog(UpdateInfo info, string currentVersion)
    {
        Text = "Sonivis Update Available";
        Size = new Size(520, 380);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;

        Label headerLabel = new Label();
        headerLabel.Text = "A new version of Sonivis is available!";
        headerLabel.Font = new Font(Font.FontFamily, 12F, FontStyle.Bold);
        headerLabel.Location = new Point(20, 16);
        headerLabel.AutoSize = true;

        Label versionLabel = new Label();
        versionLabel.Text = "Current version: v" + currentVersion + "  ->  New version: v" + info.Version;
        versionLabel.Location = new Point(20, 48);
        versionLabel.AutoSize = true;

        Label changelogHeader = new Label();
        changelogHeader.Text = "What's New in v" + info.Version + ":";
        changelogHeader.Font = new Font(Font.FontFamily, 9F, FontStyle.Bold);
        changelogHeader.Location = new Point(20, 78);
        changelogHeader.AutoSize = true;

        TextBox changelogTextBox = new TextBox();
        changelogTextBox.Multiline = true;
        changelogTextBox.ReadOnly = true;
        changelogTextBox.ScrollBars = ScrollBars.Vertical;
        changelogTextBox.Location = new Point(20, 100);
        changelogTextBox.Size = new Size(464, 175);
        changelogTextBox.Text = string.IsNullOrWhiteSpace(info.Changelog) ? "Bug fixes and performance improvements." : info.Changelog.Replace("\\n", "\r\n");
        changelogTextBox.BackColor = Color.FromArgb(245, 245, 245);

        Button updateNowButton = new Button();
        updateNowButton.Text = "Update Now";
        updateNowButton.Size = new Size(110, 30);
        updateNowButton.Location = new Point(20, 292);
        updateNowButton.BackColor = Color.FromArgb(14, 165, 233);
        updateNowButton.ForeColor = Color.White;
        updateNowButton.FlatStyle = FlatStyle.Flat;
        updateNowButton.Click += (s, e) =>
        {
            Hide();
            using (UpdateDownloadForm downloadForm = new UpdateDownloadForm(info.DownloadUrl))
            {
                downloadForm.ShowDialog(this);
            }
        };

        Button downloadZipButton = new Button();
        downloadZipButton.Text = "Download ZIP";
        downloadZipButton.Size = new Size(110, 30);
        downloadZipButton.Location = new Point(140, 292);
        downloadZipButton.Click += (s, e) =>
        {
            if (!string.IsNullOrWhiteSpace(info.PortableUrl))
            {
                try { Process.Start(info.PortableUrl); } catch { }
            }
        };

        Button remindLaterButton = new Button();
        remindLaterButton.Text = info.Mandatory ? "Close" : "Remind Me Later";
        remindLaterButton.Size = new Size(120, 30);
        remindLaterButton.Location = new Point(364, 292);
        remindLaterButton.Click += (s, e) => DialogResult = DialogResult.Cancel;

        Controls.Add(headerLabel);
        Controls.Add(versionLabel);
        Controls.Add(changelogHeader);
        Controls.Add(changelogTextBox);
        Controls.Add(updateNowButton);
        Controls.Add(downloadZipButton);
        Controls.Add(remindLaterButton);
    }
}



internal class UpdateDownloadForm : Form
{
    private readonly ProgressBar progressBar;
    private readonly Label statusLabel;
    private readonly WebClient webClient;
    private readonly string tempFilePath;

    public UpdateDownloadForm(string downloadUrl)
    {
        Text = "Downloading Sonivis Update...";
        Size = new Size(480, 160);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;

        Label label = new Label();
        label.Text = "Downloading update installer from VPS...";
        label.Location = new Point(20, 20);
        label.AutoSize = true;

        progressBar = new ProgressBar();
        progressBar.Location = new Point(20, 48);
        progressBar.Size = new Size(424, 24);
        progressBar.Style = ProgressBarStyle.Continuous;

        statusLabel = new Label();
        statusLabel.Text = "0%";
        statusLabel.Location = new Point(20, 80);
        statusLabel.AutoSize = true;

        Controls.Add(label);
        Controls.Add(progressBar);
        Controls.Add(statusLabel);

        tempFilePath = Path.Combine(Path.GetTempPath(), "Sonivis-Setup-Update.exe");

        webClient = new WebClient();
        webClient.DownloadProgressChanged += WebClient_DownloadProgressChanged;
        webClient.DownloadFileCompleted += WebClient_DownloadFileCompleted;

        Shown += (s, e) =>
        {
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls12;
                webClient.DownloadFileAsync(new Uri(downloadUrl), tempFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Download error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        };
    }

    private void WebClient_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
    {
        progressBar.Value = Math.Min(100, e.ProgressPercentage);
        statusLabel.Text = e.ProgressPercentage + "% (" + (e.BytesReceived / 1024) + " KB / " + (e.TotalBytesToReceive / 1024) + " KB)";
    }

    private void WebClient_DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
    {
        if (e.Error != null)
        {
            MessageBox.Show(this, "Failed to download update: " + e.Error.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            DialogResult = DialogResult.Cancel;
            Close();
            return;
        }

        try
        {
            Process.Start(tempFilePath);
            Application.Exit();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Failed to launch installer: " + ex.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

