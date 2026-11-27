namespace SpeechApp.Services.Tts;

public enum TtsState { Idle, Speaking, Paused }

/// <summary>Okunmakta olan kelimenin kaynak metindeki yeri.</summary>
public sealed class WordSpokenEventArgs(int start, int length) : EventArgs
{
    public int Start { get; } = start;
    public int Length { get; } = length;
}

/// <summary>Seçilebilir bir ses ve onu çalan motor.</summary>
public sealed record VoiceOption(string Name, string CultureName, string EngineId)
{
    public string Language => CultureName.Split('-')[0].ToLowerInvariant();
    public override string ToString() => $"{Name.Replace(" Desktop", "")}  ·  {CultureName}";
}

/// <summary>Strategy deseni: her konuşma sentezi altyapısı bu arayüzü uygular.</summary>
public interface ISpeechEngine : IDisposable
{
    string Id { get; }
    TtsState State { get; }
    int Volume { set; }

    event EventHandler? StateChanged;
    event EventHandler<WordSpokenEventArgs>? WordSpoken;
    event EventHandler<Exception>? Failed;

    IReadOnlyList<VoiceOption> GetVoices();
    void Speak(string text, VoiceOption voice, int rate);
    void Pause();
    void Resume();
    void Stop();
    Task ExportToWaveAsync(string text, VoiceOption voice, int rate, int volume, string path);
}
