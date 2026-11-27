using System.Text.Json;
using System.Threading.Channels;
using NAudio.Wave;
using SpeechApp.Models;
using Vosk;

namespace SpeechApp.Services.Stt;

/// <summary>
/// Vosk (çevrimdışı, API anahtarsız) tanıma motoru. NAudio mikrofon verisini bir Channel'a yazar,
/// ayrı bir görev bu veriyi tanıyıcıya besler; böylece arayüz iş parçacığı hiç beklemez.
/// </summary>
public sealed class VoskRecognitionEngine(Model model) : IRecognitionEngine
{
    public const int SampleRate = 16000;

    private WaveInEvent? _microphone;
    private Channel<byte[]>? _audio;
    private Task? _worker;

    public string Name => "Vosk";

    public event EventHandler<TranscriptEntry>? Recognized;
    public event EventHandler<string>? PartialRecognized;
    public event EventHandler<int>? AudioLevelChanged;
    public event EventHandler<string>? Problem;
    public event EventHandler? Faulted;

    public void Start()
    {
        if (_microphone is not null) return;

        var audio = Channel.CreateUnbounded<byte[]>();
        var microphone = new WaveInEvent { WaveFormat = new WaveFormat(SampleRate, 16, 1), BufferMilliseconds = 60 };
        microphone.DataAvailable += (_, e) =>
        {
            var chunk = e.Buffer.AsSpan(0, e.BytesRecorded).ToArray();
            audio.Writer.TryWrite(chunk);
            AudioLevelChanged?.Invoke(this, PeakLevel(chunk));
        };
        microphone.RecordingStopped += (_, e) =>
        {
            if (e.Exception is null) return;
            Problem?.Invoke(this, "Mikrofon bağlantısı kesildi: " + e.Exception.Message);
            Faulted?.Invoke(this, EventArgs.Empty);
        };

        try
        {
            microphone.StartRecording();
        }
        catch
        {
            microphone.Dispose();
            throw;
        }

        _audio = audio;
        _microphone = microphone;
        _worker = Task.Run(() => RecognizeAsync(audio.Reader));
    }

    private async Task RecognizeAsync(ChannelReader<byte[]> reader)
    {
        try
        {
            using var recognizer = new VoskRecognizer(model, SampleRate);
            recognizer.SetWords(true); // kelime bazında güven skoru için
            await foreach (var chunk in reader.ReadAllAsync())
            {
                if (recognizer.AcceptWaveform(chunk, chunk.Length))
                    Publish(recognizer.Result());
                else
                    PartialRecognized?.Invoke(this, ReadPartial(recognizer.PartialResult()));
            }
            Publish(recognizer.FinalResult()); // durdurulurken yarım kalan cümle kaybolmasın
        }
        catch (Exception ex)
        {
            Problem?.Invoke(this, "Tanıma hatası: " + ex.Message);
            Faulted?.Invoke(this, EventArgs.Empty);
        }
    }

    private void Publish(string json)
    {
        var (text, confidence) = ParseResult(json);
        PartialRecognized?.Invoke(this, string.Empty);
        if (text.Length > 0)
            Recognized?.Invoke(this, new TranscriptEntry(DateTime.Now, text, confidence));
    }

    /// <summary>Vosk sonuç JSON'undan metni ve kelimelerin ortalama güvenini çıkarır.</summary>
    public static (string Text, float Confidence) ParseResult(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        string text = root.TryGetProperty("text", out var t) ? t.GetString() ?? "" : "";
        float confidence = root.TryGetProperty("result", out var words) && words.GetArrayLength() > 0
            ? (float)words.EnumerateArray().Average(w => w.GetProperty("conf").GetDouble())
            : 0f;
        return (text, Math.Clamp(confidence, 0f, 1f));
    }

    private static string ReadPartial(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty("partial", out var value) ? value.GetString() ?? "" : "";
    }

    private static int PeakLevel(byte[] pcm)
    {
        int peak = 0;
        for (int i = 0; i + 1 < pcm.Length; i += 2)
            peak = Math.Max(peak, Math.Abs((int)BitConverter.ToInt16(pcm, i)));
        // Karekök ölçeği: normal konuşma da göstergede görünür olsun.
        return (int)Math.Min(100, Math.Sqrt(peak / 32768.0) * 100);
    }

    public void Stop()
    {
        if (_microphone is null) return;
        _microphone.StopRecording();
        _microphone.Dispose();
        _microphone = null;
        _audio?.Writer.TryComplete();
        AudioLevelChanged?.Invoke(this, 0);
    }

    // Komutlar dikte metni üzerinden eşleştirildiği için ayrıca bir dil bilgisi gerekmez.
    public void SetCommandsEnabled(bool enabled) { }

    public void Dispose()
    {
        Stop();
        _worker?.Wait(TimeSpan.FromSeconds(2));
    }
}
