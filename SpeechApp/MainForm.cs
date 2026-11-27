using System.Speech.Synthesis;
using System.Text;
using SpeechApp.Commands;
using SpeechApp.Models;
using SpeechApp.Services;

namespace SpeechApp;

public partial class MainForm : Form, IVoiceCommandTarget
{
    /// <summary>Bu güven skorunun altındaki komutlar yanlışlıkla çalışmasın diye yok sayılır.</summary>
    private const float CommandConfidenceThreshold = 0.55f;

    private readonly TextToSpeechService? _tts;
    private readonly SpeechToTextService _stt = new();
    private readonly VoiceCommandDispatcher _dispatcher;
    private readonly List<TranscriptEntry> _transcript = [];

    private bool _hasHighlight;
    private bool _exporting;

    public MainForm()
    {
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
            LoadVoices();
            _tts.StateChanged += (_, _) => OnUi(UpdateTtsUi);
            _tts.WordSpoken += (_, e) => OnUi(() => HighlightWord(e.Start, e.Length));
            _tts.Failed += (_, ex) => OnUi(() => ShowError("Seslendirme sırasında hata oluştu.", ex));
        }
        catch (Exception ex)
        {
            _tts?.Dispose();
            _tts = null;
            lblVoiceInfo.Text = "Konuşma motoru kullanılamıyor: " + ex.Message;
        }

