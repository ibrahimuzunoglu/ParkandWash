# Entegrasyon rehberi

1. Her geliştirici kendi branch'inde bir görev tamamladığında [TEST_CASES](TEST_CASES.md) içinden ilgili testi çalıştırır ve gözlenen sonucu kaydeder. Diğer modülün yeni işlem oluşturabilmesini bekleyen testlerde önce hazır senaryoyu kullanır.
2. Kendi feature branch'inize `git fetch origin` ve `git merge origin/develop` ile ortak değişiklikleri alın. Çakışan kendi modülünüzü çözün. Ortak dosya çakışmasını ekipçe değerlendirin.
3. GitHub'da `base: develop` ve `compare: feature/…` seçin. Şablonu doldurun. Windows derlemesini ve varsa ekip incelemesini tamamlayıp PR'ı birleştirin.
4. Forma veri aktarmak için `AppData.CurrentUser` ve `UserService.GetCurrentVehicle()` kullanın. [Metot sözleşmelerindeki](METHOD_CONTRACTS.md) form kurucuları sabittir. Modal ekran kapandığında üst pencereye dönülür. Ekranı tekrar açtığınızda güncel kayıtları yükleyin.
5. Kendi servisinizdeki TODO'yu aynı imzayla değiştirin. Hatalı işleme başlamadan doğrulama yapın. Yeni yerel kullanıcı/araç/sipariş listesi açmadan `AppData` kayıtlarını kullanın. Geçici önizleme ve gerçek veri yazma ayrı adımlardır.
6. Birleştirmeden sonra Debug menüsünde kullanıcı ve çalışan ekranlarını açın. Normal uygulamada müşteri oluşturun, park edin, yıkama isteyin, hesap değiştirip çalışan olarak başlatın ve tamamlayın. Müşteriye dönüp ödeme yapın. Geçmişi, yeşil park yerini ve günlük geliri kontrol edin. Çıkışı ikinci kez deneyin.
7. Bir hata varsa senaryo adımlarıyla GitHub issue açın ve ilgili modül sahibine atayın. Sahip kendi branch'inde düzeltip yeni PR açar. Ortak veri değişikliği gerektiren karar ekipçe alınır.
8. Release derlemesi `Development` ekranlarını ve `TestData` dosyasını kapsam dışı bırakır. `--dev` Release'te etkisizdir. Normal girişte `InitializeNormal()` boş veri ve çalışan hesabıyla başlar. Debug menüsündeki **Normal uygulamayı aç** seçeneği önce menüyü kapatır, sonra örnek kayıtları temizler.
9. [Teslim testleri](TEST_CASES.md) tamamlandığında `develop` → `main` PR'ı açın. Windows'ta normal girişin açıldığını ve tüm formların Designer'da görünebildiğini doğrulayın.
