using System.Globalization;

namespace SpeechApp.Commands;

/// <summary>Command deseni: her sesli komut kendi ifadelerini ve eylemini taşır.</summary>
public interface IVoiceCommand
{
    /// <summary>Arayüzde ve kayıtlarda gösterilen ad.</summary>
    string Name { get; }

    /// <summary>Verilen tanıyıcı diline ait tetikleyici ifadeler.</summary>
    IReadOnlyList<string> GetPhrases(CultureInfo culture);

    /// <summary>Komut şu anki durumda çalıştırılabilir mi?</summary>
    bool CanExecute();

    void Execute();
}

/// <summary>Receiver (alıcı): komutların etki ettiği uygulama işlemleri.</summary>
public interface IVoiceCommandTarget
{
    bool IsSpeaking { get; }
    void ClearScreen();
    void ReadText();
    void StopListening();
}
