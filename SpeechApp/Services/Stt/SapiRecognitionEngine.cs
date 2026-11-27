using System.Speech.Recognition;
using SpeechApp.Models;

namespace SpeechApp.Services.Stt;

/// <summary>
/// System.Speech (SAPI) tanıma motoru. Vosk modeli yoksa ve Windows'ta o dilin tanıma paketi
/// kuruluysa kullanılır.
/// </summary>
public sealed class SapiRecognitionEngine : IRecognitionEngine
{
    private readonly SpeechRecognitionEngine _engine;
    private Grammar? _commandGrammar;
    private bool _listening;

    private SapiRecognitionEngine(SpeechRecognitionEngine engine)
    {
        _engine = engine;
        engine.SpeechRecognized += (_, e) =>
        {
            PartialRecognized?.Invoke(this, string.Empty);
            Recognized?.Invoke(this, new TranscriptEntry(DateTime.Now, e.Result.Text, e.Result.Confidence));
        };
        engine.SpeechHypothesized += (_, e) => PartialRecognized?.Invoke(this, e.Result.Text);
        engine.AudioLevelUpdated += (_, e) => AudioLevelChanged?.Invoke(this, _listening ? e.AudioLevel : 0);
        engine.AudioSignalProblemOccurred += (_, e) =>
        {
            if (_listening && e.AudioSignalProblem == AudioSignalProblem.NoSignal)
                Problem?.Invoke(this, "Mikrofondan sinyal gelmiyor.");
        };
        engine.RecognizeCompleted += (_, e) =>
        {
            if (e.Cancelled || e.Error is null) return;
            Problem?.Invoke(this, "Dinleme hata ile sonlandı: " + e.Error.Message);
            Faulted?.Invoke(this, EventArgs.Empty);
        };
    }

    public string Name => "Windows System.Speech";

    public event EventHandler<TranscriptEntry>? Recognized;
    public event EventHandler<string>? PartialRecognized;
    public event EventHandler<int>? AudioLevelChanged;
    public event EventHandler<string>? Problem;
    public event EventHandler? Faulted;

    /// <summary>Dile uygun yüklü tanıyıcı yoksa null döner.</summary>
    public static SapiRecognitionEngine? TryCreate(string language, IReadOnlyCollection<string> phrases)
    {
        var info = SpeechRecognitionEngine.InstalledRecognizers()
            .FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == language);
        if (info is null) return null;

        var engine = new SpeechRecognitionEngine(info);
        var wrapper = new SapiRecognitionEngine(engine);
        engine.LoadGrammar(new DictationGrammar());

        if (phrases.Count > 0)
        {
            var builder = new GrammarBuilder { Culture = info.Culture };
            builder.Append(new Choices(phrases.ToArray()));
            wrapper._commandGrammar = new Grammar(builder) { Priority = 10 };
            engine.LoadGrammar(wrapper._commandGrammar);
        }
        return wrapper;
    }

    public void Start()
    {
        if (_listening) return;
        _engine.SetInputToDefaultAudioDevice();
        _engine.RecognizeAsync(RecognizeMode.Multiple);
        _listening = true;
    }

    public void Stop()
    {
        if (!_listening) return;
        _listening = false;
        _engine.RecognizeAsyncCancel();
        AudioLevelChanged?.Invoke(this, 0);
    }

    public void SetCommandsEnabled(bool enabled)
    {
        if (_commandGrammar is not null) _commandGrammar.Enabled = enabled;
    }

    public void Dispose()
    {
        Stop();
        _engine.Dispose();
    }
}
