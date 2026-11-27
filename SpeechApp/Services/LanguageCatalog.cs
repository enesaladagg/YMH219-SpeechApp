namespace SpeechApp.Services;

/// <summary>Uygulamanın desteklediği bir konuşma dili.</summary>
public sealed record SpeechLanguage(string Code, string CultureName, string DisplayName, string ModelName, string SampleText);

public static class LanguageCatalog
{
    public static IReadOnlyList<SpeechLanguage> All { get; } =
    [
        new("tr", "tr-TR", "Türkçe", "vosk-model-small-tr-0.3",
            "Merhaba! Ses ve metin stüdyosuna hoş geldiniz. Okunan her kelime anında vurgulanır."),
        new("en", "en-US", "İngilizce", "vosk-model-small-en-us-0.15",
            "Welcome to the speech studio. Every word is highlighted while it is being read aloud."),
        new("de", "de-DE", "Almanca", "vosk-model-small-de-0.15",
            "Willkommen im Sprachstudio. Jedes Wort wird beim Vorlesen hervorgehoben."),
        new("fr", "fr-FR", "Fransızca", "vosk-model-small-fr-0.22",
            "Bienvenue dans le studio vocal. Chaque mot est surligné pendant la lecture."),
        new("es", "es-ES", "İspanyolca", "vosk-model-small-es-0.42",
            "Bienvenido al estudio de voz. Cada palabra se resalta mientras se lee en voz alta.")
    ];

    public static SpeechLanguage Find(string? code) => All.FirstOrDefault(l => l.Code == code) ?? All[0];

    public static bool IsSample(string text) => All.Any(l => l.SampleText == text);
}
