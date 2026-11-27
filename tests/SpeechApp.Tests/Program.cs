// Harici test paketi gerektirmeyen küçük konsol testleri. Mikrofon gerektirmez.
using System.Globalization;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using SpeechApp.Commands;
using SpeechApp.Models;
using SpeechApp.Services;
using SpeechApp.Services.Stt;
using Vosk;

int failed = 0;
void Check(bool condition, string name)
{
    Console.WriteLine($"{(condition ? "GEÇTİ " : "KALDI ")} {name}");
    if (!condition) failed++;
}

var tr = CultureInfo.GetCultureInfo("tr-TR");
var en = CultureInfo.GetCultureInfo("en-US");
var target = new FakeTarget();
var dispatcher = new VoiceCommandDispatcher(
    [new ClearScreenCommand(target), new ReadTextCommand(target), new StopListeningCommand(target)]);

Check(dispatcher.Find("EKRANI TEMİZLE.", tr) is ClearScreenCommand, "Türkçe komut büyük harf ve noktalamayla eşleşir");
Check(dispatcher.Find("Stop recording", en) is StopListeningCommand, "İngilizce komut eşleşir");
Check(dispatcher.Find("please read text now", en) is null, "Cümle içindeki ifade komut sayılmaz");
Check(LanguageCatalog.All.All(l => dispatcher.GetPhrases(CultureInfo.GetCultureInfo(l.CultureName)).Distinct().Count() == 3),
    "Beş dilin her birinde üç komut vardır");
dispatcher.Find("metni oku", tr)!.Execute();
Check(target.Reads == 1, "Komut alıcı üzerinde çalışır");
target.IsSpeaking = true;
Check(!dispatcher.Find("metni oku", tr)!.CanExecute(), "Okuma sürerken 'Metni oku' engellenir");

var entry = new TranscriptEntry(new DateTime(2026, 11, 27, 14, 5, 9), "merhaba", 0.874f);
Check(entry.ToLine() == "[2026-11-27 14:05:09] (%87) Metin: merhaba", "Transkript satır biçimi");

Check(WordLocator.Locate("a & b", "a", 13, 0) == (0, 1), "Kaymış konum arama ile düzeltilir");
Check(WordLocator.Locate("bir iki bir", "bir", 8, 3) == (8, 3), "Doğru konum aynen kullanılır");

var parsed = VoskRecognitionEngine.ParseResult("""{"result":[{"conf":1.0,"word":"a"},{"conf":0.5,"word":"b"}],"text":"a b"}""");
Check(parsed.Text == "a b" && Math.Abs(parsed.Confidence - 0.75f) < 0.001f, "Vosk sonucu ve ortalama güven okunur");

// Uçtan uca: yüklü sesle WAV üret, aynı dildeki Vosk modeliyle tekrar yazıya çevir.
using var tts = new TextToSpeechService();
Console.WriteLine("      Sesler: " + string.Join(", ", tts.Voices.Select(v => $"{v.Name} [{v.EngineId}]")));
Vosk.Vosk.SetLogLevel(-1);
(string Code, string Spoken, string Expected)[] cases =
[
    ("tr", "Merhaba. Bugün hava çok güzel.", "güzel"),
    ("en", "The weather is very nice today.", "weather")
];
foreach (var (code, spoken, expected) in cases)
{
    var language = LanguageCatalog.Find(code);
    if (tts.FindVoice(code) is not { } voice)
    {
        Console.WriteLine($"ATLANDI {language.DisplayName}: ses yüklü değil");
        continue;
    }

    string wav = Path.Combine(Path.GetTempPath(), $"ymh219_{Guid.NewGuid():N}.wav");
    try
    {
        tts.Voice = voice;
        await tts.ExportToWaveAsync(spoken, wav);
        Check(new FileInfo(wav).Length > 10_000, $"{language.DisplayName} WAV dışa aktarımı ({voice.Name})");

        if (!VoskModelManager.IsInstalled(language))
        {
            Console.WriteLine($"ATLANDI {language.DisplayName} tanıma: model kurulu değil");
            continue;
        }
        string heard = Transcribe(wav, VoskModelManager.PathOf(language));
        Console.WriteLine($"      Söylenen: {spoken}  |  Tanınan: {heard}");
        Check(heard.Contains(expected), $"{language.DisplayName} sesten metne dönüşüm");
    }
    finally
    {
        File.Delete(wav);
    }
}

foreach (var language in LanguageCatalog.All.Where(VoskModelManager.IsInstalled))
{
    using var model = new Model(VoskModelManager.PathOf(language));
    using var recognizer = new VoskRecognizer(model, VoskRecognitionEngine.SampleRate);
    Check(recognizer.FinalResult().Contains("text"), $"{language.DisplayName} modeli yüklenir");
}

Console.WriteLine(failed == 0 ? "Tüm testler geçti." : $"{failed} test kaldı.");
return failed;

static string Transcribe(string wav, string modelPath)
{
    using var model = new Model(modelPath);
    using var recognizer = new VoskRecognizer(model, VoskRecognitionEngine.SampleRate);
    using var reader = new WaveFileReader(wav);
    ISampleProvider samples = reader.ToSampleProvider();
    if (samples.WaveFormat.Channels == 2) samples = samples.ToMono();
    var pcm = new WdlResamplingSampleProvider(samples, VoskRecognitionEngine.SampleRate).ToWaveProvider16();

    var buffer = new byte[3200];
    var text = new List<string>();
    int read;
    while ((read = pcm.Read(buffer, 0, buffer.Length)) > 0)
        if (recognizer.AcceptWaveform(buffer, read))
            text.Add(VoskRecognitionEngine.ParseResult(recognizer.Result()).Text);
    text.Add(VoskRecognitionEngine.ParseResult(recognizer.FinalResult()).Text);
    return string.Join(' ', text).Trim();
}

sealed class FakeTarget : IVoiceCommandTarget
{
    public bool IsSpeaking { get; set; }
    public int Reads { get; private set; }
    public void ClearScreen() { }
    public void ReadText() => Reads++;
    public void StopListening() { }
}
