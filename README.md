# 🎙 YMH219 Ses-Metin Stüdyosu

> **YMH 219 – Nesne Tabanlı Programlama** dersi için C# / .NET 8 Windows Forms ile geliştirilmiş,
> çevrimdışı çalışan ve API anahtarı gerektirmeyen Text-to-Speech / Speech-to-Text uygulaması.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4) ![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4) ![Speech](https://img.shields.io/badge/ses-System.Speech-2ea44f)

**Öğrenci:** Enes ALADAĞ  ·  **Öğrenci No:** 250541128

---

## 🛠 Kullanılan Teknolojiler / NuGet Paketleri
- C# 12, .NET 8, Windows Forms (`net8.0-windows`)
- `SpeechSynthesizer`, `SpeechRecognitionEngine`, `async/await`

| NuGet paketi | Sürüm | Ne için? |
|---|---|---|
| `System.Speech` | 8.0.0 | Windows'un yerel konuşma sentezi ve tanıma motoru (SAPI) |

## 🚀 Kurulum ve Çalıştırma
**Gereksinimler:** Windows 10/11, .NET 8 SDK (veya üstü SDK + .NET 8 Desktop Runtime),
Visual Studio 2022 (*.NET masaüstü geliştirme*). İlk derlemede NuGet paketi için internet gerekir;
uygulama çalışırken internet gerekmez.

**Visual Studio:** `YMH219-SpeechApp.sln` → başlangıç projesi **SpeechApp** → `F5`.

**Komut satırı:**
```powershell
dotnet run --project SpeechApp
```

**Testler** (mikrofon gerektirmez):
```powershell
dotnet run --project tests/SpeechApp.Tests
```

## 🔧 Windows Ses Ayarları

### 1. Konuşma tanıma paketi (STT için zorunlu)
1. **Ayarlar → Saat ve dil → Dil ve bölge → Dil ekle → English (United States)**
2. Eklenen dilin yanındaki **⋯ → Dil seçenekleri → Konuşma (Speech)** paketini indirin.
3. Uygulamada **Yeniden Dene** düğmesine basın (gerekirse uygulamayı yeniden başlatın).

Alternatif olarak yönetici PowerShell:
```powershell
Add-WindowsCapability -Online -Name "Language.Speech~~~en-US~0.0.1.0"
```

> ⚠ Windows, `System.Speech` için **Türkçe konuşma tanıma paketi sunmaz**. Bu nedenle dikte ve sesli
> komutlar pratikte İngilizce çalışır. Kod, `tr-TR` tanıyıcı bulunursa Türkçe komutları kendiliğinden kullanır.

### 2. Mikrofon
- **Ayarlar → Sistem → Ses → Giriş:** doğru mikrofonu varsayılan yapın ve seviyesini kontrol edin.
- **Ayarlar → Gizlilik ve güvenlik → Mikrofon:** *Mikrofon erişimi* ve *Masaüstü uygulamalarının mikrofona erişmesine izin ver* açık olmalı.

### 3. Ses paketleri (TTS)
Listede yalnızca `System.Speech`'in görebildiği (SAPI "Desktop") sesler çıkar. Windows'un bazı yeni
sesleri (OneCore) listede görünmez.

## 📖 Kullanım Adımları

**Metinden sese**
1. Sol kutuya metni yazın, ses paketini, hızı (-10…+10) ve ses düzeyini (0…100) seçin.
2. **Başlat** → okunan kelime sarı vurgulanır. **Duraklat / Devam Et**, **Durdur**, **Temizle** kullanılabilir.
3. **WAV Kaydet…** metni ses dosyası olarak diske yazar.

Hız ayarı bir sonraki okumada geçerli olur.

**Sesten metne**
1. **Dinlemeyi Başlat** → mikrofon seviyesi çubukta görünür, tanınan cümleler metin alanına yazılır.
2. Alt listede her cümle saat ve güven skoruyla tutulur; **TXT Dışa Aktar…** ile kaydedilir.
3. İsterseniz **Sesli komutlar** kutusunu işaretleyin:

| İngilizce tanıyıcı | Türkçe tanıyıcı | Etki |
|---|---|---|
| "Clear screen" | "Ekranı temizle" | Metin alanlarını temizler (transkript listesi korunur) |
| "Read text" | "Metni oku" | Soldaki metni, boşsa dikte metnini okur |
| "Stop recording" | "Kaydı durdur" | Dinlemeyi durdurur |

Güven skoru %55'in altındaki komutlar yanlışlıkla çalışmaması için uygulanmaz.

## ✨ Temel Özellikler
- Asenkron seslendirme: Başlat, Duraklat/Devam Et, Durdur, Temizle
- Gerçek zamanlı kelime takibi (karaoke vurgusu)
- Ses paketi, hız ve ses düzeyi seçimi; WAV dışa aktarma
- Sürekli dikte, canlı mikrofon seviyesi göstergesi (VU-meter)
- Zaman damgalı ve güven skorlu transkript; TXT dışa aktarma
- Command deseniyle sesli komutlar (aç/kapat)
- Motor veya mikrofon yoksa yalnızca STT paneli devre dışı kalır, TTS çalışmaya devam eder
- Aktif işlem, renkli durum bantları ve durum çubuğunda gösterilir

## 🖼 Ekran Görüntüleri

**Ana ekran** (konuşma tanıma paketi yüklü olmayan bilgisayarda yedek davranış)

![Ana ekran](docs/01-ana-ekran.png)

**Okuma sırasında kelime takibi**

![Kelime takibi](docs/02-kelime-takibi.png)

**Duraklatılmış okuma**

![Duraklatıldı](docs/03-duraklatildi.png)

## 🏛 Mimari

```
YMH219-SpeechApp/
├── SpeechApp/
│   ├── Program.cs
│   ├── MainForm.cs / MainForm.Designer.cs   → Arayüz; komutların alıcısı (Receiver)
│   ├── Services/
│   │   ├── TextToSpeechService.cs           → SpeechSynthesizer sarmalayıcısı
│   │   ├── SpeechToTextService.cs           → SpeechRecognitionEngine sarmalayıcısı
│   │   ├── RecognizerSelector.cs            → Yedek kültür seçimi
│   │   └── WordLocator.cs                   → Vurgulanacak kelimenin konumu
│   ├── Commands/
│   │   ├── IVoiceCommand.cs                 → IVoiceCommand, IVoiceCommandTarget
│   │   ├── VoiceCommands.cs                 → Somut komutlar
│   │   └── VoiceCommandDispatcher.cs        → Invoker
│   └── Models/TranscriptEntry.cs
├── tests/SpeechApp.Tests/
└── docs/
```

### `System.Speech` yapısı
`SpeechSynthesizer` metni sese, `SpeechRecognitionEngine` sesi metne çevirir; ikisi de Windows'un SAPI
motorunu kullanır. Tanıma motoru neyi dinleyeceğini **Grammar** nesnelerinden öğrenir:
`DictationGrammar` serbest konuşma için, `Choices` ile kurulan dil bilgisi sabit komutlar içindir.
İkisi de `IDisposable` olduğundan form kapanırken serbest bırakılır.

### Asenkron ses olayları
`SpeakAsync` ve `RecognizeAsync(RecognizeMode.Multiple)` hemen geri döner; sonuçlar olaylarla bildirilir,
arayüz donmaz.

| Olay | Kullanımı |
|---|---|
| `SpeakProgress` | Okunan kelimeyi vurgulama |
| `SpeakCompleted` | Durumu "Beklemede" yapma, hata bildirme |
| `SpeechRecognized` | Transkript ve sesli komut |
| `AudioLevelUpdated` | Mikrofon seviye çubuğu |
| `AudioSignalProblemOccurred` | "Çok gürültülü", "çok kısık" uyarıları |
| `RecognizeCompleted` | Hata ile sonlanan dinlemeyi yakalama |

Olaylar arayüze `OnUi` yöntemiyle, gerekirse `BeginInvoke` kullanılarak aktarılır. WAV kaydı ayrı bir
sentezleyiciyle `Task.Run` içinde yapılır ve `await` ile beklenir.

### Command tasarım deseni
| Rol | Sınıf |
|---|---|
| Command | `IVoiceCommand` |
| ConcreteCommand | `ClearScreenCommand`, `ReadTextCommand`, `StopListeningCommand` |
| Invoker | `VoiceCommandDispatcher` |
| Receiver | `IVoiceCommandTarget` (`MainForm`) |
| Client | `MainForm` kurucusu |

Yeni komut eklemek için yeni bir sınıf yazılıp dağıtıcıya verilir; tanıma ve eşleştirme kodu değişmez
(**Açık/Kapalı ilkesi**). Hedefte yeni bir işlem gerekiyorsa arayüze o yöntem eklenir.

### Sözlü savunma için kısa sorular
- **Neden servis sınıfları?** Form yalnızca arayüzle ilgilenir; ses motoru ayrıntıları tek yerdedir (tek sorumluluk).
- **Duraklatılmışken Durdur neden `Resume` de çağırıyor?** Duraklatılmış motor iptali işleyemez.
- **`WordLocator` neden var?** Motor metni içeride XML'e çevirdiği için `&`, `<` gibi karakterlerde `CharacterPosition` kayabiliyor.
- **Neden okuma sırasında metin kutusu salt okunur?** Metin değişirse vurgu konumları bozulur.
- **Uygulama kendi sesini duyarsa?** Okuma sürerken dikte yazılmaz, "Metni oku" komutu çalışmaz.

## 🧾 Git Commit Geçmişi Planı

| # | Mesaj | İçerik |
|---|---|---|
| 1 | `chore: .NET 8 WinForms çözüm iskeleti, System.Speech ve .gitignore` | `.sln`, `SpeechApp.csproj`, `.gitignore` |
| 2 | `feat(tts): seslendirme servisi, kelime takibi ve WAV dışa aktarma` | `TextToSpeechService`, `WordLocator` |
| 3 | `feat(stt): konuşma tanıma servisi, transkript modeli ve sesli komutlar` | `SpeechToTextService`, `RecognizerSelector`, `Models`, `Commands` |
| 4 | `feat(ui): ses-metin stüdyosu arayüzü ve durum göstergeleri` | `Program`, `MainForm`, `MainForm.Designer` |
| 5 | `test: servis testleri; docs: README ve ekran görüntüleri` | `tests`, `README.md`, `docs` |

## ⚠ Bilinen Sınırlamalar / Geliştirme Notları
- Yalnızca Windows'ta çalışır.
- Türkçe konuşma tanıma desteklenmez (Windows'ta paket yoktur); İngilizce tanıyıcıyla Türkçe konuşma doğru yazılmaz.
- Türkçe SAPI sesi yüklü değilse Türkçe metin yabancı aksanla okunur.
- Dikte doğruluğu mikrofona, gürültüye ve telaffuza bağlıdır; internet tabanlı servisler kadar başarılı değildir.
- Konuşma tanıma akışı, tanıma paketi bulunmayan geliştirme bilgisayarında canlı olarak denenememiştir.
- Hoparlör sesi mikrofona dönebilir; kulaklık önerilir.

---

**Ders:** YMH 219 – Nesne Tabanlı Programlama  ·  **Geliştirici:** Enes ALADAĞ – Öğrenci No:250541128
