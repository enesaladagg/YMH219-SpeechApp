namespace SpeechApp.Services;

/// <summary>
/// SpeakProgress olayının bildirdiği kelimeyi kaynak metinde bulur.
/// Motor metni içeride SSML'e (XML) çevirdiği için &amp;, &lt; gibi karakterlerde
/// bildirilen konum kayabilir; bu yüzden konum doğrulanır, tutmazsa kelime aranır.
/// </summary>
public static class WordLocator
{
    public static (int Start, int Length)? Locate(string source, string word, int reportedPosition, int searchFrom)
    {
        if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(word))
            return null;

        searchFrom = Math.Clamp(searchFrom, 0, source.Length);

        // 1) Bildirilen konum doğruysa ve geriye gitmiyorsa doğrudan kullan.
        if (reportedPosition >= searchFrom && reportedPosition + word.Length <= source.Length &&
            string.CompareOrdinal(source, reportedPosition, word, 0, word.Length) == 0)
            return (reportedPosition, word.Length);

        // 2) Değilse son vurgulanan kelimeden ileriye doğru ara.
        int index = source.IndexOf(word, searchFrom, StringComparison.OrdinalIgnoreCase);
        return index >= 0 ? (index, word.Length) : null;
    }
}
