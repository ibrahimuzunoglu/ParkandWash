# Park & Wash

Park & Wash, Doğuş Üniversitesi Bilgisayar Programcılığı 1. sınıf Görsel Programlama dersi için geliştirilen bir otopark ve oto yıkama otomasyonudur. Projenin amacı, park yeri seçimini, yıkama sırasını ve çıkışta ücret hesaplamayı tek uygulamada yönetmektir. Küçük otopark ve oto yıkama işletmelerinin çalışanlarına ve bu işletmelerden hizmet alan sürücülere yöneliktir.

## Temel özellikler

- Müşteri kaydı, müşteri girişi ve çalışan girişi
- 12 park yerinin boş ve dolu durumunu gösterme, park süresi ve ücreti hesaplama
- Yıkama paketi ve ekstra hizmet seçimi, yıkama sırası ve iki yıkama alanının yönetimi
- Birleşik hizmet indirimi, ödeme simülasyonu, işlem geçmişi ve günlük kazanç raporu

## Kullanılan teknolojiler

C#, .NET 8 ve Windows Forms kullanıldı. Park yerleri bir dizide, kullanıcılar ve işlem kayıtları listelerde tutulur. Veriler uygulama belleğinde saklanır ve uygulama kapatılınca sıfırlanır. Ödeme işlemi simülasyondur, gerçek tahsilat yapılmaz.

## Ekip ve katkılar

| Ekip üyesi | Sorumluluğu |
|---|---|
| İbrahim | Ücret, indirim, ödeme, işlem geçmişi ve günlük kazanç |
| Emre | Park yeri seçimi, doluluk takibi ve otopark süre hesabı |
| Devrim | Yıkama paketleri, ekstra hizmetler, yıkama sırası ve alan yönetimi |
| Ömer | Kayıt, giriş, kullanıcı rolleri ve ekran geçişleri |

Geliştirme sırasında yapay zekâ desteğinden yararlanıldı. Yukarıdaki tablo, ekip üyelerinin sorumluluğunu üstlendiği modülleri ve proje işlevlerini gösterir.

## Visual Studio ile çalıştırma

1. Windows'ta .NET 8 destekleyen bir Visual Studio sürümü ve **.NET masaüstü geliştirme** iş yükü kullanın.
2. `ParkAndWash.sln` dosyasını açın.
3. **Park & Wash - Normal giriş** profilini seçip **F5** tuşuna basın.
4. Müşteri olarak denemek için **Kayıt ol** düğmesini kullanın. Çalışan paneli için demo kullanıcı adı **calisan**, şifre **ParkDemo8!**.

Hazır test verileriyle modülleri denemek için Debug yapılandırmasında **Park & Wash - Geliştirici menüsü (Debug)** profilini seçebilirsiniz.

Servis kontrollerini çalıştırmak için solution klasöründe şu komutu kullanın.

```sh
dotnet run --project Tests/ParkAndWash.Tests.csproj -c Release
```
