using System.Globalization;
using System.Text;
using SpeechApp.Commands;
using SpeechApp.Models;
using SpeechApp.Services;
using SpeechApp.Services.Tts;
using SpeechApp.UI;

namespace SpeechApp;

public partial class MainForm : Form, IVoiceCommandTarget
{
    /// <summary>Bu güven skorunun altındaki komutlar yanlışlıkla çalışmasın diye yok sayılır.</summary>
    private const float CommandConfidenceThreshold = 0.55f;

    private readonly AppSettings _settings = AppSettings.Load();
    private readonly TextToSpeechService? _tts;
    private readonly SpeechToTextService _stt = new();
    private readonly VoiceCommandDispatcher _dispatcher;
    private readonly List<TranscriptEntry> _transcript = [];
    private readonly System.Windows.Forms.Timer _fadeIn = new() { Interval = 15 };

    private CancellationTokenSource? _download;
    private bool _hasHighlight, _exporting, _preparing;

    public MainForm()
    {
        Theme.Set(_settings.DarkTheme, _settings.Accent);
        InitializeComponent();

        _dispatcher = new VoiceCommandDispatcher(
        [
            new ClearScreenCommand(this),
            new ReadTextCommand(this),
            new StopListeningCommand(this)
        ]);

        try
        {
            _tts = new TextToSpeechService();
            cmbVoices.Items.AddRange(_tts.Voices.Cast<object>().ToArray());
            _tts.StateChanged += (_, _) => OnUi(UpdateTtsUi);
            _tts.WordSpoken += (_, e) => OnUi(() => HighlightWord(e.Start, e.Length));
            _tts.Failed += (_, ex) => OnUi(() => ShowError("Seslendirme sırasında hata oluştu.", ex));
        }
        catch (Exception ex)
        {
            _tts = null;
            lblVoiceInfo.Text = "Konuşma motoru kullanılamıyor: " + ex.Message;
        }

        _stt.Recognized += (_, entry) => OnUi(() => HandleRecognized(entry));
        _stt.PartialRecognized += (_, text) => OnUi(() => lblPartial.Text = text.Length > 0 ? text + " …" : "");
        _stt.AudioLevelChanged += (_, level) => OnUi(() => { vuMeter.Level = level; btnMic.Level = level; });
        _stt.ListeningChanged += (_, _) => OnUi(UpdateSttUi);
        _stt.Problem += (_, message) => OnUi(() => toast.Show(message, false));

        ApplySettings();
        _fadeIn.Tick += (_, _) =>
        {
            Opacity = Math.Min(1, Opacity + 0.08);
            if (Opacity >= 1) _fadeIn.Stop();
        };
    }

    private SpeechLanguage Language => LanguageCatalog.All[chipLanguage.SelectedIndex];

    private CultureInfo Culture => CultureInfo.GetCultureInfo(Language.CultureName);

    // ───────────────────────── Başlangıç ve görünüm ─────────────────────────

    private void ApplySettings()
    {
        chipLanguage.Items = LanguageCatalog.All.Select(l => l.Code.ToUpperInvariant()).ToArray();
        chipLanguage.SelectedIndex = LanguageCatalog.All.ToList().IndexOf(LanguageCatalog.Find(_settings.Language));
        swatches.SelectedIndex = Theme.AccentIndex;
        sldRate.Value = _settings.Rate;
        sldVolume.Value = _settings.Volume;
        UpdateSliderLabels();
        rtbText.Font = new Font("Segoe UI", Math.Clamp(_settings.FontSize, 10f, 24f));
        chkVoiceCommands.Checked = _settings.VoiceCommands;
        rtbText.Text = Language.SampleText;

        chipLanguage.SelectedIndexChanged += async (_, _) => await ChangeLanguageAsync();
        swatches.SelectedIndexChanged += (_, _) => ApplyTheme(Theme.Dark, swatches.SelectedIndex);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ApplyTheme(Theme.Dark, Theme.AccentIndex);
        Opacity = 0;
        _fadeIn.Start();
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        btnSpeak.Focus();
        await ChangeLanguageAsync();
    }

