using NAudio.Wave;
using SpeechApp.Models;
using SpeechApp.Services.Stt;

namespace SpeechApp.Services;

/// <summary>
/// Facade + basit fabrika: dile uygun tanıma motorunu seçer (önce Vosk, yoksa Windows tanıyıcısı).
/// Motor veya mikrofon yoksa uygulamayı düşürmek yerine <see cref="UnavailableReason"/> doldurur.
/// </summary>
public sealed class SpeechToTextService : IDisposable
{
    private readonly VoskModelManager _models = new();
    private IRecognitionEngine? _engine;
    private int _generation;

    public bool IsAvailable => _engine is not null;
    public bool IsListening { get; private set; }
    public bool CanDownloadModel { get; private set; }
    public string EngineName => _engine?.Name ?? "-";
    public string UnavailableReason { get; private set; } = string.Empty;

    public event EventHandler<TranscriptEntry>? Recognized;
    public event EventHandler<string>? PartialRecognized;
    public event EventHandler<int>? AudioLevelChanged;
    public event EventHandler? ListeningChanged;
    public event EventHandler<string>? Problem;

    /// <summary>Seçilen dil için motoru hazırlar. Arka arkaya çağrılırsa yalnızca sonuncusu geçerli olur.</summary>
    public async Task SetLanguageAsync(SpeechLanguage language, IReadOnlyCollection<string> phrases)
    {
        int generation = ++_generation;
        ReleaseEngine();
        UnavailableReason = string.Empty;
        CanDownloadModel = false;

        try
        {
            if (WaveInEvent.DeviceCount == 0)
            {
                UnavailableReason = "Mikrofon bulunamadı. Mikrofonu takıp Yeniden Dene'ye basın.";
                return;
            }

            IRecognitionEngine? engine;
            if (VoskModelManager.IsInstalled(language))
            {
                var model = await _models.LoadAsync(language);
                if (generation != _generation) return;
                engine = new VoskRecognitionEngine(model);
            }
            else
            {
                CanDownloadModel = true;
                engine = SapiRecognitionEngine.TryCreate(language.Code, phrases);
            }

            if (engine is null)
            {
                UnavailableReason = $"{language.DisplayName} tanıma modeli kurulu değil. " +
                                    "Modeli İndir düğmesine basın (yaklaşık 40 MB, bir kez).";
                return;
            }

            engine.Recognized += (_, e) => Recognized?.Invoke(this, e);
            engine.PartialRecognized += (_, e) => PartialRecognized?.Invoke(this, e);
            engine.AudioLevelChanged += (_, e) => AudioLevelChanged?.Invoke(this, e);
            engine.Problem += (_, e) => Problem?.Invoke(this, e);
            engine.Faulted += (_, _) => SetListening(false);
            _engine = engine;
        }
        catch (Exception ex)
        {
            if (generation == _generation)
                UnavailableReason = "Konuşma tanıma başlatılamadı: " + ex.Message;
        }
    }

    public Task DownloadModelAsync(SpeechLanguage language, IProgress<int> progress, CancellationToken token) =>
        _models.DownloadAsync(language, progress, token);

    public void Start()
    {
        if (_engine is null)
            throw new InvalidOperationException(UnavailableReason);
        if (IsListening) return;

        try
        {
            _engine.Start();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Mikrofon açılamadı. Windows Ayarlar > Gizlilik ve güvenlik > Mikrofon iznini kontrol edin. " + ex.Message, ex);
        }
        SetListening(true);
    }

    public void Stop()
    {
        if (!IsListening) return;
        _engine?.Stop();
        SetListening(false);
    }

    public void SetCommandsEnabled(bool enabled) => _engine?.SetCommandsEnabled(enabled);

    private void SetListening(bool listening)
    {
        if (IsListening == listening) return;
        IsListening = listening;
        ListeningChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ReleaseEngine()
    {
        Stop();
        _engine?.Dispose();
        _engine = null;
    }

    public void Dispose()
    {
        _generation++;
        ReleaseEngine();
        _models.Dispose();
    }
}
