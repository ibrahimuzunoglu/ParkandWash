# Park & Wash

Park & Wash – Entegre Otopark ve Oto Yıkama Yönetim Sistemi, Görsel Programlama dersi için dört kişilik bir Windows Forms başlangıç projesidir. Veriler uygulama açıkken bellekte tutulur.

## İlk çalıştırma

1. Windows'ta Visual Studio 2022 17.8 veya .NET 8 destekleyen daha yeni bir Visual Studio kullanın. Visual Studio Installer üzerinden **.NET desktop development** iş yükünü seçin.
2. `ParkAndWash.sln` dosyasını açın. Üst çubukta **Debug** ve **Park & Wash - Geliştirici menüsü (Debug)** profilini seçip F5'e basın.
3. Kendi senaryonuzu, örnek hesabı ve ekranı seçip **Seçili ekranı aç** düğmesine basın. **Test verilerini sıfırla** seçili senaryoyu ilk haline döndürür.
4. Normal giriş için **Park & Wash - Normal giriş** profilini seçin. Yerel ders hesabı `calisan` / `ParkDemo8!` ile çalışan paneli açılır. Örnek müşteriler Debug senaryolarında bulunur.

| Geliştirici | Branch | Klasör | Başlangıç rehberi |
|---|---|---|---|
| İbrahim | `feature/payment` | `ParkAndWash/Payment` | [Ödeme](Docs/IBRAHIM.md) |
| Emre | `feature/parking` | `ParkAndWash/Parking` | [Otopark](Docs/EMRE.md) |
| Devrim | `feature/wash` | `ParkAndWash/CarWash` | [Oto yıkama](Docs/DEVRIM.md) |
| Ömer | `feature/users` | `ParkAndWash/Users` | [Kullanıcılar](Docs/OMER.md) |

| Konu | Dosya |
|---|---|
| Kurulum ve çalışma kuralları | [GitHub](Docs/GITHUB_GUIDE.md) · [Visual Studio](Docs/VISUAL_STUDIO_GUIDE.md) · [Kurallar](Docs/DEVELOPMENT_RULES.md) |
| Ortak altyapı | [Proje özeti](Docs/PROJECT_OVERVIEW.md) · [Modeller](Docs/SHARED_MODELS.md) · [Metot sözleşmeleri](Docs/METHOD_CONTRACTS.md) |
| Teslim hazırlığı | [Entegrasyon](Docs/INTEGRATION_GUIDE.md) · [Testler](Docs/TEST_CASES.md) · [Sorun giderme](Docs/TROUBLESHOOTING.md) · [Yapay zekâ promptları](Docs/PROMPTS.md) · [Rapor](Docs/REPORT_TEMPLATE.md) |

Başlangıç kodu örnek kayıtları okur ve fiyat önizlemesi sağlar. Yeni müşteri kaydı, yeni park kaydı, yıkama iş akışı ve ödeme/çıkış ekip üyelerinin geliştireceği görevlerdir. Windows Forms çalıştırma ve Designer için Windows gerekir. SDK ve hedefleme paketleri kuruluysa macOS'ta `dotnet build ParkAndWash.sln` ile hedef derleme yapılabilir.