    private void ApplyTheme(bool dark, int accent)
    {
        Theme.Set(dark, accent);
        SuspendLayout();
        Theme.Apply(this);
        lblPartial.ForeColor = Theme.Colors.Accent;
        btnTheme.Glyph = dark ? "" : "";
        btnTheme.AccessibleName = dark ? "Açık temaya geç" : "Koyu temaya geç";
        rtbText.SelectAll();
        rtbText.SelectionColor = Theme.Colors.Text;
        rtbText.SelectionBackColor = Theme.Colors.Field;
        rtbText.Select(0, 0);
        _hasHighlight = false;
        ResumeLayout();
        if (IsHandleCreated) Theme.ApplyNative(this, rtbText, txtDictation, gridTranscript);
        Invalidate(true);
    }

    private void btnTheme_Click(object? sender, EventArgs e) => ApplyTheme(!Theme.Dark, Theme.AccentIndex);

    private async Task ChangeLanguageAsync()
    {
        var language = Language;
        _tts?.Stop();
        _download?.Cancel();

        // Kullanıcının kendi metnine dokunma; yalnızca örnek metni çevir.
        if (string.IsNullOrWhiteSpace(rtbText.Text) || LanguageCatalog.IsSample(rtbText.Text))
            rtbText.Text = language.SampleText;

        SelectVoiceFor(language);
        await InitializeRecognitionAsync();
    }

    private void SelectVoiceFor(SpeechLanguage language)
    {
        if (_tts is null) return;
        if (_tts.FindVoice(language.Code) is { } voice)
        {
            cmbVoices.SelectedItem = voice;
            lblVoiceInfo.Text = $"{language.DisplayName} sesi hazır.";
            return;
        }
        if (cmbVoices.SelectedIndex < 0) cmbVoices.SelectedIndex = 0;
        lblVoiceInfo.Text = $"{language.DisplayName} sesi yüklü değil: Ayarlar > Saat ve dil > Konuşma > Ses ekle.";
    }

    // ───────────────────────── Text-to-Speech ─────────────────────────

