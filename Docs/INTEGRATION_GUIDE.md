# Entegrasyon ve teslim

1. Normal girişle [uçtan uca senaryoyu](TEST_CASES.md) çalıştırın. Takip sırası `KullaniciIslemleri` → `OtoparkIslemleri` → `YikamaIslemleri` → `OdemeIslemleri`. Aynı araç kimliği park, yıkama ve ödeme kaydını birbirine bağlar.
2. Formları `ShowDialog(this)` ile açın. Müşteri ekranları `AktifMusterininAraci` ile aracı alır. Form kapanınca üst ekran geri gelir. Giriş ekranında panel kapanınca oturum temizlenir. `OrtakVeriler` program açıkken kalır.
3. Ödeme uygunluğunu yıkama durumuna göre sınayın. Yıkama sırasında parkı açmayın. Ücretlendirilen tamamlanmış yıkama ödeme sonunda aktif listeden çıkar. Rapor, yıkama ve park listelerinden gelir toplamaz.
4. Yeni bir değişiklikte kendi branch'inde derleyip test edin. `git fetch origin` ve `git merge origin/develop` ile güncel hali alın. `feature/...` → `develop` PR'ında Windows işinin sonucunu ve yapılan manuel testleri paylaşın. Hatalı modülün inceleme sahibi kendi dosyalarını kontrol eder.
5. Normal açılış `GirisFormu` ile yapılır. Debug'da `--dev` ile `DenemeMenusu` açılır. Normal uygulama seçeneği örnekleri temizler. Release, menü ve örnek verilerin kaynaklarını dışarıda bırakır.
6. Windows'ta Debug, Release, Designer ve manuel demo kontrolünden sonra teslim sürümü için `develop` → `main` PR'ı açın. [GitHub adımları](GITHUB_GUIDE.md)
