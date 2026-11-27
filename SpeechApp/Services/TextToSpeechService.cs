using System.Speech.Synthesis;

namespace SpeechApp.Services;

public enum TtsState { Idle, Speaking, Paused }

/// <summary>Okunmakta olan kelimenin kaynak metindeki yeri.</summary>
public sealed class WordSpokenEventArgs(int start, int length) : EventArgs
{
    public int Start { get; } = start;
    public int Length { get; } = length;
}

/// <summary>
/// SpeechSynthesizer için sarmalayıcı (wrapper). Arayüz, System.Speech ayrıntılarını bilmez;
/// yalnızca bu sınıfın yöntemlerini çağırır ve olaylarını dinler.
/// </summary>
public sealed class TextToSpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synthesizer = new();
    private Prompt? _currentPrompt;
    private string _currentText = string.Empty;
    private int _searchFrom;

    public TextToSpeechService()
    {
        _synthesizer.SetOutputToDefaultAudioDevice();
        _synthesizer.SpeakProgress += OnSpeakProgress;
        _synthesizer.SpeakCompleted += OnSpeakCompleted;
    }

    public TtsState State { get; private set; } = TtsState.Idle;

    public event EventHandler? StateChanged;
    public event EventHandler<WordSpokenEventArgs>? WordSpoken;
    public event EventHandler<Exception>? Failed;

    public int Rate
    {
        get => _synthesizer.Rate;
        set => _synthesizer.Rate = Math.Clamp(value, -10, 10);
    }

    public int Volume
    {
        get => _synthesizer.Volume;
        set => _synthesizer.Volume = Math.Clamp(value, 0, 100);
    }

    public string CurrentVoiceName => _synthesizer.Voice.Name;

    public IReadOnlyList<VoiceInfo> GetVoices() =>
        _synthesizer.GetInstalledVoices()
            .Where(v => v.Enabled)
            .Select(v => v.VoiceInfo)
            .ToList();

    public void SelectVoice(string name) => _synthesizer.SelectVoice(name);

    /// <summary>Metni arka planda (asenkron) okur; arayüz donmaz.</summary>
    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Okunacak metin boş.", nameof(text));

        Stop();
        _currentText = text;
        _searchFrom = 0;
        _currentPrompt = _synthesizer.SpeakAsync(text);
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

    /// <summary>
    /// Metni .wav dosyasına yazar. Ekrandaki okumayı etkilememek için ayrı bir sentezleyici
    /// kullanılır ve iş parçacığı havuzunda çalıştırılır.
    /// </summary>
    public Task ExportToWaveAsync(string text, string path)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Kaydedilecek metin boş.", nameof(text));

        string voice = CurrentVoiceName;
        int rate = Rate;
        int volume = Volume;

        return Task.Run(() =>
        {
            using var exporter = new SpeechSynthesizer();
            exporter.SelectVoice(voice);
            exporter.Rate = rate;
            exporter.Volume = volume;
            exporter.SetOutputToWaveFile(path);
            exporter.Speak(text);
            exporter.SetOutputToNull(); // dosyayı kapatır ve WAV başlığını tamamlar
        });
    }

    public static bool IsTurkish(VoiceInfo voice) =>
        voice.Culture.TwoLetterISOLanguageName.Equals("tr", StringComparison.OrdinalIgnoreCase);

    private void OnSpeakProgress(object? sender, SpeakProgressEventArgs e)
    {
        if (!ReferenceEquals(e.Prompt, _currentPrompt)) return;

        var range = WordLocator.Locate(_currentText, e.Text, e.CharacterPosition, _searchFrom);
        if (range is not { } r) return;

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
