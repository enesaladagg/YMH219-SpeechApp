using SpeechApp.UI;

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
        tblRoot = new TableLayoutPanel();
        tblHeader = new TableLayoutPanel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        chipLanguage = new ChipSelector();
        swatches = new SwatchPicker();
        btnTheme = new ModernButton();
        tblMain = new TableLayoutPanel();
        cardTts = new Card();
        tblTts = new TableLayoutPanel();
        lblTtsTitle = new Label();
        pillTts = new StatusPill();
        fieldText = new FieldPanel();
        rtbText = new RichTextBox();
        progressReading = new ProgressLine();
        vizTts = new Visualizer();
        cmbVoices = new FlatComboBox();
        btnFontSmaller = new ModernButton();
        btnFontLarger = new ModernButton();
        lblVoiceInfo = new Label();
        lblRate = new Label();
        lblVolume = new Label();
        sldRate = new ModernSlider();
        sldVolume = new ModernSlider();
        tblTtsButtons = new TableLayoutPanel();
        btnSpeak = new ModernButton();
        btnPauseResume = new ModernButton();
        btnStop = new ModernButton();
        btnClearText = new ModernButton();
        btnExportWav = new ModernButton();
        cardStt = new Card();
        tblStt = new TableLayoutPanel();
        lblSttTitle = new Label();
        pillStt = new StatusPill();
        btnMic = new MicButton();
        lblSttInfo = new Label();
        vuMeter = new Visualizer();
        chkVoiceCommands = new ToggleSwitch();
        btnDownload = new ModernButton();
        btnRetry = new ModernButton();
        progressDownload = new ProgressLine();
        lblPartial = new Label();
        fieldDictation = new FieldPanel();
        txtDictation = new TextBox();
        gridTranscript = new DataGridView();
        colTime = new DataGridViewTextBoxColumn();
        colConfidence = new DataGridViewTextBoxColumn();
        colKind = new DataGridViewTextBoxColumn();
        colText = new DataGridViewTextBoxColumn();
        tblSttButtons = new TableLayoutPanel();
        btnExportTranscript = new ModernButton();
        btnCopy = new ModernButton();
        btnClearTranscript = new ModernButton();
        lblStatus = new Label();
        toast = new Toast();
        tblRoot.SuspendLayout();
        tblHeader.SuspendLayout();
        tblMain.SuspendLayout();
        cardTts.SuspendLayout();
        tblTts.SuspendLayout();
        fieldText.SuspendLayout();
        tblTtsButtons.SuspendLayout();
        cardStt.SuspendLayout();
        tblStt.SuspendLayout();
        fieldDictation.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridTranscript).BeginInit();
        tblSttButtons.SuspendLayout();
        SuspendLayout();
        //
        // tblRoot
        //
        tblRoot.ColumnCount = 1;
        tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblRoot.Controls.Add(tblHeader, 0, 0);
        tblRoot.Controls.Add(tblMain, 0, 1);
        tblRoot.Controls.Add(lblStatus, 0, 2);
        tblRoot.Dock = DockStyle.Fill;
        tblRoot.Padding = new Padding(14, 8, 14, 4);
        tblRoot.RowCount = 3;
        tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        //
        // tblHeader
        //
        tblHeader.ColumnCount = 4;
        tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 262F));
        tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 156F));
        tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
        tblHeader.Controls.Add(lblTitle, 0, 0);
        tblHeader.Controls.Add(lblSubtitle, 0, 1);
        tblHeader.Controls.Add(chipLanguage, 1, 0);
        tblHeader.Controls.Add(swatches, 2, 0);
        tblHeader.Controls.Add(btnTheme, 3, 0);
        tblHeader.Dock = DockStyle.Fill;
        tblHeader.RowCount = 2;
        tblHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tblHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblHeader.SetRowSpan(chipLanguage, 2);
        tblHeader.SetRowSpan(swatches, 2);
        tblHeader.SetRowSpan(btnTheme, 2);
        //
        // lblTitle
        //
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI Semibold", 17F);
        lblTitle.Margin = new Padding(0);
        lblTitle.Text = "Ses-Metin Stüdyosu";
        lblTitle.TextAlign = ContentAlignment.BottomLeft;
        //
        // lblSubtitle
        //
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Margin = new Padding(2, 0, 0, 0);
        lblSubtitle.Tag = "muted";
        lblSubtitle.Text = "Çevrimdışı · çok dilli · YMH 219";
        //
        // chipLanguage
        //
        chipLanguage.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        chipLanguage.Font = new Font("Segoe UI Semibold", 9.5F);
        chipLanguage.Size = new Size(250, 36);
        chipLanguage.TabIndex = 0;
        //
        // swatches
        //
        swatches.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        swatches.Size = new Size(144, 36);
        //
        // btnTheme
        //
        btnTheme.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnTheme.Size = new Size(42, 38);
        btnTheme.TabIndex = 1;
        btnTheme.Click += btnTheme_Click;
        //
        // tblMain
        //
        tblMain.ColumnCount = 2;
        tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblMain.Controls.Add(cardTts, 0, 0);
        tblMain.Controls.Add(cardStt, 1, 0);
        tblMain.Dock = DockStyle.Fill;
        tblMain.Margin = new Padding(0, 4, 0, 4);
        tblMain.RowCount = 1;
        tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // cardTts
        //
        cardTts.Controls.Add(tblTts);
        cardTts.Dock = DockStyle.Fill;
        cardTts.Margin = new Padding(0, 0, 7, 0);
        cardTts.Padding = new Padding(14, 12, 14, 12);
        //
        // tblTts
        //
        tblTts.ColumnCount = 4;
        tblTts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblTts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblTts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46F));
        tblTts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46F));
        tblTts.Controls.Add(lblTtsTitle, 0, 0);
        tblTts.Controls.Add(pillTts, 1, 0);
        tblTts.Controls.Add(fieldText, 0, 1);
        tblTts.Controls.Add(progressReading, 0, 2);
        tblTts.Controls.Add(vizTts, 0, 3);
        tblTts.Controls.Add(cmbVoices, 0, 4);
        tblTts.Controls.Add(btnFontSmaller, 2, 4);
        tblTts.Controls.Add(btnFontLarger, 3, 4);
        tblTts.Controls.Add(lblVoiceInfo, 0, 5);
        tblTts.Controls.Add(lblRate, 0, 6);
        tblTts.Controls.Add(lblVolume, 1, 6);
        tblTts.Controls.Add(sldRate, 0, 7);
        tblTts.Controls.Add(sldVolume, 1, 7);
        tblTts.Controls.Add(tblTtsButtons, 0, 8);
        tblTts.Dock = DockStyle.Fill;
        tblTts.RowCount = 9;
        tblTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tblTts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
        tblTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tblTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tblTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        tblTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tblTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        tblTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        tblTts.SetColumnSpan(pillTts, 3);
        tblTts.SetColumnSpan(fieldText, 4);
        tblTts.SetColumnSpan(progressReading, 4);
        tblTts.SetColumnSpan(vizTts, 4);
        tblTts.SetColumnSpan(cmbVoices, 2);
        tblTts.SetColumnSpan(lblVoiceInfo, 4);
        tblTts.SetColumnSpan(lblVolume, 3);
        tblTts.SetColumnSpan(sldVolume, 3);
        tblTts.SetColumnSpan(tblTtsButtons, 4);
        //
        // lblTtsTitle
        //
        lblTtsTitle.Dock = DockStyle.Fill;
        lblTtsTitle.Font = new Font("Segoe UI Semibold", 12F);
        lblTtsTitle.Text = "Metinden Sese";
        lblTtsTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pillTts
        //
        pillTts.Dock = DockStyle.Fill;
        pillTts.Font = new Font("Segoe UI Semibold", 9F);
        pillTts.Text = "Beklemede";
        //
        // fieldText
        //
        fieldText.Controls.Add(rtbText);
        fieldText.Dock = DockStyle.Fill;
        fieldText.Padding = new Padding(12, 10, 6, 8);
        //
        // rtbText
        //
        rtbText.AccessibleName = "Okunacak metin";
        rtbText.BorderStyle = BorderStyle.None;
        rtbText.Dock = DockStyle.Fill;
        rtbText.Font = new Font("Segoe UI", 13F);
        rtbText.TabIndex = 0;
        rtbText.Text = "";
        rtbText.KeyDown += rtbText_KeyDown;
        //
        // progressReading
        //
        progressReading.Dock = DockStyle.Fill;
        //
        // vizTts
        //
        vizTts.Dock = DockStyle.Fill;
        //
        // cmbVoices
        //
        cmbVoices.AccessibleName = "Ses paketi";
        cmbVoices.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbVoices.Font = new Font("Segoe UI", 10F);
        cmbVoices.TabIndex = 1;
        cmbVoices.SelectedIndexChanged += cmbVoices_SelectedIndexChanged;
        //
        // btnFontSmaller
        //
        btnFontSmaller.AccessibleName = "Yazıyı küçült";
        btnFontSmaller.Dock = DockStyle.Fill;
        btnFontSmaller.TabIndex = 2;
        btnFontSmaller.Text = "A−";
        btnFontSmaller.Click += btnFontSmaller_Click;
        //
        // btnFontLarger
        //
        btnFontLarger.AccessibleName = "Yazıyı büyüt";
        btnFontLarger.Dock = DockStyle.Fill;
        btnFontLarger.TabIndex = 3;
        btnFontLarger.Text = "A+";
        btnFontLarger.Click += btnFontLarger_Click;
        //
        // lblVoiceInfo
        //
        lblVoiceInfo.AutoEllipsis = true;
        lblVoiceInfo.Dock = DockStyle.Fill;
        lblVoiceInfo.Font = new Font("Segoe UI", 8.5F);
        lblVoiceInfo.Tag = "muted";
        //
        // lblRate
        //
        lblRate.Dock = DockStyle.Fill;
        lblRate.Tag = "muted";
        lblRate.TextAlign = ContentAlignment.BottomLeft;
        //
        // lblVolume
        //
        lblVolume.Dock = DockStyle.Fill;
        lblVolume.Tag = "muted";
        lblVolume.TextAlign = ContentAlignment.BottomLeft;
        //
        // sldRate
        //
        sldRate.AccessibleName = "Konuşma hızı";
        sldRate.Dock = DockStyle.Fill;
        sldRate.Maximum = 10;
        sldRate.Minimum = -10;
        sldRate.TabIndex = 4;
        sldRate.ValueChanged += sldRate_ValueChanged;
        //
        // sldVolume
        //
        sldVolume.AccessibleName = "Ses düzeyi";
        sldVolume.Dock = DockStyle.Fill;
        sldVolume.Maximum = 100;
        sldVolume.TabIndex = 5;
        sldVolume.ValueChanged += sldVolume_ValueChanged;
        //
        // tblTtsButtons
        //
        tblTtsButtons.ColumnCount = 6;
        tblTtsButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66F));
        tblTtsButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66F));
        tblTtsButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66F));
        tblTtsButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66F));
        tblTtsButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66F));
        tblTtsButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66F));
        tblTtsButtons.Controls.Add(btnSpeak, 0, 0);
        tblTtsButtons.Controls.Add(btnPauseResume, 2, 0);
        tblTtsButtons.Controls.Add(btnStop, 4, 0);
        tblTtsButtons.Controls.Add(btnClearText, 0, 1);
        tblTtsButtons.Controls.Add(btnExportWav, 3, 1);
        tblTtsButtons.Dock = DockStyle.Fill;
        tblTtsButtons.Margin = new Padding(0, 6, 0, 0);
        tblTtsButtons.RowCount = 2;
        tblTtsButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 53F));
        tblTtsButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 47F));
        tblTtsButtons.SetColumnSpan(btnSpeak, 2);
        tblTtsButtons.SetColumnSpan(btnPauseResume, 2);
        tblTtsButtons.SetColumnSpan(btnStop, 2);
        tblTtsButtons.SetColumnSpan(btnClearText, 3);
        tblTtsButtons.SetColumnSpan(btnExportWav, 3);
        //
        // btnSpeak
        //
        btnSpeak.Dock = DockStyle.Fill;
        btnSpeak.Font = new Font("Segoe UI Semibold", 10F);
        btnSpeak.Glyph = "";
        btnSpeak.Kind = ButtonKind.Primary;
        btnSpeak.TabIndex = 6;
        btnSpeak.Text = "Başlat";
        btnSpeak.Click += btnSpeak_Click;
        //
        // btnPauseResume
        //
        btnPauseResume.Dock = DockStyle.Fill;
        btnPauseResume.Glyph = "";
        btnPauseResume.TabIndex = 7;
        btnPauseResume.Text = "Duraklat";
        btnPauseResume.Click += btnPauseResume_Click;
        //
        // btnStop
        //
        btnStop.Dock = DockStyle.Fill;
        btnStop.Glyph = "";
        btnStop.Kind = ButtonKind.Danger;
        btnStop.TabIndex = 8;
        btnStop.Text = "Durdur";
        btnStop.Click += btnStop_Click;
        //
        // btnClearText
        //
        btnClearText.Dock = DockStyle.Fill;
        btnClearText.Glyph = "";
        btnClearText.TabIndex = 9;
        btnClearText.Text = "Temizle";
        btnClearText.Click += btnClearText_Click;
        //
        // btnExportWav
        //
        btnExportWav.Dock = DockStyle.Fill;
        btnExportWav.Glyph = "";
        btnExportWav.TabIndex = 10;
        btnExportWav.Text = "WAV Kaydet";
        btnExportWav.Click += btnExportWav_Click;
        //
        // cardStt
        //
        cardStt.Controls.Add(tblStt);
        cardStt.Dock = DockStyle.Fill;
        cardStt.Margin = new Padding(7, 0, 0, 0);
        cardStt.Padding = new Padding(14, 12, 14, 12);
        //
        // tblStt
        //
        tblStt.ColumnCount = 3;
        tblStt.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
        tblStt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblStt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblStt.Controls.Add(lblSttTitle, 0, 0);
        tblStt.Controls.Add(pillStt, 2, 0);
        tblStt.Controls.Add(btnMic, 0, 1);
        tblStt.Controls.Add(lblSttInfo, 1, 1);
        tblStt.Controls.Add(vuMeter, 1, 2);
        tblStt.Controls.Add(chkVoiceCommands, 0, 3);
        tblStt.Controls.Add(btnDownload, 2, 3);
        tblStt.Controls.Add(btnRetry, 2, 3);
        tblStt.Controls.Add(progressDownload, 0, 4);
        tblStt.Controls.Add(lblPartial, 0, 5);
        tblStt.Controls.Add(fieldDictation, 0, 6);
        tblStt.Controls.Add(gridTranscript, 0, 7);
        tblStt.Controls.Add(tblSttButtons, 0, 8);
        tblStt.Dock = DockStyle.Fill;
        tblStt.RowCount = 9;
        tblStt.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tblStt.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        tblStt.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tblStt.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tblStt.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
        tblStt.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        tblStt.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        tblStt.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        tblStt.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        tblStt.SetColumnSpan(lblSttTitle, 2);
        tblStt.SetColumnSpan(chkVoiceCommands, 2);
        tblStt.SetRowSpan(btnMic, 2);
        tblStt.SetColumnSpan(lblSttInfo, 2);
        tblStt.SetColumnSpan(vuMeter, 2);
        tblStt.SetColumnSpan(progressDownload, 3);
        tblStt.SetColumnSpan(lblPartial, 3);
        tblStt.SetColumnSpan(fieldDictation, 3);
        tblStt.SetColumnSpan(gridTranscript, 3);
        tblStt.SetColumnSpan(tblSttButtons, 3);
        //
        // lblSttTitle
        //
        lblSttTitle.Dock = DockStyle.Fill;
        lblSttTitle.Font = new Font("Segoe UI Semibold", 12F);
        lblSttTitle.Text = "Sesten Metne";
        lblSttTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pillStt
        //
        pillStt.Dock = DockStyle.Fill;
        pillStt.Font = new Font("Segoe UI Semibold", 9F);
        pillStt.Text = "Beklemede";
        //
        // btnMic
        //
        btnMic.Dock = DockStyle.Fill;
        btnMic.TabIndex = 0;
        btnMic.Click += btnMic_Click;
        //
        // lblSttInfo
        //
        lblSttInfo.AutoEllipsis = true;
        lblSttInfo.Dock = DockStyle.Fill;
        lblSttInfo.Tag = "muted";
        lblSttInfo.TextAlign = ContentAlignment.MiddleLeft;
        //
        // vuMeter
        //
        vuMeter.AccessibleName = "Mikrofon seviyesi";
        vuMeter.Dock = DockStyle.Fill;
        //
        // chkVoiceCommands
        //
        chkVoiceCommands.Dock = DockStyle.Fill;
        chkVoiceCommands.TabIndex = 1;
        chkVoiceCommands.Text = "Sesli komutlar";
        chkVoiceCommands.CheckedChanged += chkVoiceCommands_CheckedChanged;
        //
        // btnDownload
        //
        btnDownload.Dock = DockStyle.Fill;
        btnDownload.Glyph = "";
        btnDownload.Kind = ButtonKind.Primary;
        btnDownload.TabIndex = 2;
        btnDownload.Text = "Modeli İndir";
        btnDownload.Visible = false;
        btnDownload.Click += btnDownload_Click;
        //
        // btnRetry
        //
        btnRetry.Dock = DockStyle.Fill;
        btnRetry.Glyph = "";
        btnRetry.TabIndex = 3;
        btnRetry.Text = "Yeniden Dene";
        btnRetry.Visible = false;
        btnRetry.Click += btnRetry_Click;
        //
        // progressDownload
        //
        progressDownload.Dock = DockStyle.Fill;
        progressDownload.Visible = false;
        //
        // lblPartial
        //
        lblPartial.AutoEllipsis = true;
        lblPartial.Dock = DockStyle.Fill;
        lblPartial.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        //
        // fieldDictation
        //
        fieldDictation.Controls.Add(txtDictation);
        fieldDictation.Dock = DockStyle.Fill;
        fieldDictation.Padding = new Padding(12, 10, 6, 8);
        //
        // txtDictation
        //
        txtDictation.AccessibleName = "Tanınan metin";
        txtDictation.BorderStyle = BorderStyle.None;
        txtDictation.Dock = DockStyle.Fill;
        txtDictation.Font = new Font("Segoe UI", 11.5F);
        txtDictation.Multiline = true;
        txtDictation.PlaceholderText = "Tanınan konuşma buraya yazılır…";
        txtDictation.ScrollBars = ScrollBars.Vertical;
        txtDictation.TabIndex = 4;
        //
        // gridTranscript
        //
        gridTranscript.AllowUserToAddRows = false;
        gridTranscript.AllowUserToDeleteRows = false;
        gridTranscript.AllowUserToResizeRows = false;
        gridTranscript.BorderStyle = BorderStyle.None;
        gridTranscript.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridTranscript.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        gridTranscript.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridTranscript.Columns.AddRange(new DataGridViewColumn[] { colTime, colConfidence, colKind, colText });
        gridTranscript.Dock = DockStyle.Fill;
        gridTranscript.Margin = new Padding(3, 8, 3, 3);
        gridTranscript.MultiSelect = false;
        gridTranscript.ReadOnly = true;
        gridTranscript.RowHeadersVisible = false;
        gridTranscript.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridTranscript.TabIndex = 5;
        //
        // colTime
        //
        colTime.HeaderText = "Zaman";
        colTime.Width = 72;
        //
        // colConfidence
        //
        colConfidence.HeaderText = "Güven";
        colConfidence.Width = 62;
        //
        // colKind
        //
        colKind.HeaderText = "Tür";
        colKind.Width = 62;
        //
        // colText
        //
        colText.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colText.HeaderText = "Cümle";
        //
        // tblSttButtons
        //
        tblSttButtons.ColumnCount = 3;
        tblSttButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        tblSttButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        tblSttButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        tblSttButtons.Controls.Add(btnExportTranscript, 0, 0);
        tblSttButtons.Controls.Add(btnCopy, 1, 0);
        tblSttButtons.Controls.Add(btnClearTranscript, 2, 0);
        tblSttButtons.Dock = DockStyle.Fill;
        tblSttButtons.Margin = new Padding(0, 4, 0, 0);
        tblSttButtons.RowCount = 1;
        tblSttButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // btnExportTranscript
        //
        btnExportTranscript.Dock = DockStyle.Fill;
        btnExportTranscript.Enabled = false;
        btnExportTranscript.Glyph = "";
        btnExportTranscript.TabIndex = 6;
        btnExportTranscript.Text = "TXT Aktar";
        btnExportTranscript.Click += btnExportTranscript_Click;
        //
        // btnCopy
        //
        btnCopy.Dock = DockStyle.Fill;
        btnCopy.Enabled = false;
        btnCopy.Glyph = "";
        btnCopy.TabIndex = 7;
        btnCopy.Text = "Kopyala";
        btnCopy.Click += btnCopy_Click;
        //
        // btnClearTranscript
        //
        btnClearTranscript.Dock = DockStyle.Fill;
        btnClearTranscript.Glyph = "";
        btnClearTranscript.TabIndex = 8;
        btnClearTranscript.Text = "Sil";
        btnClearTranscript.Click += btnClearTranscript_Click;
        //
        // lblStatus
        //
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Tag = "muted";
        lblStatus.Text = "Hazır.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // toast
        //
        toast.Font = new Font("Segoe UI", 9.5F);
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1140, 720);
        Controls.Add(toast);
        Controls.Add(tblRoot);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1040, 700);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Ses-Metin Stüdyosu";
        tblRoot.ResumeLayout(false);
        tblHeader.ResumeLayout(false);
        tblMain.ResumeLayout(false);
        cardTts.ResumeLayout(false);
        tblTts.ResumeLayout(false);
        fieldText.ResumeLayout(false);
        tblTtsButtons.ResumeLayout(false);
        cardStt.ResumeLayout(false);
        tblStt.ResumeLayout(false);
        fieldDictation.ResumeLayout(false);
        fieldDictation.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridTranscript).EndInit();
        tblSttButtons.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel tblRoot, tblHeader, tblMain, tblTts, tblTtsButtons, tblStt, tblSttButtons;
    private Label lblTitle, lblSubtitle, lblTtsTitle, lblVoiceInfo, lblRate, lblVolume, lblSttTitle, lblSttInfo, lblPartial, lblStatus;
    private ChipSelector chipLanguage;
    private SwatchPicker swatches;
    private Card cardTts, cardStt;
    private FieldPanel fieldText, fieldDictation;
    private StatusPill pillTts, pillStt;
    private RichTextBox rtbText;
    private ProgressLine progressReading, progressDownload;
    private Visualizer vizTts, vuMeter;
    private FlatComboBox cmbVoices;
    private ModernSlider sldRate, sldVolume;
    private ModernButton btnTheme, btnFontSmaller, btnFontLarger, btnSpeak, btnPauseResume, btnStop, btnClearText, btnExportWav;
    private ModernButton btnDownload, btnRetry, btnExportTranscript, btnCopy, btnClearTranscript;
    private MicButton btnMic;
    private ToggleSwitch chkVoiceCommands;
    private TextBox txtDictation;
    private DataGridView gridTranscript;
    private DataGridViewTextBoxColumn colTime, colConfidence, colKind, colText;
    private Toast toast;
}
