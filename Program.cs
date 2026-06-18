using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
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

    public MainForm()
    {
        Text = "Sonivis - Created by Troy Torres";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(920, 720);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        BackColor = Color.White;

        Label headerLabel = new Label();
        headerLabel.Text = "Sonivis Audio to Video Converter";
        headerLabel.Font = new Font(Font.FontFamily, 18F, FontStyle.Bold);
        headerLabel.AutoSize = true;
        headerLabel.Location = new Point(18, 16);

        Label subHeaderLabel = new Label();
        subHeaderLabel.Text = "Accessible Windows GUI for creating videos from audio, images, and captions.";
        subHeaderLabel.AutoSize = true;
        subHeaderLabel.Location = new Point(20, 52);

        Label developerLabel = new Label();
        developerLabel.Text = "Developer: Troy Torres";
        developerLabel.AutoSize = true;
        developerLabel.Location = new Point(20, 70);

        Label websiteLabel = new Label();
        websiteLabel.Text = "Website: tune-talk.online";
        websiteLabel.AutoSize = true;
        websiteLabel.Location = new Point(200, 70);

        Label emailLabel = new Label();
        emailLabel.Text = "Email: torrestroy8@gmail.com";
        emailLabel.AutoSize = true;
        emailLabel.Location = new Point(420, 70);

        GroupBox inputGroupBox = new GroupBox();
        inputGroupBox.Text = "Inputs";
        inputGroupBox.Location = new Point(18, 86);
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
        modeGroupBox.Location = new Point(18, 266);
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
        textGroupBox.Location = new Point(468, 266);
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
        timingGroupBox.Location = new Point(18, 408);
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
        actionsGroupBox.Location = new Point(468, 408);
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
