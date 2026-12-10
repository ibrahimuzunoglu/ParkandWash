# Sorun giderme

| Belirti | İlk kontrol |
|---|---|
| Solution açılamıyor | Zip içinden çalışıyorsanız önce çıkarın. Kök `ParkAndWash.sln` dosyasını açın. |
| `dotnet` bulunamadı | Windows'ta Visual Studio Installer'dan .NET 8 SDK ve .NET desktop development bileşenlerini kontrol edin. `dotnet --info` ile doğrulayın. |
| Windows hedefleme/restore hatası | Projede `EnableWindowsTargeting` var. İlk derlemede Windows Desktop hedefleme paketi gerekiyorsa NuGet erişimini kontrol edin. macOS'ta çalıştırma ve Designer adımlarını Windows'a taşıyın. |
| Designer açılmıyor | Windows'ta Ctrl+Shift+B ile ilk derleme hatasını düzeltin. Formun ana `.cs` dosyasında Shift+F7 kullanın. Parametresiz kurucuda `InitializeComponent()` çağrısını koruyun. |
| Düğme olayının koduna gelmiyor | F4 → yıldırım → Click satırındaki metot adını kontrol edin. Olayı tekrar ekleyerek iki kez bağlamayın. |
| Test müşterisi bulunamadı | Debug profilini, senaryoyu ve müşteri açılır listesini kontrol edin. **Normal uygulamayı aç** örnek veriyi boşaltır. |
| Ödeme/kayıt/park/yıkama geliştiriliyor mesajı | Servisteki ilgili TODO henüz açık. Önce örnek kayıtlarla ekranı test edin. |
| Beklenen bir önceki veri kayboldu | Senaryo değiştirildiğinde veya sıfırlanınca örnek veriler yeniden kurulur. Aynı senaryoda ekran kapatıp açmak veriyi korur. |
| 3 saatlik park artık 200 TL | Gerçek saat ilerledikçe dördüncü saat başlar. Testi sıfırlayın veya sabit saatle sınırı kontrol edin. |
| GitHub 404 | Private davetin kabulünü, doğru hesabı ve repo adresini kontrol edin. |
| Push reddedildi | `git branch --show-current` ile kendi feature branch'inizde olduğunuzu kontrol edin. `git fetch origin` ile uzak durumu kontrol edin. Force push kullanmayın. |
| Birleştirme çakışması | [GitHub rehberindeki](GITHUB_GUIDE.md) çakışma adımlarını izleyin. |
