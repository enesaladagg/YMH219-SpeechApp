using System.Globalization;

namespace SpeechApp.Commands;

/// <summary>Ortak davranış: dile göre ifade seçimi ve alıcıya (receiver) referans.</summary>
public abstract class VoiceCommandBase(IVoiceCommandTarget target, string[] turkish, string[] english) : IVoiceCommand
{
    protected IVoiceCommandTarget Target { get; } = target;

    public abstract string Name { get; }

    public IReadOnlyList<string> GetPhrases(CultureInfo culture) =>
        culture.TwoLetterISOLanguageName == "tr" ? turkish : english;

    public virtual bool CanExecute() => true;

    public abstract void Execute();
}

public sealed class ClearScreenCommand(IVoiceCommandTarget target)
    : VoiceCommandBase(target, ["Ekranı temizle"], ["Clear screen"])
{
    public override string Name => "Ekranı temizle";
    public override void Execute() => Target.ClearScreen();
}

public sealed class ReadTextCommand(IVoiceCommandTarget target)
    : VoiceCommandBase(target, ["Metni oku"], ["Read text"])
{
    public override string Name => "Metni oku";

    // Okuma sürerken hoparlörden duyulan sesin okumayı baştan başlatmasını engeller.
    public override bool CanExecute() => !Target.IsSpeaking;

    public override void Execute() => Target.ReadText();
}

public sealed class StopListeningCommand(IVoiceCommandTarget target)
    : VoiceCommandBase(target, ["Kaydı durdur"], ["Stop recording"])
{
    public override string Name => "Kaydı durdur";
    public override void Execute() => Target.StopListening();
}