        _stt.Recognized += (_, entry) => OnUi(() => HandleRecognized(entry));
        _stt.AudioLevelChanged += (_, level) => OnUi(() => prgAudioLevel.Value = Math.Clamp(level, 0, 100));
        _stt.ListeningChanged += (_, _) => OnUi(UpdateSttUi);
        _stt.Problem += (_, message) => OnUi(() => SetStatus("Mikrofon uyarısı: " + message));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        UpdateTtsUi();
        InitializeRecognition();
        SetStatus(_tts is null ? "Konuşma motoru bulunamadı." : "Hazır.");
    }

    // ───────────────────────── Text-to-Speech ─────────────────────────

    private sealed record VoiceItem(VoiceInfo Voice)
    {
        public override string ToString() => $"{Voice.Name} ({Voice.Culture.Name})";
    }

    private void LoadVoices()
    {
        var voices = _tts!.GetVoices().ToList();
        if (voices.Count == 0)
            throw new InvalidOperationException("Sistemde yüklü ses paketi yok.");

        cmbVoices.Items.AddRange(voices.Select(v => (object)new VoiceItem(v)).ToArray());

        // Varsa Türkçe sesi, yoksa motorun varsayılanını seç.
        var preferred = voices.FirstOrDefault(TextToSpeechService.IsTurkish)
                        ?? voices.FirstOrDefault(v => v.Name == _tts.CurrentVoiceName)
                        ?? voices[0];
        cmbVoices.SelectedIndex = voices.IndexOf(preferred);

        lblVoiceInfo.Text = voices.Any(TextToSpeechService.IsTurkish)
            ? $"{voices.Count} ses paketi bulundu."
            : "Türkçe ses paketi yok: Türkçe metin yabancı aksanla okunur.";
    }

    private void cmbVoices_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_tts is null || cmbVoices.SelectedItem is not VoiceItem item) return;
        try
        {
            _tts.SelectVoice(item.Voice.Name);
        }
        catch (Exception ex)
        {
            ShowError("Ses seçilemedi.", ex);
        }
    }

    private void trkRate_ValueChanged(object? sender, EventArgs e)
    {
        lblRate.Text = $"Hız: {trkRate.Value}";
        if (_tts is not null) _tts.Rate = trkRate.Value;
    }

    private void trkVolume_ValueChanged(object? sender, EventArgs e)
    {
        lblVolume.Text = $"Ses düzeyi: {trkVolume.Value}";
        if (_tts is not null) _tts.Volume = trkVolume.Value;
    }

    private void btnSpeak_Click(object? sender, EventArgs e) => SpeakText(rtbText.Text);

    private void SpeakText(string text)
    {
        if (_tts is null) return;
        if (string.IsNullOrWhiteSpace(text))
        {
            SetStatus("Okunacak metin yok. Önce bir şeyler yazın.");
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
            SetStatus("Kaydedilecek metin yok.");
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
        string result = "WAV kaydedildi: " + dialog.FileName;
        try
        {
            await _tts.ExportToWaveAsync(text, dialog.FileName);
        }
        catch (Exception ex)
        {
            result = "WAV dosyası kaydedilemedi.";
            ShowError(result, ex);
        }
        finally
        {
            _exporting = false;
            UpdateTtsUi();
        }
        SetStatus(result);
    }

    private void HighlightWord(int start, int length)
    {
        if (_tts is null || _tts.State == TtsState.Idle || start + length > rtbText.TextLength) return;

        ClearHighlight();
        rtbText.Select(start, length);
        rtbText.SelectionBackColor = Color.Yellow;
        rtbText.ScrollToCaret();
        rtbText.Select(start + length, 0);
        _hasHighlight = true;
    }

    private void ClearHighlight()
    {
        if (!_hasHighlight) return;

        int caret = rtbText.SelectionStart;
        rtbText.SelectAll();
        rtbText.SelectionBackColor = rtbText.BackColor;
        rtbText.Select(Math.Min(caret, rtbText.TextLength), 0);
        _hasHighlight = false;
    }

    private void UpdateTtsUi()
    {
        var state = _tts?.State ?? TtsState.Idle;
        bool ready = _tts is not null;
        bool idle = state == TtsState.Idle;

        if (idle) ClearHighlight();

        btnSpeak.Enabled = ready && idle;
        btnPauseResume.Enabled = ready && !idle;
        btnPauseResume.Text = state == TtsState.Paused ? "▶ Devam Et" : "⏸ Duraklat";
        btnStop.Enabled = ready && !idle;
        btnExportWav.Enabled = ready && idle && !_exporting;
        cmbVoices.Enabled = ready && idle;
        rtbText.ReadOnly = !idle; // okuma sırasında metin değişirse vurgu konumları kayar
        rtbText.BackColor = Color.White;

        (lblTtsState.Text, lblTtsState.BackColor) = state switch
        {
            TtsState.Speaking => ("🔊 OKUNUYOR", Color.FromArgb(198, 239, 206)),
            TtsState.Paused => ("⏸ DURAKLATILDI", Color.FromArgb(255, 235, 156)),
            _ when !ready => ("✖ KULLANILAMIYOR", Color.FromArgb(255, 199, 206)),
            _ => ("● Beklemede", Color.FromArgb(230, 230, 230))
        };

        SetStatus(state switch
        {
            TtsState.Speaking => "Metin okunuyor…",
            TtsState.Paused => "Okuma duraklatıldı.",
            _ => "Hazır."
        });
    }

    // ───────────────────────── Speech-to-Text ─────────────────────────

    private void InitializeRecognition()
    {
        if (_stt.Initialize(_dispatcher.GetPhrases))
        {
            var culture = _stt.Culture!;
            _stt.SetCommandsEnabled(chkVoiceCommands.Checked);
            var phrases = string.Join(" · ", _dispatcher.GetPhrases(culture).Select(p => $"\"{p}\""));
            lblSttInfo.Text = $"Tanıma dili: {culture.DisplayName}\nKomutlar: {phrases}";
        }
        else
        {
            lblSttInfo.Text = "Konuşma tanıma devre dışı. " + _stt.UnavailableReason;
        }
        UpdateSttUi();
    }

    private void btnRetry_Click(object? sender, EventArgs e)
    {
        InitializeRecognition();
        SetStatus(_stt.IsAvailable ? "Konuşma tanıma hazır." : "Konuşma tanıma hâlâ kullanılamıyor.");
    }

    private void btnStartListening_Click(object? sender, EventArgs e)
    {
        try
        {
            _stt.Start();
        }
        catch (Exception ex)
        {
            ShowError("Dinleme başlatılamadı.", ex);
        }
    }

    private void btnStopListening_Click(object? sender, EventArgs e) => _stt.Stop();

    private void chkVoiceCommands_CheckedChanged(object? sender, EventArgs e)
    {
        _stt.SetCommandsEnabled(chkVoiceCommands.Checked);
        SetStatus(chkVoiceCommands.Checked ? "Sesli komutlar açık." : "Sesli komutlar kapalı.");
    }

    private void HandleRecognized(TranscriptEntry entry)
    {
        var command = chkVoiceCommands.Checked && _stt.Culture is { } culture
            ? _dispatcher.Find(entry.Text, culture)
            : null;

        if (command is not null)
        {
            if (entry.Confidence < CommandConfidenceThreshold)
            {
                SetStatus($"Komut net anlaşılamadı ({entry.ConfidenceText}): {command.Name}");
                return;
            }
            if (!command.CanExecute()) return;

            AddTranscript(entry with { IsCommand = true });
            command.Execute();
            SetStatus("Sesli komut çalıştırıldı: " + command.Name);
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
        var item = new ListViewItem([entry.TimeText, entry.ConfidenceText, entry.KindText, entry.Text]);
        lvTranscript.Items.Add(item);
        item.EnsureVisible();
        btnExportTranscript.Enabled = true;
    }

    private void btnClearTranscript_Click(object? sender, EventArgs e)
    {
        txtDictation.Clear();
        _transcript.Clear();
        lvTranscript.Items.Clear();
        btnExportTranscript.Enabled = false;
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
            SetStatus("Transkript kaydedildi: " + dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError("Transkript kaydedilemedi.", ex);
        }
    }

    private void UpdateSttUi()
    {
        bool available = _stt.IsAvailable;
        bool listening = _stt.IsListening;

        btnStartListening.Enabled = available && !listening;
        btnStopListening.Enabled = available && listening;
        chkVoiceCommands.Enabled = available;
        btnRetry.Visible = !available;

        (lblSttState.Text, lblSttState.BackColor) =
            !available ? ("✖ KULLANILAMIYOR", Color.FromArgb(255, 199, 206))
            : listening ? ("🎙 DİNLİYOR", Color.FromArgb(198, 239, 206))
            : ("● Beklemede", Color.FromArgb(230, 230, 230));

        if (listening) SetStatus("Mikrofon dinleniyor…");
        else if (available) SetStatus("Dinleme durduruldu.");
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

    /// <summary>Ses olayları arayüz dışı bir iş parçacığından gelirse UI iş parçacığına aktarır.</summary>
    private void OnUi(Action action)
    {
        if (IsDisposed || Disposing) return;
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
            SetStatus("WAV kaydı bitmeden kapatılamaz, lütfen bekleyin.");
            return;
        }
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _stt.Dispose();
        _tts?.Dispose();
        base.OnFormClosed(e);
    }
}
