using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using Windows.Media.Core;
using Windows.Media.SpeechSynthesis;
using WinSynth = Windows.Media.SpeechSynthesis.SpeechSynthesizer;

namespace SpeechApp.Services.Tts;

/// <summary>
/// Windows OneCore sesleri (ör. Türkçe "Microsoft Tolga"). Bu sesleri System.Speech göremez.
/// Ses önce belleğe sentezlenir, NAudio ile çalınır; kelime zamanları bir zamanlayıcıyla izlenir.
/// Çevrimdışı çalışır.
/// </summary>
public sealed class OneCoreSpeechEngine : ISpeechEngine
{
    private sealed record Cue(TimeSpan Time, int Position, string Word);

    private readonly System.Windows.Forms.Timer _tracker = new() { Interval = 25 };
    private WaveOutEvent? _output;
    private WaveFileReader? _reader;
    private VolumeSampleProvider? _volumeProvider;
    private List<Cue> _cues = [];
    private string _text = string.Empty;
    private int _nextCue, _searchFrom, _generation;
    private float _volume = 1f;

    public OneCoreSpeechEngine() => _tracker.Tick += (_, _) => TrackWords();

    public string Id => "onecore";
    public TtsState State { get; private set; } = TtsState.Idle;

    public int Volume
    {
        set
        {
            _volume = Math.Clamp(value, 0, 100) / 100f;
            if (_volumeProvider is not null) _volumeProvider.Volume = _volume;
        }
    }

    public event EventHandler? StateChanged;
    public event EventHandler<WordSpokenEventArgs>? WordSpoken;
    public event EventHandler<Exception>? Failed;

    public IReadOnlyList<VoiceOption> GetVoices() =>
        WinSynth.AllVoices.Select(v => new VoiceOption(v.DisplayName, v.Language, Id)).ToList();

    public async void Speak(string text, VoiceOption voice, int rate)
    {
        Stop();
        int generation = ++_generation;
        SetState(TtsState.Speaking);
        try
        {
            var (audio, cues) = await SynthesizeAsync(text, voice, rate);
            if (generation != _generation) return; // bu arada durdurulmuş

            _text = text;
            _cues = cues;
            _nextCue = _searchFrom = 0;
            _reader = new WaveFileReader(audio);
            _volumeProvider = new VolumeSampleProvider(_reader.ToSampleProvider()) { Volume = _volume };
            _output = new WaveOutEvent { DesiredLatency = 120 };
            _output.Init(_volumeProvider);
            _output.PlaybackStopped += (_, e) => OnPlaybackStopped(generation, e.Exception);

            if (State == TtsState.Paused) return; // sentez sürerken duraklatıldı
            _output.Play();
            _tracker.Start();
        }
        catch (Exception ex)
        {
            if (generation != _generation) return;
            Release();
            SetState(TtsState.Idle);
            Failed?.Invoke(this, ex);
        }
    }

    private static async Task<(MemoryStream Audio, List<Cue> Cues)> SynthesizeAsync(string text, VoiceOption voice, int rate)
    {
        using var synthesizer = new WinSynth();
        synthesizer.Voice = WinSynth.AllVoices.First(v => v.DisplayName == voice.Name);
        // -10..+10 ölçeğini WinRT'nin 0.5x..3x konuşma hızına çevir.
        synthesizer.Options.SpeakingRate = rate < 0 ? 1 + rate * 0.05 : 1 + rate * 0.2;
        synthesizer.Options.IncludeWordBoundaryMetadata = true;

        using SpeechSynthesisStream stream = await synthesizer.SynthesizeTextToStreamAsync(text);
        var cues = stream.TimedMetadataTracks
            .SelectMany(track => track.Cues)
            .OfType<SpeechCue>()
            .Where(c => c.StartPositionInInput is not null && !string.IsNullOrEmpty(c.Text))
            .OrderBy(c => c.StartTime)
            .Select(c => new Cue(c.StartTime, c.StartPositionInInput!.Value, c.Text))
            .ToList();

        var memory = new MemoryStream();
        await stream.AsStreamForRead().CopyToAsync(memory);
        memory.Position = 0;
        return (memory, cues);
    }

    private void TrackWords()
    {
        if (_output is null) return;
        var played = TimeSpan.FromSeconds((double)_output.GetPosition() / _output.OutputWaveFormat.AverageBytesPerSecond);
        while (_nextCue < _cues.Count && _cues[_nextCue].Time <= played)
        {
            var cue = _cues[_nextCue++];
            if (WordLocator.Locate(_text, cue.Word, cue.Position, _searchFrom) is not { } r) continue;
            _searchFrom = r.Start + r.Length;
            WordSpoken?.Invoke(this, new WordSpokenEventArgs(r.Start, r.Length));
        }
    }

    public void Pause()
    {
        if (State != TtsState.Speaking) return;
        _output?.Pause();
        _tracker.Stop();
        SetState(TtsState.Paused);
    }

    public void Resume()
    {
        if (State != TtsState.Paused) return;
        SetState(TtsState.Speaking);
        if (_output is null) return; // sentez henüz bitmedi
        _output.Play();
        _tracker.Start();
    }

    public void Stop()
    {
        _generation++;
        Release();
        SetState(TtsState.Idle);
    }

    public async Task ExportToWaveAsync(string text, VoiceOption voice, int rate, int volume, string path)
    {
        var (audio, _) = await SynthesizeAsync(text, voice, rate);
        await Task.Run(() =>
        {
            using var reader = new WaveFileReader(audio);
            var scaled = new VolumeSampleProvider(reader.ToSampleProvider()) { Volume = Math.Clamp(volume, 0, 100) / 100f };
            WaveFileWriter.CreateWaveFile16(path, scaled);
        });
    }

    private void OnPlaybackStopped(int generation, Exception? error)
    {
        if (generation != _generation) return;
        Release();
        SetState(TtsState.Idle);
        if (error is not null) Failed?.Invoke(this, error);
    }

    private void Release()
    {
        _tracker.Stop();
        var output = _output;
        _output = null;
        output?.Dispose();
        _reader?.Dispose();
        _reader = null;
        _volumeProvider = null;
    }

    private void SetState(TtsState state)
    {
        if (State == state) return;
        State = state;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        StateChanged = null;
        Stop();
        _tracker.Dispose();
    }
}
