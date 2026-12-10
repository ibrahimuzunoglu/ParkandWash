# Geliştirme kuralları

- Herkes kendi modülünde çalışır ve yalnızca kendi feature branch'ine push eder. Başka modülün formu, Designer dosyası, kaynağı veya servisine müdahale edilmez.
- `Common` modelleri, ortak fiyatlar, `AppData`, `Development`, `Program.cs`, proje ayarları ve metot sözleşmeleri bireysel değişiklik alanı dışındadır. Ortak altyapı değişikliği ekipçe değerlendirilir ve ayrı PR ile yapılır.
- Public form ve metot adları, parametreleri ve dönüş tipleri korunur. Modül bağımsız test verisiyle çalıştırılabilir durumda tutulur.
- Her geliştirici kendi hatasını düzeltir, başarı kriterlerini kontrol eder, testini ve modül raporunu hazırlar. Entegrasyon sırasında sorun yaşayan modülün sahibi düzeltmesini kendi branch'inde yapar.
- Türkçe kullanıcı arayüzü ve geliştirici açıklamaları kullanılır. Sınıf, metot ve değişken adları İngilizcedir. Form düzeni Visual Studio Designer'dan düzenlenir ve renkler `Theme` ile uyumlu tutulur.
- Para `decimal`, saat `DateTime` kullanır. Diziler, listeler ve temel döngüler yeterlidir. Proje dışı özellik, veri tabanı ve gereksiz paket eklenmez.
- Debug test verileri normal başlangıca taşınmaz. GitHub şifreleri ve token'lar repoya girmez.
- Küçük commit'ler oluşturun. PR'da değişen dosyaları, gözlenen test sonuçlarını ve eksikleri yazın. Feature → develop ve teslimde develop → main akışını izleyin.
- İnceleme sırayla yapılabilir. Modül sahibi ilk teşhis ve düzeltmeden sorumludur. Ortak kararlar dört kişilik ekibindir.
