using System.IO.Compression;
using Vosk;

namespace SpeechApp.Services.Stt;

/// <summary>Vosk dil modellerini bulur, indirir ve belleğe bir kez yükler.</summary>
public sealed class VoskModelManager : IDisposable
{
    private const string BaseUrl = "https://alphacephei.com/vosk/models/";

    private readonly Dictionary<string, Task<Model>> _loaded = [];

    /// <summary>
    /// ProgramData kullanılır: yerel Vosk kütüphanesi Türkçe karakterli kullanıcı klasörlerinde
    /// dosya açamayabilir, bu yol ise her zaman ASCII'dir.
    /// </summary>
    public static string Root => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "YMH219-SpeechApp", "models");

    public static string PathOf(SpeechLanguage language) => Path.Combine(Root, language.ModelName);

    // Küçük Türkçe model dosyaları düz klasörde, diğerleri "am" alt klasöründe tutar.
    public static bool IsInstalled(SpeechLanguage language) =>
        File.Exists(Path.Combine(PathOf(language), "final.mdl")) ||
        File.Exists(Path.Combine(PathOf(language), "am", "final.mdl"));

    public Task<Model> LoadAsync(SpeechLanguage language)
    {
        if (!_loaded.TryGetValue(language.Code, out var task) || task.IsFaulted)
        {
            task = Task.Run(() =>
            {
                global::Vosk.Vosk.SetLogLevel(-1);
                return new Model(PathOf(language));
            });
            _loaded[language.Code] = task;
        }
        return task;
    }

    /// <summary>Modeli indirip açar. Yarım kalan indirme kurulu sayılmaz.</summary>
    public async Task DownloadAsync(SpeechLanguage language, IProgress<int> progress, CancellationToken token)
    {
        Directory.CreateDirectory(Root);
        string work = Path.Combine(Root, "indirme-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        try
        {
            string zip = Path.Combine(work, "model.zip");
            using (var client = new HttpClient { Timeout = TimeSpan.FromMinutes(15) })
            using (var response = await client.GetAsync(BaseUrl + language.ModelName + ".zip",
                       HttpCompletionOption.ResponseHeadersRead, token))
            {
                response.EnsureSuccessStatusCode();
                long total = response.Content.Headers.ContentLength ?? 0;
                await using var source = await response.Content.ReadAsStreamAsync(token);
                await using var target = File.Create(zip);
                var buffer = new byte[81920];
                long done = 0;
                int read, last = -1;
                while ((read = await source.ReadAsync(buffer, token)) > 0)
                {
                    await target.WriteAsync(buffer.AsMemory(0, read), token);
                    done += read;
                    int percent = total > 0 ? (int)(done * 100 / total) : 0;
                    if (percent != last) progress.Report(last = percent);
                }
            }

            string extracted = Path.Combine(work, "icerik");
            await Task.Run(() => ZipFile.ExtractToDirectory(zip, extracted), token);
            string destination = PathOf(language);
            if (Directory.Exists(destination)) Directory.Delete(destination, true);
            Directory.Move(Path.Combine(extracted, language.ModelName), destination);
        }
        finally
        {
            Directory.Delete(work, true); // yalnızca bu indirmenin geçici klasörü
        }
    }

    public void Dispose()
    {
        foreach (var task in _loaded.Values.Where(t => t.IsCompletedSuccessfully))
            task.Result.Dispose();
        _loaded.Clear();
    }
}
