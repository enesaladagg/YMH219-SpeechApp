using System.Globalization;

namespace SpeechApp.Services;

/// <summary>Yüklü tanıyıcı kültürlerini tercih sırasına dizer (graceful fallback).</summary>
public static class RecognizerSelector
{
    /// <summary>
    /// Sıra: Windows arayüz dili → tr-TR → en-US → herhangi bir İngilizce → kalanlar.
    /// </summary>
    public static IReadOnlyList<CultureInfo> Order(IEnumerable<CultureInfo> installed, CultureInfo uiCulture)
    {
        int Score(CultureInfo c)
        {
            if (c.Name == uiCulture.Name) return 0;
            if (c.Name == "tr-TR") return 1;
            if (c.Name == "en-US") return 2;
            if (c.TwoLetterISOLanguageName == "en") return 3;
            return 4;
        }

        return installed.OrderBy(Score).ToList(); // OrderBy kararlıdır (stable)
    }
}
