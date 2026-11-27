using SpeechApp.Services.Tts;

namespace SpeechApp.Services;

/// <summary>
/// Facade: arayüz hangi motorun (SAPI veya OneCore) çalıştığını bilmez; çağrılar seçilen sesin motoruna yönlendirilir.
/// </summary>
public sealed class TextToSpeechService : IDisposable
{
    private readonly List<ISpeechEngine> _engines = [];
    private ISpeechEngine? _active;
    private int _volume = 100;

    public TextToSpeechService()
    {
        TryAdd(() => new OneCoreSpeechEngine());
        TryAdd(() => new SapiSpeechEngine());
        Voices = _engines.SelectMany(SafeVoices).ToList();
        if (Voices.Count == 0)
            throw new InvalidOperationException("Sistemde kullanılabilir ses paketi yok.");
        Voice = Voices[0];
    }

    public IReadOnlyList<VoiceOption> Voices { get; }
    public VoiceOption Voice { get; set; }
    public int Rate { get; set; }
    public TtsState State => _active?.State ?? TtsState.Idle;

    public int Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0, 100);
            foreach (var engine in _engines) engine.Volume = _volume;
        }
    }

    public event EventHandler? StateChanged;
    public event EventHandler<WordSpokenEventArgs>? WordSpoken;
    public event EventHandler<Exception>? Failed;

    /// <summary>Verilen dilde yüklü ilk ses; yoksa null.</summary>
    public VoiceOption? FindVoice(string language) => Voices.FirstOrDefault(v => v.Language == language);

    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Okunacak metin boş.", nameof(text));

        Stop();
        _active = EngineOf(Voice);
        _active.Speak(text, Voice, Rate);
    }

    public void Pause() => _active?.Pause();
    public void Resume() => _active?.Resume();
    public void Stop() => _active?.Stop();

    public Task ExportToWaveAsync(string text, string path)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Kaydedilecek metin boş.", nameof(text));
        return EngineOf(Voice).ExportToWaveAsync(text, Voice, Rate, Volume, path);
    }

    private ISpeechEngine EngineOf(VoiceOption voice) => _engines.First(e => e.Id == voice.EngineId);

    private void TryAdd(Func<ISpeechEngine> factory)
    {
        try
        {
            var engine = factory();
            engine.StateChanged += (_, e) => StateChanged?.Invoke(this, e);
            engine.WordSpoken += (_, e) => WordSpoken?.Invoke(this, e);
            engine.Failed += (_, e) => Failed?.Invoke(this, e);
            _engines.Add(engine);
        }
        catch (Exception)
        {
            // Bir motor açılamazsa diğeriyle devam edilir.
        }
    }

    private static IReadOnlyList<VoiceOption> SafeVoices(ISpeechEngine engine)
    {
        try { return engine.GetVoices(); }
        catch (Exception) { return []; }
    }

    public void Dispose()
    {
        StateChanged = null;
        foreach (var engine in _engines) engine.Dispose();
    }
}
