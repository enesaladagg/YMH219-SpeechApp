using System.Globalization;
using System.Speech.Recognition;
using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>
/// SpeechRecognitionEngine sarmalayıcısı. Motor veya mikrofon yoksa uygulamayı düşürmek yerine
/// <see cref="IsAvailable"/> = false ve açıklayıcı <see cref="UnavailableReason"/> döndürür.
/// </summary>
public sealed class SpeechToTextService : IDisposable
{
    private SpeechRecognitionEngine? _engine;
    private Grammar? _commandGrammar;

    public bool IsAvailable => _engine is not null;
    public bool IsListening { get; private set; }
    public CultureInfo? Culture { get; private set; }
    public string UnavailableReason { get; private set; } = string.Empty;

    public event EventHandler<TranscriptEntry>? Recognized;
    public event EventHandler<int>? AudioLevelChanged;
    public event EventHandler? ListeningChanged;
    public event EventHandler<string>? Problem;

    /// <summary>
    /// Uygun tanıyıcıyı kurar ve mikrofonu sınar. Tekrar çağrılabilir ("Yeniden Dene").
    /// </summary>
    /// <param name="phrasesFor">Verilen kültür için komut ifadelerini döndüren işlev.</param>
    public bool Initialize(Func<CultureInfo, IReadOnlyCollection<string>> phrasesFor)
    {
        ReleaseEngine();
        UnavailableReason = string.Empty;

        try
        {
            var installed = SpeechRecognitionEngine.InstalledRecognizers();
            if (installed.Count == 0)
            {
                UnavailableReason =
                    "Windows konuşma tanıma paketi yüklü değil. Ayarlar > Saat ve dil > Dil ve bölge > " +
                    "English (United States) > Dil seçenekleri > Konuşma tanıma paketini yükleyin.";
                return false;
            }

            var errors = new List<string>();
            foreach (var culture in RecognizerSelector.Order(installed.Select(r => r.Culture), CultureInfo.CurrentUICulture))
            {
                SpeechRecognitionEngine? engine = null;
                try
                {
                    engine = new SpeechRecognitionEngine(installed.First(r => r.Culture.Name == culture.Name));
                    engine.LoadGrammar(new DictationGrammar());
                    var commandGrammar = LoadCommandGrammar(engine, culture, phrasesFor(culture));

                    if (!TryConnectMicrophone(engine))
                    {
                        engine.Dispose();
                        return false; // mikrofon yoksa başka kültür denemek sonucu değiştirmez
                    }
                    engine.SetInputToNull(); // dinleme başlayana kadar mikrofonu serbest bırak

                    engine.SpeechRecognized += OnSpeechRecognized;
                    engine.AudioLevelUpdated += OnAudioLevelUpdated;
                    engine.AudioSignalProblemOccurred += OnAudioSignalProblem;
                    engine.RecognizeCompleted += OnRecognizeCompleted;

                    _engine = engine;
                    _commandGrammar = commandGrammar;
                    Culture = culture;
                    return true;
                }
                catch (Exception ex)
                {
                    engine?.Dispose();
                    errors.Add($"{culture.Name}: {ex.Message}");
                }
            }

            UnavailableReason = "Yüklü tanıyıcıların hiçbiri başlatılamadı. " + string.Join(" | ", errors);
        }
        catch (Exception ex)
        {
            UnavailableReason = "Konuşma tanıma altyapısına erişilemedi: " + ex.Message;
        }

        return false;
    }

    public void Start()
    {
        if (_engine is null)
            throw new InvalidOperationException(UnavailableReason);
        if (IsListening) return;

        if (!TryConnectMicrophone(_engine))
            throw new InvalidOperationException(UnavailableReason);

        _engine.RecognizeAsync(RecognizeMode.Multiple); // sürekli dinleme
        SetListening(true);
    }

    public void Stop()
    {
        if (_engine is null || !IsListening) return;
        _engine.RecognizeAsyncCancel();
        // Arayüz RecognizeCompleted olayını beklemeden güncellensin.
        SetListening(false);
    }

    /// <summary>Sesli komut anahtarı kapalıyken komut dil bilgisini devre dışı bırakır.</summary>
    public void SetCommandsEnabled(bool enabled)
    {
        if (_commandGrammar is not null)
            _commandGrammar.Enabled = enabled;
    }

    private static Grammar? LoadCommandGrammar(SpeechRecognitionEngine engine, CultureInfo culture,
                                               IReadOnlyCollection<string> phrases)
    {
        if (phrases.Count == 0) return null;

        var builder = new GrammarBuilder { Culture = culture };
        builder.Append(new Choices(phrases.ToArray()));
        var grammar = new Grammar(builder) { Name = "VoiceCommands", Priority = 10 };
        engine.LoadGrammar(grammar);
        return grammar;
    }

    private bool TryConnectMicrophone(SpeechRecognitionEngine engine)
    {
        try
        {
            engine.SetInputToDefaultAudioDevice();
            return true;
        }
        catch (Exception ex)
        {
            UnavailableReason =
                "Mikrofon bulunamadı veya erişilemiyor. Mikrofonu takıp Windows Ayarlar > Gizlilik ve güvenlik > " +
                "Mikrofon iznini kontrol edin. Ayrıntı: " + ex.Message;
            return false;
        }
    }

    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        if (!IsListening) return;
        Recognized?.Invoke(this, new TranscriptEntry(DateTime.Now, e.Result.Text, e.Result.Confidence));
    }

    private void OnAudioLevelUpdated(object? sender, AudioLevelUpdatedEventArgs e) =>
        AudioLevelChanged?.Invoke(this, IsListening ? e.AudioLevel : 0);

    private void OnAudioSignalProblem(object? sender, AudioSignalProblemOccurredEventArgs e)
    {
        string? message = e.AudioSignalProblem switch
        {
            AudioSignalProblem.TooNoisy => "Ortam çok gürültülü.",
            AudioSignalProblem.TooSoft => "Ses çok kısık, mikrofona yaklaşın.",
            AudioSignalProblem.TooLoud => "Ses çok yüksek.",
            AudioSignalProblem.NoSignal => "Mikrofondan sinyal gelmiyor.",
            _ => null
        };
        if (message is not null && IsListening)
            Problem?.Invoke(this, message);
    }

    private void OnRecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        // Durdur → hemen Başlat yapıldıysa eski oturumun iptal bildirimi yeni oturumu kapatmasın.
        if (e.Cancelled) return;

        SetListening(false);
        if (e.Error is not null)
            Problem?.Invoke(this, "Dinleme hata ile sonlandı: " + e.Error.Message);
    }

    private void SetListening(bool listening)
    {
        if (IsListening == listening) return;
        IsListening = listening;
        ListeningChanged?.Invoke(this, EventArgs.Empty);
        if (!listening)
            AudioLevelChanged?.Invoke(this, 0);
    }

    private void ReleaseEngine()
    {
        if (_engine is null) return;

        _engine.SpeechRecognized -= OnSpeechRecognized;
        _engine.AudioLevelUpdated -= OnAudioLevelUpdated;
        _engine.AudioSignalProblemOccurred -= OnAudioSignalProblem;
        _engine.RecognizeCompleted -= OnRecognizeCompleted;
        _engine.RecognizeAsyncCancel();
        _engine.Dispose();
        _engine = null;
        _commandGrammar = null;
        IsListening = false;
        Culture = null;
    }

    public void Dispose() => ReleaseEngine();
}
