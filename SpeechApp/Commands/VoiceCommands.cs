using System.Globalization;

namespace SpeechApp.Commands;

/// <summary>Ortak davranış: dile göre ifade seçimi ve alıcıya (receiver) referans.</summary>
public abstract class VoiceCommandBase(IVoiceCommandTarget target, Dictionary<string, string[]> phrases) : IVoiceCommand
{
    protected IVoiceCommandTarget Target { get; } = target;

    public abstract string Name { get; }

    public IReadOnlyList<string> GetPhrases(CultureInfo culture) =>
        phrases.TryGetValue(culture.TwoLetterISOLanguageName, out var list) ? list : phrases["en"];

    public virtual bool CanExecute() => true;

    public abstract void Execute();
}

public sealed class ClearScreenCommand(IVoiceCommandTarget target) : VoiceCommandBase(target, new()
{
    ["tr"] = ["Ekranı temizle"],
    ["en"] = ["Clear screen"],
    ["de"] = ["Bildschirm löschen"],
    ["fr"] = ["Effacer l'écran"],
    ["es"] = ["Borrar pantalla"]
})
{
    public override string Name => "Ekranı temizle";
    public override void Execute() => Target.ClearScreen();
}

public sealed class ReadTextCommand(IVoiceCommandTarget target) : VoiceCommandBase(target, new()
{
    ["tr"] = ["Metni oku"],
    ["en"] = ["Read text"],
    ["de"] = ["Text vorlesen"],
    ["fr"] = ["Lire le texte"],
    ["es"] = ["Leer texto"]
})
{
    public override string Name => "Metni oku";

    // Okuma sürerken hoparlörden duyulan sesin okumayı baştan başlatmasını engeller.
    public override bool CanExecute() => !Target.IsSpeaking;

    public override void Execute() => Target.ReadText();
}

public sealed class StopListeningCommand(IVoiceCommandTarget target) : VoiceCommandBase(target, new()
{
    ["tr"] = ["Kaydı durdur"],
    ["en"] = ["Stop recording"],
    ["de"] = ["Aufnahme stoppen"],
    ["fr"] = ["Arrêter l'enregistrement"],
    ["es"] = ["Detener grabación"]
})
{
    public override string Name => "Kaydı durdur";
    public override void Execute() => Target.StopListening();
}
