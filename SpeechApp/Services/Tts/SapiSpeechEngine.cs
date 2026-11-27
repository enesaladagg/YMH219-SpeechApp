using System.Speech.Synthesis;

namespace SpeechApp.Services.Tts;

/// <summary>System.Speech (SAPI) tabanlı motor: Windows "Desktop" sesleri.</summary>
public sealed class SapiSpeechEngine : ISpeechEngine
{
    private readonly SpeechSynthesizer _synthesizer = new();
    private Prompt? _currentPrompt;
    private string _currentText = string.Empty;
    private int _searchFrom;

    public SapiSpeechEngine()
    {
        _synthesizer.SetOutputToDefaultAudioDevice();
        _synthesizer.SpeakProgress += OnSpeakProgress;
        _synthesizer.SpeakCompleted += OnSpeakCompleted;
    }

    public string Id => "sapi";
    public TtsState State { get; private set; } = TtsState.Idle;

    public int Volume { set => _synthesizer.Volume = Math.Clamp(value, 0, 100); }

    public event EventHandler? StateChanged;
    public event EventHandler<WordSpokenEventArgs>? WordSpoken;
    public event EventHandler<Exception>? Failed;

    public IReadOnlyList<VoiceOption> GetVoices() =>
        _synthesizer.GetInstalledVoices()
            .Where(v => v.Enabled)
            .Select(v => new VoiceOption(v.VoiceInfo.Name, v.VoiceInfo.Culture.Name, Id))
            .ToList();

    public void Speak(string text, VoiceOption voice, int rate)
    {
        Stop();
        _synthesizer.SelectVoice(voice.Name);
        _synthesizer.Rate = Math.Clamp(rate, -10, 10);
        _currentText = text;
        _searchFrom = 0;
        _currentPrompt = _synthesizer.SpeakAsync(text); // asenkron: arayüz donmaz
        SetState(TtsState.Speaking);
    }

    public void Pause()
    {
        if (State != TtsState.Speaking) return;
        _synthesizer.Pause();
        SetState(TtsState.Paused);
    }

    public void Resume()
    {
        if (State != TtsState.Paused) return;
        _synthesizer.Resume();
        SetState(TtsState.Speaking);
    }

    public void Stop()
    {
        // Eski prompt'tan gecikmeli gelen olaylar yok sayılsın diye önce referansı bırak.
        _currentPrompt = null;
        _synthesizer.SpeakAsyncCancelAll();
        // Duraklatılmış motor iptali işlemez ve Dispose'da kilitlenebilir; mutlaka devam ettir.
        if (State == TtsState.Paused)
            _synthesizer.Resume();
        SetState(TtsState.Idle);
    }

    public Task ExportToWaveAsync(string text, VoiceOption voice, int rate, int volume, string path) => Task.Run(() =>
    {
        // Ekrandaki okumayı etkilememek için ayrı bir sentezleyici kullanılır.
        using var exporter = new SpeechSynthesizer();
        exporter.SelectVoice(voice.Name);
        exporter.Rate = Math.Clamp(rate, -10, 10);
        exporter.Volume = Math.Clamp(volume, 0, 100);
        exporter.SetOutputToWaveFile(path);
        exporter.Speak(text);
        exporter.SetOutputToNull(); // dosyayı kapatır ve WAV başlığını tamamlar
    });

    private void OnSpeakProgress(object? sender, SpeakProgressEventArgs e)
    {
        if (!ReferenceEquals(e.Prompt, _currentPrompt)) return;
        if (WordLocator.Locate(_currentText, e.Text, e.CharacterPosition, _searchFrom) is not { } r) return;

        _searchFrom = r.Start + r.Length;
        WordSpoken?.Invoke(this, new WordSpokenEventArgs(r.Start, r.Length));
    }

    private void OnSpeakCompleted(object? sender, SpeakCompletedEventArgs e)
    {
        if (!ReferenceEquals(e.Prompt, _currentPrompt)) return;

        _currentPrompt = null;
        SetState(TtsState.Idle);
        if (e.Error is not null)
            Failed?.Invoke(this, e.Error);
    }

    private void SetState(TtsState state)
    {
        if (State == state) return;
        State = state;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        _synthesizer.SpeakProgress -= OnSpeakProgress;
        _synthesizer.SpeakCompleted -= OnSpeakCompleted;
        StateChanged = null;
        Stop();
        _synthesizer.Dispose();
    }
}
