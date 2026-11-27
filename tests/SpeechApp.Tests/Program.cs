// Harici test paketi gerektirmeyen küçük konsol testleri. Mikrofon gerektirmez.
using System.Globalization;
using SpeechApp.Commands;
using SpeechApp.Models;
using SpeechApp.Services;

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
dispatcher.Find("metni oku", tr)!.Execute();
Check(target.Reads == 1, "Komut alıcı üzerinde çalışır");
target.IsSpeaking = true;
Check(!dispatcher.Find("metni oku", tr)!.CanExecute(), "Okuma sürerken 'Metni oku' engellenir");

var ordered = RecognizerSelector.Order(
    [CultureInfo.GetCultureInfo("de-DE"), CultureInfo.GetCultureInfo("en-GB"), en], tr);
Check(ordered[0].Name == "en-US" && ordered[1].Name == "en-GB", "Türkçe yoksa İngilizceye düşülür");

var entry = new TranscriptEntry(new DateTime(2026, 11, 27, 14, 5, 9), "merhaba", 0.874f);
Check(entry.ToLine() == "[2026-11-27 14:05:09] (%87) Metin: merhaba", "Transkript satır biçimi");

Check(WordLocator.Locate("a & b", "a", 13, 0) == (0, 1), "Kaymış konum arama ile düzeltilir");
Check(WordLocator.Locate("bir iki bir", "bir", 8, 3) == (8, 3), "Doğru konum aynen kullanılır");

using var tts = new TextToSpeechService();
string wav = Path.Combine(Path.GetTempPath(), $"ymh219_{Guid.NewGuid():N}.wav");
try
{
    await tts.ExportToWaveAsync("This is a wave export test.", wav);
    Check(new FileInfo(wav).Length > 10_000, "WAV dışa aktarımı ses verisi üretir");
}
finally
{
    File.Delete(wav);
}

Console.WriteLine(failed == 0 ? "Tüm testler geçti." : $"{failed} test kaldı.");
return failed;

sealed class FakeTarget : IVoiceCommandTarget
{
    public bool IsSpeaking { get; set; }
    public int Reads { get; private set; }
    public void ClearScreen() { }
    public void ReadText() => Reads++;
    public void StopListening() { }
}
