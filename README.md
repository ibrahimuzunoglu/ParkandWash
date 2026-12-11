# Park & Wash

Park & Wash – Entegre Otopark ve Oto Yıkama Yönetim Sistemi, Bilgisayar Programcılığı 1. sınıf Görsel Programlama ders projesidir. Müşteri park eder, yıkama ister ve çıkışta ödeme simülasyonu yapar. Çalışan otoparkı, yıkama sırasını ve günlük kazancı izler.

## Açılış

1. Windows'ta Visual Studio 2022 17.8 veya .NET 8 destekleyen daha yeni bir sürüm ve **.NET desktop development** iş yükünü kullanın.
2. `ParkAndWash.sln` dosyasını açın. **Park & Wash - Normal giriş** profilini seçip F5'e basın.
3. Normal girişte müşteri hesabını **Kayıt ol** ile oluşturun. Çalışan örneği `calisan` / `ParkDemo8!`. Kullanıcılara, park yerlerine ve işlemlere ait veriler uygulama kapatılınca sıfırlanır.
4. Hazır hesaplarla ayrı modülleri denemek için **Debug → Park & Wash - Geliştirici menüsü (Debug)** profilini seçin. Örnek müşteri hesaplarının şifresi `Demo123!`. Örneğin Kullanıcılar senaryosunda `musteri1`, Ödeme senaryosunda `birlesik`, Otopark senaryosunda `parketmemis`, Yıkama senaryosunda `yikamayaaday`.
5. Servis kontrolleri için `dotnet run --project Tests/ParkAndWash.Tests.csproj -c Release` çalıştırın. Designer ve form etkileşimleri Windows'ta ayrı kontrol edilir.

Hesap ve şifreler ders demosuna aittir. Gerçek hesap bilgisi veya kart bilgisi girmeyin. Uygulamada gerçek kimlik doğrulama hizmeti ve ödeme altyapısı yoktur. Fiyat ve kapasite değerleri `Sabitler.cs`, bellek verisi `OrtakVeriler.cs` içindedir.

## Ekip için inceleme, test ve sunum rehberleri

| Kişi | Modül klasörü | Branch | Rehber |
|---|---|---|---|
| İbrahim | `ParkAndWash/Payment` | `feature/payment` | [Ödeme, geçmiş ve kazanç](Docs/IBRAHIM.md) |
| Emre | `ParkAndWash/Parking` | `feature/parking` | [Otopark](Docs/EMRE.md) |
| Devrim | `ParkAndWash/CarWash` | `feature/wash` | [Oto yıkama](Docs/DEVRIM.md) |
| Ömer | `ParkAndWash/Users` | `feature/users` | [Kayıt, giriş ve paneller](Docs/OMER.md) |

Güncel akış için [uçtan uca demo ve testler](Docs/TEST_CASES.md), [Visual Studio rehberi](Docs/VISUAL_STUDIO_GUIDE.md), [GitHub rehberi](Docs/GITHUB_GUIDE.md), [ortak modeller](Docs/SHARED_MODELS.md), [metot sözleşmeleri](Docs/METHOD_CONTRACTS.md), [yapay zekâ ile kod öğrenme promptları](Docs/PROMPTS.md) ve [rapor şablonu](Docs/REPORT_TEMPLATE.md) kullanılabilir.
