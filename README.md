# 🎙 YMH219 Ses-Metin Stüdyosu

> **YMH 219 – Nesne Tabanlı Programlama** dersi için C# / .NET 8 Windows Forms ile geliştirilmiş,
> **çevrimdışı**, API anahtarı gerektirmeyen, **beş dilli** Text-to-Speech / Speech-to-Text uygulaması.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4) ![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4) ![Dil](https://img.shields.io/badge/dil-TR%20·%20EN%20·%20DE%20·%20FR%20·%20ES-2ea44f)

**Öğrenci:** Enes ALADAĞ  ·  **Öğrenci No:** 250541128

---

## 🛠 Kullanılan Teknolojiler / NuGet Paketleri
- C# 12, .NET 8, Windows Forms (`net8.0-windows10.0.19041.0`)
- Kendi çizilen (GDI+) animasyonlu kontroller; hazır arayüz kütüphanesi yoktur

| NuGet paketi | Sürüm | Ne için? |
|---|---|---|
| `System.Speech` | 8.0.0 | `SpeechSynthesizer` ve `SpeechRecognitionEngine` (Windows SAPI) |
| `Vosk` | 0.3.38 | Çevrimdışı konuşma tanıma (Türkçe dahil) |
| `NAudio` | 2.2.1 | Mikrofon kaydı ve OneCore sesinin çalınması |

Ayrıca Windows'un yerleşik `Windows.Media.SpeechSynthesis` API'si (OneCore sesleri) kullanılır.

**Neden iki motor?** `System.Speech`, Türkçe konuşma tanımayı desteklemez ve Windows'un Türkçe
"Microsoft Tolga" sesini göremez. Bu iki boşluk Vosk ve OneCore ile kapatılmıştır.

## 🚀 Kurulum ve Çalıştırma
**Gereksinimler:** Windows 10 (1809+) / 11, .NET 8 SDK (veya üstü SDK + .NET 8 Desktop Runtime),
Visual Studio 2022 (*.NET masaüstü geliştirme*). İlk derlemede NuGet paketleri için internet gerekir.

**Visual Studio:** `YMH219-SpeechApp.sln` → başlangıç projesi **SpeechApp** → `F5`.

**Komut satırı:**
```powershell
dotnet run --project SpeechApp
```

**Testler** (mikrofon gerektirmez):
```powershell
dotnet run --project tests/SpeechApp.Tests
```

### Tanıma modelleri (ilk kullanımda)
Modeller boyutları nedeniyle depoda yer almaz. Dili seçin ve **Modeli İndir** düğmesine basın
(dil başına 35–45 MB, bir kez; yalnızca bu adım internet ister). Kaynak:
[alphacephei.com/vosk/models](https://alphacephei.com/vosk/models). Konum:
`C:\ProgramData\YMH219-SpeechApp\models`.

| Dil | Model |
|---|---|
| Türkçe | `vosk-model-small-tr-0.3` |
| İngilizce | `vosk-model-small-en-us-0.15` |
| Almanca | `vosk-model-small-de-0.15` |
| Fransızca | `vosk-model-small-fr-0.22` |
| İspanyolca | `vosk-model-small-es-0.42` |

## 🔧 Windows Ses Ayarları
- **Mikrofon:** *Ayarlar → Sistem → Ses → Giriş* bölümünden varsayılan mikrofonu ve seviyesini kontrol edin.
- **İzin:** *Ayarlar → Gizlilik ve güvenlik → Mikrofon* altında masaüstü uygulamalarına erişim açık olmalı.
- **Okuma sesi:** Bir dilde okutmak için o dilin sesi yüklü olmalıdır:
  *Ayarlar → Saat ve dil → Konuşma → Ses ekle*. Yüklü değilse uygulama bunu söyler ve mevcut sesle devam eder.

## 📖 Kullanım Adımları
1. Üstten dili seçin (**TR · EN · DE · FR · ES**). Ses, tanıma modeli, örnek metin ve komutlar birlikte değişir.
2. **Metinden sese:** metni yazın; sesi, hızı (-10…+10) ve ses düzeyini ayarlayın; **Başlat**'a basın.
   Okunan kelime sarı vurgulanır. **WAV Kaydet** metni ses dosyasına yazar. Hız bir sonraki okumada geçerlidir.
3. **Sesten metne:** büyük mikrofon düğmesine basıp konuşun. Cümleler metin alanına ve zaman damgalı
   listeye eklenir; **TXT Aktar** ve **Kopyala** kullanılabilir.
4. **Sesli komutlar** anahtarını açın:

| Dil | Temizle | Oku | Durdur |
|---|---|---|---|
| TR | Ekranı temizle | Metni oku | Kaydı durdur |
| EN | Clear screen | Read text | Stop recording |
| DE | Bildschirm löschen | Text vorlesen | Aufnahme stoppen |
| FR | Effacer l'écran | Lire le texte | Arrêter l'enregistrement |
| ES | Borrar pantalla | Leer texto | Detener grabación |

Güven skoru %55'in altındaki komutlar yanlışlıkla çalışmaması için uygulanmaz.

| Kısayol | İşlev |
|---|---|
| `F5` | Oku |
| `F6` | Duraklat / Devam |
| `Esc` | Okumayı durdur |
| `Ctrl+M` | Mikrofonu aç / kapat |

## ✨ Temel Özellikler
- Başlat, Duraklat/Devam Et, Durdur, Temizle; gerçek zamanlı kelime takibi ve ilerleme çubuğu
- Ses seçimi, hız ve ses düzeyi; WAV dışa aktarma
- Çevrimdışı dikte, anlık ara sonuç, canlı VU-meter
- Zaman damgalı ve güven skorlu transkript; TXT dışa aktarma, panoya kopyalama
- Command deseniyle beş dilde sesli komut
- Koyu/açık tema, 5 vurgu rengi, yazı boyutu; tercihler saklanır
- Animasyonlar: buton geçişi ve dalga efekti, nabız atan durum rozeti, ses çubukları, mikrofon halkaları, bildirimler
- Model veya mikrofon yoksa yalnızca STT bölümü devre dışı kalır, TTS çalışmaya devam eder

## 🖼 Ekran Görüntüleri

**Koyu tema: Türkçe okuma ve kelime takibi**

![Kelime takibi](docs/01-kelime-takibi.png)

**Mikrofon dinlerken**

![Dinleme](docs/02-dinleme.png)

**Açık tema**

![Açık tema](docs/03-acik-tema.png)

## 🏛 Mimari

```
SpeechApp/
├── MainForm.cs / MainForm.Designer.cs   → Arayüz; komutların alıcısı (Receiver)
├── Services/
│   ├── TextToSpeechService.cs           → Facade: seçilen sesin motoruna yönlendirir
│   ├── SpeechToTextService.cs           → Facade: dile uygun tanıma motorunu seçer
│   ├── Tts/  ISpeechEngine, SapiSpeechEngine, OneCoreSpeechEngine
│   ├── Stt/  IRecognitionEngine, VoskRecognitionEngine, SapiRecognitionEngine, VoskModelManager
│   ├── LanguageCatalog.cs, AppSettings.cs, WordLocator.cs
├── Commands/  IVoiceCommand, VoiceCommands, VoiceCommandDispatcher
├── Models/    TranscriptEntry
└── UI/        Theme ve özel kontroller
```

### `System.Speech` yapısı
`SpeechSynthesizer` metni sese, `SpeechRecognitionEngine` sesi metne çevirir. Tanıma motoru neyi
dinleyeceğini **Grammar** nesnelerinden öğrenir: `DictationGrammar` serbest konuşma, `Choices` ile
kurulan dil bilgisi sabit komutlar içindir. Bu uygulamada Vosk modeli yoksa ve Windows tanıma paketi
varsa `SapiRecognitionEngine` devreye girer.

### Asenkron ses olayları
| Akış | Nasıl çalışır |
|---|---|
| SAPI okuma | `SpeakAsync` hemen döner; `SpeakProgress` kelimeyi, `SpeakCompleted` bitişi bildirir |
| OneCore okuma | `await` ile sentez; kelime zamanları (`SpeechCue`) zamanlayıcıyla çalma konumuna eşlenir |
| Vosk tanıma | NAudio `DataAvailable` → `Channel` → arka plan görevi → sonuç olayları |
| SAPI tanıma | `RecognizeAsync(Multiple)`, `SpeechRecognized`, `AudioLevelUpdated` |

Olaylar arayüze `OnUi` ile, gerekirse `BeginInvoke` kullanılarak aktarılır.

### Tasarım desenleri
| Desen | Nerede |
|---|---|
| **Command** | `IVoiceCommand` (komut), `VoiceCommandDispatcher` (invoker), `IVoiceCommandTarget` = `MainForm` (receiver) |
| **Strategy** | `ISpeechEngine` ve `IRecognitionEngine` uygulamaları |
| **Facade** | `TextToSpeechService`, `SpeechToTextService` |
| **Observer** | C# olayları |

Kalıtım ve çok biçimlilik örneği: `AnimatedControl` tabanından türeyen kontroller `Step` ve `OnPaint`
yöntemlerini kendilerine göre ezer.

### Sözlü savunma için kısa sorular
- **Yeni bir tanıma motoru nasıl eklenir?** `IRecognitionEngine` uygulanır, `SpeechToTextService` onu seçer; arayüz değişmez.
- **Duraklatılmışken Durdur neden `Resume` de çağırıyor?** Duraklatılmış SAPI motoru iptali işleyemez.
- **`WordLocator` neden var?** Motor metni XML'e çevirdiği için `&`, `<` gibi karakterlerde konum kayabiliyor.
- **Modeller neden `ProgramData`'da?** Yerel Vosk kütüphanesi Türkçe karakterli klasör yollarında sorun çıkarabilir.
- **Uygulama kendi sesini duyarsa?** Okuma sürerken dikte yazılmaz, "Metni oku" komutu çalışmaz.

## 🧾 Git Commit Geçmişi

| Aşama | İçerik |
|---|---|
| İlk sürüm (5 commit) | iskelet → TTS → STT ve komutlar → arayüz → test ve belgeler |
| İkinci sürüm | çok dilli motorlar → yeni arayüz ve temalar → test ve belgeler |

## ⚠ Bilinen Sınırlamalar / Geliştirme Notları
- Yalnızca Windows'ta çalışır.
- Küçük Vosk modelleri kullanılır: gürültüde ve özel adlarda hata yapabilir; noktalama üretmez.
- Okuma, yalnızca o dilin sesi Windows'ta yüklüyse doğru telaffuz edilir.
- Almanca, Fransızca ve İspanyolca modellerin yüklendiği test edildi; tanıma doğrulukları ölçülmedi.
- Hoparlör sesi mikrofona dönebilir; kulaklık önerilir.

---

**Ders:** YMH 219 – Nesne Tabanlı Programlama  ·  **Öğrenci:** Enes ALADAĞ  ·  **Öğrenci No:** 250541128
