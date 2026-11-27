using SpeechApp.Models;

namespace SpeechApp.Services.Stt;

/// <summary>Strategy deseni: her konuşma tanıma altyapısı bu arayüzü uygular. Olaylar arka iş parçacığından gelebilir.</summary>
public interface IRecognitionEngine : IDisposable
{
    string Name { get; }

    event EventHandler<TranscriptEntry>? Recognized;
    event EventHandler<string>? PartialRecognized;
    event EventHandler<int>? AudioLevelChanged;
    event EventHandler<string>? Problem;
    event EventHandler? Faulted;

    void Start();
    void Stop();
    void SetCommandsEnabled(bool enabled);
}