    private void cmbVoices_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_tts is not null && cmbVoices.SelectedItem is VoiceOption voice)
            _tts.Voice = voice;
    }

    private void sldRate_ValueChanged(object? sender, EventArgs e)
    {
        if (_tts is not null) _tts.Rate = sldRate.Value;
        UpdateSliderLabels();
    }

    private void sldVolume_ValueChanged(object? sender, EventArgs e)
    {
        if (_tts is not null) _tts.Volume = sldVolume.Value;
        UpdateSliderLabels();
    }

    private void UpdateSliderLabels()
    {
        lblRate.Text = $"Hız   {sldRate.Value:+0;-0;0}";
        lblVolume.Text = $"Ses düzeyi   %{sldVolume.Value}";
        if (_tts is null) return;
        _tts.Rate = sldRate.Value;
        _tts.Volume = sldVolume.Value;
    }

    private void btnFontSmaller_Click(object? sender, EventArgs e) => ResizeFont(-1);
    private void btnFontLarger_Click(object? sender, EventArgs e) => ResizeFont(+1);

    private void ResizeFont(int delta)
    {
        float size = Math.Clamp(rtbText.Font.Size + delta, 10f, 24f);
        rtbText.Font = new Font("Segoe UI", size);
    }

    private void rtbText_KeyDown(object? sender, KeyEventArgs e)
    {
        // Yapıştırılan metin biçimsiz gelsin; aksi halde başka renk/yazı tipi taşınır.
        bool paste = (e.Control && e.KeyCode == Keys.V) || (e.Shift && e.KeyCode == Keys.Insert);
        if (!paste || rtbText.ReadOnly || !Clipboard.ContainsText()) return;
        rtbText.SelectedText = Clipboard.GetText();
        e.SuppressKeyPress = true;
    }

    private void btnSpeak_Click(object? sender, EventArgs e) => SpeakText(rtbText.Text);

    private void SpeakText(string text)
    {
        if (_tts is null) return;
        if (string.IsNullOrWhiteSpace(text))
        {
            toast.Show("Okunacak metin yok. Önce bir şeyler yazın.", false);
            return;
        }

        try
        {
            _tts.Stop();
            // Vurgu konumları ekrandaki metne göre hesaplandığı için okunan metin kutuda olmalı.
            if (rtbText.Text != text) rtbText.Text = text;
            ClearHighlight();
            _tts.Speak(rtbText.Text);
        }
        catch (Exception ex)
        {
            _tts.Stop();
            ShowError("Metin seslendirilemedi. Ses çıkış aygıtını kontrol edin.", ex);
        }
    }

    private void btnPauseResume_Click(object? sender, EventArgs e)
    {
        if (_tts?.State == TtsState.Speaking) _tts.Pause();
        else if (_tts?.State == TtsState.Paused) _tts.Resume();
    }

    private void btnStop_Click(object? sender, EventArgs e) => _tts?.Stop();

    private void btnClearText_Click(object? sender, EventArgs e)
    {
        _tts?.Stop();
        rtbText.Clear();
        _hasHighlight = false;
        rtbText.Focus();
        SetStatus("Metin temizlendi.");
    }

    private async void btnExportWav_Click(object? sender, EventArgs e)
    {
        if (_tts is null) return;
        string text = rtbText.Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            toast.Show("Kaydedilecek metin yok.", false);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "WAV ses dosyası (*.wav)|*.wav",
            FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmmss}.wav"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        _exporting = true;
        UpdateTtsUi();
        SetStatus("WAV dosyası oluşturuluyor…");
        try
        {
            await _tts.ExportToWaveAsync(text, dialog.FileName);
            toast.Show("WAV kaydedildi: " + Path.GetFileName(dialog.FileName));
        }
        catch (Exception ex)
        {
            ShowError("WAV dosyası kaydedilemedi.", ex);
        }
        finally
        {
            _exporting = false;
            UpdateTtsUi();
        }
    }

    private void HighlightWord(int start, int length)
    {
        if (_tts is null || _tts.State == TtsState.Idle || start + length > rtbText.TextLength) return;

        ClearHighlight();
        rtbText.Select(start, length);
        rtbText.SelectionBackColor = Color.Yellow;
        rtbText.SelectionColor = Color.Black;
        rtbText.ScrollToCaret();
        rtbText.Select(start + length, 0);
        _hasHighlight = true;
        progressReading.Value = (float)(start + length) / Math.Max(1, rtbText.TextLength);
    }

    private void ClearHighlight()
    {
        if (!_hasHighlight) return;

        int caret = rtbText.SelectionStart;
        rtbText.SelectAll();
        rtbText.SelectionBackColor = Theme.Colors.Field;
        rtbText.SelectionColor = Theme.Colors.Text;
        rtbText.Select(Math.Min(caret, rtbText.TextLength), 0);
        _hasHighlight = false;
    }

    private void UpdateTtsUi()
    {
        var state = _tts?.State ?? TtsState.Idle;
        bool ready = _tts is not null;
        bool idle = state == TtsState.Idle;

        if (idle)
        {
            ClearHighlight();
            progressReading.Value = 0;
        }

        btnSpeak.Enabled = ready && idle;
        btnPauseResume.Enabled = ready && !idle;
        btnPauseResume.Text = state == TtsState.Paused ? "Devam Et" : "Duraklat";
        btnPauseResume.Glyph = state == TtsState.Paused ? "" : "";
        btnStop.Enabled = ready && !idle;
        btnExportWav.Enabled = ready && idle && !_exporting;
        cmbVoices.Enabled = ready && idle;
        rtbText.ReadOnly = !idle; // okuma sırasında metin değişirse vurgu konumları kayar
        rtbText.BackColor = Theme.Colors.Field;

        (pillTts.Text, pillTts.State) = state switch
        {
            TtsState.Speaking => ("OKUNUYOR", PillState.Active),
            TtsState.Paused => ("DURAKLATILDI", PillState.Waiting),
            _ when !ready => ("KULLANILAMIYOR", PillState.Error),
            _ => ("Beklemede", PillState.Idle)
        };
        vizTts.Mode = state == TtsState.Speaking ? VisualizerMode.Speaking : VisualizerMode.Idle;

        SetStatus(state switch
        {
            TtsState.Speaking => "Metin okunuyor…",
            TtsState.Paused => "Okuma duraklatıldı.",
            _ => "Hazır.   F5 oku · F6 duraklat · Esc durdur · Ctrl+M mikrofon"
        });
    }

    // ───────────────────────── Speech-to-Text ─────────────────────────

    private async Task InitializeRecognitionAsync()
    {
        var language = Language;
        _preparing = true;
        lblSttInfo.Text = $"{language.DisplayName} tanıma motoru hazırlanıyor…";
        UpdateSttUi();

        await _stt.SetLanguageAsync(language, _dispatcher.GetPhrases(Culture));
        if (IsDisposed || language != Language) return; // bu arada dil değişmiş

        _preparing = false;
        if (_stt.IsAvailable)
        {
            _stt.SetCommandsEnabled(chkVoiceCommands.Checked);
            var phrases = string.Join("  ·  ", _dispatcher.GetPhrases(Culture).Select(p => $"“{p}”"));
            lblSttInfo.Text = $"{language.DisplayName}  ·  {_stt.EngineName}  ·  çevrimdışı\n{phrases}";
        }
        else
        {
            lblSttInfo.Text = _stt.UnavailableReason;
        }
        UpdateSttUi();
        UpdateTtsUi();
    }

    private async void btnRetry_Click(object? sender, EventArgs e) => await InitializeRecognitionAsync();

    private async void btnDownload_Click(object? sender, EventArgs e)
    {
        var language = Language;
        var download = new CancellationTokenSource();
        _download = download;
        btnDownload.Enabled = false;
        var progress = new Progress<int>(percent =>
        {
            if (download.IsCancellationRequested) return;
            progressDownload.Value = percent / 100f;
            lblSttInfo.Text = $"{language.DisplayName} modeli indiriliyor… %{percent}";
        });
        progressDownload.Visible = true;

        try
        {
            await _stt.DownloadModelAsync(language, progress, download.Token);
            download.Cancel(); // gecikmeli ilerleme bildirimleri metni ezmesin
            toast.Show($"{language.DisplayName} modeli kuruldu.");
            if (language == Language) await InitializeRecognitionAsync();
        }
        catch (OperationCanceledException) when (download.IsCancellationRequested)
        {
            // Dil değiştirildi veya pencere kapatıldı.
        }
        catch (Exception ex)
        {
            ShowError("Model indirilemedi. İnternet bağlantınızı kontrol edin.", ex);
        }
        finally
        {
            if (!IsDisposed)
            {
                progressDownload.Visible = false;
                progressDownload.Value = 0;
                btnDownload.Enabled = true;
                if (_download == download) _download = null;
            }
            download.Dispose();
        }
    }

    private void btnMic_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_stt.IsListening) _stt.Stop();
            else if (_stt.IsAvailable) _stt.Start();
        }
        catch (Exception ex)
        {
            ShowError("Dinleme başlatılamadı.", ex);
        }
    }

    private void chkVoiceCommands_CheckedChanged(object? sender, EventArgs e)
    {
        _stt.SetCommandsEnabled(chkVoiceCommands.Checked);
        SetStatus(chkVoiceCommands.Checked ? "Sesli komutlar açık." : "Sesli komutlar kapalı.");
    }

    private void HandleRecognized(TranscriptEntry entry)
    {
        var command = chkVoiceCommands.Checked ? _dispatcher.Find(entry.Text, Culture) : null;

        if (command is not null)
        {
            if (entry.Confidence < CommandConfidenceThreshold)
            {
                toast.Show($"Komut net anlaşılamadı ({entry.ConfidenceText}): {command.Name}", false);
                return;
            }
            if (!command.CanExecute()) return;

            AddTranscript(entry with { IsCommand = true });
            command.Execute();
            toast.Show("Sesli komut: " + command.Name);
            return;
        }

        // Uygulamanın kendi sesi mikrofondan tekrar yazıya dökülmesin.
        if (IsSpeaking) return;

        txtDictation.AppendText(entry.Text + " ");
        AddTranscript(entry);
    }

    private void AddTranscript(TranscriptEntry entry)
    {
        _transcript.Add(entry);
        int row = gridTranscript.Rows.Add(entry.TimeText, entry.ConfidenceText, entry.KindText, entry.Text);
        gridTranscript.FirstDisplayedScrollingRowIndex = row;
        gridTranscript.ClearSelection();
        btnExportTranscript.Enabled = btnCopy.Enabled = true;
    }

    private void btnCopy_Click(object? sender, EventArgs e)
    {
        string text = txtDictation.Text.Length > 0
            ? txtDictation.Text
            : string.Join(Environment.NewLine, _transcript.Select(t => t.ToLine()));
        if (text.Length == 0) return;
        try
        {
            Clipboard.SetText(text);
            toast.Show("Panoya kopyalandı.");
        }
        catch (System.Runtime.InteropServices.ExternalException ex)
        {
            ShowError("Pano başka bir uygulama tarafından kullanılıyor.", ex);
        }
    }

    private void btnClearTranscript_Click(object? sender, EventArgs e)
    {
        txtDictation.Clear();
        _transcript.Clear();
        gridTranscript.Rows.Clear();
        btnExportTranscript.Enabled = btnCopy.Enabled = false;
        SetStatus("Transkript temizlendi.");
    }

    private void btnExportTranscript_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"transkript_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            File.WriteAllLines(dialog.FileName, _transcript.Select(t => t.ToLine()), Encoding.UTF8);
            toast.Show("Transkript kaydedildi: " + Path.GetFileName(dialog.FileName));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError("Transkript kaydedilemedi.", ex);
        }
    }

    private void UpdateSttUi()
    {
        bool available = _stt.IsAvailable && !_preparing;
        bool listening = _stt.IsListening;

        btnMic.Enabled = available;
        btnMic.Listening = listening;
        chkVoiceCommands.Enabled = available;
        // İndirme düğmesi varken aynı yeri paylaşır; model yoksa indirme zaten yeniden dener.
        btnRetry.Visible = !available && !_preparing && !_stt.CanDownloadModel;
        btnDownload.Visible = _stt.CanDownloadModel && !_preparing;
        vuMeter.Mode = listening ? VisualizerMode.Listening : VisualizerMode.Idle;
        if (!listening) lblPartial.Text = "";

        (pillStt.Text, pillStt.State) =
            _preparing ? ("Hazırlanıyor", PillState.Waiting)
            : !available ? ("KULLANILAMIYOR", PillState.Error)
            : listening ? ("DİNLİYOR", PillState.Active)
            : ("Beklemede", PillState.Idle);

        if (listening) SetStatus("Mikrofon dinleniyor… Konuşabilirsiniz.");
        else if (available) SetStatus("Dinlemek için mikrofon düğmesine basın (Ctrl+M).");
    }

    // ───────────────────────── IVoiceCommandTarget ─────────────────────────

    public bool IsSpeaking => _tts is not null && _tts.State != TtsState.Idle;

    public void ClearScreen()
    {
        // Metin alanları temizlenir; zaman damgalı kayıt listesi yanlışlıkla silinmesin diye korunur.
        _tts?.Stop();
        rtbText.Clear();
        _hasHighlight = false;
        txtDictation.Clear();
    }

    public void ReadText() =>
        SpeakText(string.IsNullOrWhiteSpace(rtbText.Text) ? txtDictation.Text : rtbText.Text);

    public void StopListening() => _stt.Stop();

    // ───────────────────────── Ortak ─────────────────────────

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F5: btnSpeak.PerformClick(); return true;
            case Keys.F6: btnPauseResume.PerformClick(); return true;
            case Keys.Escape when !cmbVoices.DroppedDown: btnStop.PerformClick(); return true;
            case Keys.Control | Keys.M: btnMic.PerformClick(); return true;
            default: return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    /// <summary>Ses olayları arayüz dışı bir iş parçacığından gelirse UI iş parçacığına aktarır.</summary>
    private void OnUi(Action action)
    {
        if (IsDisposed || Disposing || !IsHandleCreated) return;
        if (InvokeRequired) BeginInvoke(action);
        else action();
    }

    private void SetStatus(string message) => lblStatus.Text = message;

    private void ShowError(string message, Exception ex)
    {
        SetStatus(message);
        MessageBox.Show(this, $"{message}\n\nAyrıntı: {ex.Message}", "Hata",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_exporting && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            toast.Show("WAV kaydı bitmeden kapatılamaz, lütfen bekleyin.", false);
            return;
        }
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _settings.DarkTheme = Theme.Dark;
        _settings.Accent = Theme.AccentIndex;
        _settings.Language = Language.Code;
        _settings.Rate = sldRate.Value;
        _settings.Volume = sldVolume.Value;
        _settings.FontSize = rtbText.Font.Size;
        _settings.VoiceCommands = chkVoiceCommands.Checked;
        _settings.Save();

        _download?.Cancel();
        _fadeIn.Dispose();
        _stt.Dispose();
        _tts?.Dispose();
        base.OnFormClosed(e);
    }
}
