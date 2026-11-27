namespace SpeechApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tblMain = new TableLayoutPanel();
        grpTts = new GroupBox();
        tblTts = new TableLayoutPanel();
        lblTtsState = new Label();
        rtbText = new RichTextBox();
        lblVoice = new Label();
        cmbVoices = new ComboBox();
        lblVoiceInfo = new Label();
        lblRate = new Label();
        trkRate = new TrackBar();
        lblVolume = new Label();
        trkVolume = new TrackBar();
        flpTtsButtons = new FlowLayoutPanel();
        btnSpeak = new Button();
        btnPauseResume = new Button();
        btnStop = new Button();
        btnClearText = new Button();
        btnExportWav = new Button();
        grpStt = new GroupBox();
        tblStt = new TableLayoutPanel();
        lblSttState = new Label();
        lblSttInfo = new Label();
        flpSttButtons = new FlowLayoutPanel();
        btnStartListening = new Button();
        btnStopListening = new Button();
        btnRetry = new Button();
        chkVoiceCommands = new CheckBox();
        lblAudioLevel = new Label();
        prgAudioLevel = new ProgressBar();
        txtDictation = new TextBox();
        lvTranscript = new ListView();
        colTime = new ColumnHeader();
        colConfidence = new ColumnHeader();
        colKind = new ColumnHeader();
        colText = new ColumnHeader();
        flpTranscriptButtons = new FlowLayoutPanel();
        btnExportTranscript = new Button();
        btnClearTranscript = new Button();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        tblMain.SuspendLayout();
        grpTts.SuspendLayout();
        tblTts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
        ((System.ComponentModel.ISupportInitialize)trkVolume).BeginInit();
        flpTtsButtons.SuspendLayout();
        grpStt.SuspendLayout();
        tblStt.SuspendLayout();
        flpSttButtons.SuspendLayout();
        flpTranscriptButtons.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // tblMain
        //
        tblMain.ColumnCount = 2;
        tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblMain.Controls.Add(grpTts, 0, 0);
        tblMain.Controls.Add(grpStt, 1, 0);
        tblMain.Dock = DockStyle.Fill;
        tblMain.Name = "tblMain";
        tblMain.Padding = new Padding(6);
        tblMain.RowCount = 1;
        tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblMain.TabIndex = 0;
        //
        // grpTts
        //
        grpTts.Controls.Add(tblTts);
        grpTts.Dock = DockStyle.Fill;
        grpTts.Name = "grpTts";
        grpTts.Padding = new Padding(8);
        grpTts.TabIndex = 0;
        grpTts.TabStop = false;
        grpTts.Text = "Metinden Sese (Text-to-Speech)";
        //
        // tblTts
        //
        tblTts.ColumnCount = 1;
        tblTts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblTts.Controls.Add(lblTtsState, 0, 0);
        tblTts.Controls.Add(rtbText, 0, 1);
        tblTts.Controls.Add(lblVoice, 0, 2);
        tblTts.Controls.Add(cmbVoices, 0, 3);
        tblTts.Controls.Add(lblVoiceInfo, 0, 4);
        tblTts.Controls.Add(lblRate, 0, 5);
        tblTts.Controls.Add(trkRate, 0, 6);
        tblTts.Controls.Add(lblVolume, 0, 7);
        tblTts.Controls.Add(trkVolume, 0, 8);
        tblTts.Controls.Add(flpTtsButtons, 0, 9);
        tblTts.Dock = DockStyle.Fill;
        tblTts.Name = "tblTts";
        tblTts.RowCount = 10;
        tblTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblTts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblTts.TabIndex = 0;
        //
        // lblTtsState
        //
        lblTtsState.Dock = DockStyle.Fill;
        lblTtsState.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTtsState.Name = "lblTtsState";
        lblTtsState.Size = new Size(400, 30);
        lblTtsState.Text = "● Beklemede";
        lblTtsState.TextAlign = ContentAlignment.MiddleCenter;
        //
        // rtbText
        //
        rtbText.BackColor = Color.White;
        rtbText.Dock = DockStyle.Fill;
        rtbText.Font = new Font("Segoe UI", 12F);
        rtbText.Name = "rtbText";
        rtbText.TabIndex = 0;
        rtbText.Text = "Welcome to the speech studio. Every word is highlighted while it is being read aloud.";
        //
        // lblVoice
        //
        lblVoice.AutoSize = true;
        lblVoice.Margin = new Padding(3, 8, 3, 0);
        lblVoice.Name = "lblVoice";
        lblVoice.Text = "Ses paketi:";
        //
        // cmbVoices
        //
        cmbVoices.Dock = DockStyle.Fill;
        cmbVoices.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVoices.Name = "cmbVoices";
        cmbVoices.TabIndex = 1;
        cmbVoices.SelectedIndexChanged += cmbVoices_SelectedIndexChanged;
        //
        // lblVoiceInfo
        //
        lblVoiceInfo.AutoSize = true;
        lblVoiceInfo.ForeColor = Color.DimGray;
        lblVoiceInfo.Name = "lblVoiceInfo";
        //
        // lblRate
        //
        lblRate.AutoSize = true;
        lblRate.Margin = new Padding(3, 8, 3, 0);
        lblRate.Name = "lblRate";
        lblRate.Text = "Hız: 0";
        //
        // trkRate
        //
        trkRate.Dock = DockStyle.Fill;
        trkRate.Minimum = -10;
        trkRate.Maximum = 10;
        trkRate.Name = "trkRate";
        trkRate.TabIndex = 2;
        trkRate.ValueChanged += trkRate_ValueChanged;
        //
        // lblVolume
        //
        lblVolume.AutoSize = true;
        lblVolume.Name = "lblVolume";
        lblVolume.Text = "Ses düzeyi: 100";
        //
        // trkVolume
        //
        trkVolume.Dock = DockStyle.Fill;
        trkVolume.Maximum = 100;
        trkVolume.Name = "trkVolume";
        trkVolume.TabIndex = 3;
        trkVolume.TickFrequency = 10;
        trkVolume.Value = 100;
        trkVolume.ValueChanged += trkVolume_ValueChanged;
        //
        // flpTtsButtons
        //
        flpTtsButtons.AutoSize = true;
        flpTtsButtons.Controls.Add(btnSpeak);
        flpTtsButtons.Controls.Add(btnPauseResume);
        flpTtsButtons.Controls.Add(btnStop);
        flpTtsButtons.Controls.Add(btnClearText);
        flpTtsButtons.Controls.Add(btnExportWav);
        flpTtsButtons.Dock = DockStyle.Fill;
        flpTtsButtons.Name = "flpTtsButtons";
        flpTtsButtons.TabIndex = 4;
        //
        // btnSpeak
        //
        btnSpeak.AutoSize = true;
        btnSpeak.Name = "btnSpeak";
        btnSpeak.Size = new Size(90, 32);
        btnSpeak.TabIndex = 0;
        btnSpeak.Text = "▶ Başlat";
        btnSpeak.Click += btnSpeak_Click;
        //
        // btnPauseResume
        //
        btnPauseResume.AutoSize = true;
        btnPauseResume.Name = "btnPauseResume";
        btnPauseResume.Size = new Size(110, 32);
        btnPauseResume.TabIndex = 1;
        btnPauseResume.Text = "⏸ Duraklat";
        btnPauseResume.Click += btnPauseResume_Click;
        //
        // btnStop
        //
        btnStop.AutoSize = true;
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(90, 32);
        btnStop.TabIndex = 2;
        btnStop.Text = "⏹ Durdur";
        btnStop.Click += btnStop_Click;
        //
        // btnClearText
        //
        btnClearText.AutoSize = true;
        btnClearText.Name = "btnClearText";
        btnClearText.Size = new Size(90, 32);
        btnClearText.TabIndex = 3;
        btnClearText.Text = "Temizle";
        btnClearText.Click += btnClearText_Click;
        //
        // btnExportWav
        //
        btnExportWav.AutoSize = true;
        btnExportWav.Name = "btnExportWav";
        btnExportWav.Size = new Size(110, 32);
        btnExportWav.TabIndex = 4;
        btnExportWav.Text = "WAV Kaydet…";
        btnExportWav.Click += btnExportWav_Click;
        //
        // grpStt
        //
        grpStt.Controls.Add(tblStt);
        grpStt.Dock = DockStyle.Fill;
        grpStt.Name = "grpStt";
        grpStt.Padding = new Padding(8);
        grpStt.TabIndex = 1;
        grpStt.TabStop = false;
        grpStt.Text = "Sesten Metne (Speech-to-Text)";
        //
        // tblStt
        //
        tblStt.ColumnCount = 1;
        tblStt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblStt.Controls.Add(lblSttState, 0, 0);
        tblStt.Controls.Add(lblSttInfo, 0, 1);
        tblStt.Controls.Add(flpSttButtons, 0, 2);
        tblStt.Controls.Add(lblAudioLevel, 0, 3);
        tblStt.Controls.Add(prgAudioLevel, 0, 4);
        tblStt.Controls.Add(txtDictation, 0, 5);
        tblStt.Controls.Add(lvTranscript, 0, 6);
        tblStt.Controls.Add(flpTranscriptButtons, 0, 7);
        tblStt.Dock = DockStyle.Fill;
        tblStt.Name = "tblStt";
        tblStt.RowCount = 8;
        tblStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblStt.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        tblStt.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        tblStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblStt.TabIndex = 0;
        //
        // lblSttState
        //
        lblSttState.Dock = DockStyle.Fill;
        lblSttState.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSttState.Name = "lblSttState";
        lblSttState.Size = new Size(400, 30);
        lblSttState.Text = "● Beklemede";
        lblSttState.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblSttInfo
        //
        lblSttInfo.AutoSize = true;
        lblSttInfo.Margin = new Padding(3, 6, 3, 6);
        lblSttInfo.Name = "lblSttInfo";
        //
        // flpSttButtons
        //
        flpSttButtons.AutoSize = true;
        flpSttButtons.Controls.Add(btnStartListening);
        flpSttButtons.Controls.Add(btnStopListening);
        flpSttButtons.Controls.Add(btnRetry);
        flpSttButtons.Controls.Add(chkVoiceCommands);
        flpSttButtons.Dock = DockStyle.Fill;
        flpSttButtons.Name = "flpSttButtons";
        flpSttButtons.TabIndex = 0;
        //
        // btnStartListening
        //
        btnStartListening.AutoSize = true;
        btnStartListening.Name = "btnStartListening";
        btnStartListening.Size = new Size(130, 32);
        btnStartListening.TabIndex = 0;
        btnStartListening.Text = "🎙 Dinlemeyi Başlat";
        btnStartListening.Click += btnStartListening_Click;
        //
        // btnStopListening
        //
        btnStopListening.AutoSize = true;
        btnStopListening.Name = "btnStopListening";
        btnStopListening.Size = new Size(90, 32);
        btnStopListening.TabIndex = 1;
        btnStopListening.Text = "⏹ Durdur";
        btnStopListening.Click += btnStopListening_Click;
        //
        // btnRetry
        //
        btnRetry.AutoSize = true;
        btnRetry.Name = "btnRetry";
        btnRetry.Size = new Size(100, 32);
        btnRetry.TabIndex = 2;
        btnRetry.Text = "Yeniden Dene";
        btnRetry.Click += btnRetry_Click;
        //
        // chkVoiceCommands
        //
        chkVoiceCommands.AutoSize = true;
        chkVoiceCommands.Margin = new Padding(8, 8, 3, 3);
        chkVoiceCommands.Name = "chkVoiceCommands";
        chkVoiceCommands.TabIndex = 3;
        chkVoiceCommands.Text = "Sesli komutlar";
        chkVoiceCommands.CheckedChanged += chkVoiceCommands_CheckedChanged;
        //
        // lblAudioLevel
        //
        lblAudioLevel.AutoSize = true;
        lblAudioLevel.Name = "lblAudioLevel";
        lblAudioLevel.Text = "Mikrofon seviyesi:";
        //
        // prgAudioLevel
        //
        prgAudioLevel.Dock = DockStyle.Fill;
        prgAudioLevel.Name = "prgAudioLevel";
        prgAudioLevel.Size = new Size(400, 16);
        //
        // txtDictation
        //
        txtDictation.Dock = DockStyle.Fill;
        txtDictation.Font = new Font("Segoe UI", 11F);
        txtDictation.Multiline = true;
        txtDictation.Name = "txtDictation";
        txtDictation.PlaceholderText = "Tanınan konuşma buraya yazılır…";
        txtDictation.ScrollBars = ScrollBars.Vertical;
        txtDictation.TabIndex = 1;
        //
        // lvTranscript
        //
        lvTranscript.Columns.AddRange(new ColumnHeader[] { colTime, colConfidence, colKind, colText });
        lvTranscript.Dock = DockStyle.Fill;
        lvTranscript.FullRowSelect = true;
        lvTranscript.GridLines = true;
        lvTranscript.Name = "lvTranscript";
        lvTranscript.TabIndex = 2;
        lvTranscript.UseCompatibleStateImageBehavior = false;
        lvTranscript.View = View.Details;
        //
        // colTime
        //
        colTime.Text = "Zaman";
        colTime.Width = 80;
        //
        // colConfidence
        //
        colConfidence.Text = "Güven";
        colConfidence.Width = 65;
        //
        // colKind
        //
        colKind.Text = "Tür";
        colKind.Width = 65;
        //
        // colText
        //
        colText.Text = "Cümle";
        colText.Width = 270;
        //
        // flpTranscriptButtons
        //
        flpTranscriptButtons.AutoSize = true;
        flpTranscriptButtons.Controls.Add(btnExportTranscript);
        flpTranscriptButtons.Controls.Add(btnClearTranscript);
        flpTranscriptButtons.Dock = DockStyle.Fill;
        flpTranscriptButtons.Name = "flpTranscriptButtons";
        flpTranscriptButtons.TabIndex = 3;
        //
        // btnExportTranscript
        //
        btnExportTranscript.AutoSize = true;
        btnExportTranscript.Enabled = false;
        btnExportTranscript.Name = "btnExportTranscript";
        btnExportTranscript.Size = new Size(130, 32);
        btnExportTranscript.TabIndex = 0;
        btnExportTranscript.Text = "TXT Dışa Aktar…";
        btnExportTranscript.Click += btnExportTranscript_Click;
        //
        // btnClearTranscript
        //
        btnClearTranscript.AutoSize = true;
        btnClearTranscript.Name = "btnClearTranscript";
        btnClearTranscript.Size = new Size(90, 32);
        btnClearTranscript.TabIndex = 1;
        btnClearTranscript.Text = "Temizle";
        btnClearTranscript.Click += btnClearTranscript_Click;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
        statusStrip.Name = "statusStrip";
        statusStrip.TabIndex = 1;
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Text = "Hazır.";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 680);
        Controls.Add(tblMain);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(960, 640);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Ses-Metin Stüdyosu";
        tblMain.ResumeLayout(false);
        grpTts.ResumeLayout(false);
        tblTts.ResumeLayout(false);
        tblTts.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
        ((System.ComponentModel.ISupportInitialize)trkVolume).EndInit();
        flpTtsButtons.ResumeLayout(false);
        flpTtsButtons.PerformLayout();
        grpStt.ResumeLayout(false);
        tblStt.ResumeLayout(false);
        tblStt.PerformLayout();
        flpSttButtons.ResumeLayout(false);
        flpSttButtons.PerformLayout();
        flpTranscriptButtons.ResumeLayout(false);
        flpTranscriptButtons.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tblMain;
    private GroupBox grpTts;
    private TableLayoutPanel tblTts;
    private Label lblTtsState;
    private RichTextBox rtbText;
    private Label lblVoice;
    private ComboBox cmbVoices;
    private Label lblVoiceInfo;
    private Label lblRate;
    private TrackBar trkRate;
    private Label lblVolume;
    private TrackBar trkVolume;
    private FlowLayoutPanel flpTtsButtons;
    private Button btnSpeak;
    private Button btnPauseResume;
    private Button btnStop;
    private Button btnClearText;
    private Button btnExportWav;
    private GroupBox grpStt;
    private TableLayoutPanel tblStt;
    private Label lblSttState;
    private Label lblSttInfo;
    private FlowLayoutPanel flpSttButtons;
    private Button btnStartListening;
    private Button btnStopListening;
    private Button btnRetry;
    private CheckBox chkVoiceCommands;
    private Label lblAudioLevel;
    private ProgressBar prgAudioLevel;
    private TextBox txtDictation;
    private ListView lvTranscript;
    private ColumnHeader colTime;
    private ColumnHeader colConfidence;
    private ColumnHeader colKind;
    private ColumnHeader colText;
    private FlowLayoutPanel flpTranscriptButtons;
    private Button btnExportTranscript;
    private Button btnClearTranscript;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
}
