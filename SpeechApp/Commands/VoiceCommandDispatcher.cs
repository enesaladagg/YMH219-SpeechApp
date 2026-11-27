using System.Globalization;
using System.Text;

namespace SpeechApp.Commands;

/// <summary>Invoker: tanınan ifadeyi komut nesnesiyle eşler. Yeni komut eklemek için burası değişmez.</summary>
public sealed class VoiceCommandDispatcher(IEnumerable<IVoiceCommand> commands)
{
    private readonly List<IVoiceCommand> _commands = commands.ToList();

    public IReadOnlyCollection<string> GetPhrases(CultureInfo culture) =>
        _commands.SelectMany(c => c.GetPhrases(culture)).ToList();

    /// <summary>İfade bir komutun tetikleyicisiyle birebir eşleşiyorsa o komutu döndürür.</summary>
    public IVoiceCommand? Find(string recognizedText, CultureInfo culture)
    {
        string spoken = Normalize(recognizedText);
        return _commands.FirstOrDefault(c => c.GetPhrases(culture).Any(p => Normalize(p) == spoken));
    }

    /// <summary>
    /// Büyük/küçük harf, noktalama ve fazla boşluk farklarını giderir. Türkçe I/İ/ı harfleri
    /// tek biçime indirilir; böylece hem "EKRANI TEMİZLE" hem "Stop recording." eşleşir.
    /// </summary>
    public static string Normalize(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (char ch in text)
        {
            if (ch is 'I' or 'İ' or 'ı') builder.Append('i');
            else if (char.IsLetterOrDigit(ch)) builder.Append(char.ToLowerInvariant(ch));
            else if (char.IsWhiteSpace(ch)) builder.Append(' ');
        }
        return string.Join(' ', builder.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
}
