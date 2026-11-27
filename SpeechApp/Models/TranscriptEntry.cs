using System.Globalization;

namespace SpeechApp.Models;

/// <summary>Tanınan tek bir cümlenin değişmez (immutable) kaydı.</summary>
public sealed record TranscriptEntry(DateTime Timestamp, string Text, float Confidence, bool IsCommand = false)
{
    public string TimeText => Timestamp.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

    /// <summary>Güven skoru 0-1 aralığındadır; arayüzde yüzde olarak gösterilir.</summary>
    public string ConfidenceText => "%" + Math.Round(Confidence * 100).ToString(CultureInfo.InvariantCulture);

    public string KindText => IsCommand ? "Komut" : "Metin";

    /// <summary>.txt dışa aktarımında kullanılan satır biçimi.</summary>
    public string ToLine() =>
        $"[{Timestamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}] ({ConfidenceText}) {KindText}: {Text}";
}
