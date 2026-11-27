using System.Text.Json;

namespace SpeechApp.Services;

/// <summary>Kullanıcı özelleştirmeleri; JSON olarak saklanır.</summary>
public sealed class AppSettings
{
    public bool DarkTheme { get; set; } = true;
    public int Accent { get; set; }
    public string Language { get; set; } = "tr";
    public int Rate { get; set; }
    public int Volume { get; set; } = 100;
    public float FontSize { get; set; } = 13f;
    public bool VoiceCommands { get; set; }

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-SpeechApp", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            return File.Exists(FilePath)
                ? JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new()
                : new();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return new(); // bozuk ayar dosyası uygulamayı engellemesin
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Ayarların kaydedilememesi kritik değildir.
        }
    }
}
