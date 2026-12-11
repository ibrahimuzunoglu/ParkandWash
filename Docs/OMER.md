# Ömer — Kayıt, giriş ve paneller

Sorumluluğunuz bu modülün mevcut kodunu öğrenmek, test etmek, raporlamak ve sunmak. Proje .NET 8 Windows Forms ile yazılmış bir ders uygulaması. Users klasöründeki C# dosyalarını okuyun. İnceleme dalınız `feature/users`.

## İncelemeye başlayın

1. Depo paylaşılmışsa daveti kabul edin ve [GitHub rehberindeki](GITHUB_GUIDE.md) klon adımlarını uygulayın. Önceden klonladıysanız proje kökünde `git switch feature/users` çalıştırın.
2. Windows'ta `ParkAndWash.sln` dosyasını açın. **Solution Explorer** içinde `ParkAndWash/Users` klasörünü bulun. Ana `.cs` dosyasına sağ tıklayıp **View Designer** ile kontrolleri görün. **F4** ile seçilen kontrolün `(Name)` ve **⚡** sekmesindeki olayı kontrol edin. **F7** kodu açar.
3. **Debug → Park & Wash - Geliştirici menüsü (Debug)**, ardından **F5** seçin. Aynı senaryoyu açık tutarak müşteri ve çalışan ekranları arasında geçin. Adımların başında senaryoyu sıfırlayın.
4. Bir olayın ilk satırında **F9** basın. Ekranda düğmeye tıklayın, **F10** ile bir sonraki satıra, **F11** ile çağrılan metoda geçin. **Debug → Windows → Locals** değişkenlerin değerini gösterir.

## Dosyalar ve ekranlar

| Dosya | Ne yapar |
|---|---|
| `GirisFormu.cs` | Giriş alanlarını, hata mesajını ve role göre form açmayı yönetir. |
| `KayitFormu.cs` | Ad, soyad, kullanıcı adı, şifre, plaka, marka ve model bilgilerini alır. |
| `MusteriFormu.cs` ve `CalisanFormu.cs` | Rolün kullanabildiği alt formları açar. Müşteri adı ve araç bilgisi, çalışan adı ve hesabı görünür. |
| `KullaniciIslemleri.cs` | Boş ve tekrar eden kaydı kontrol eder, kullanıcı ile aracı ekler, giriş ve çıkış yapar. |
| `Common/Models/Kullanici.cs` ve `Arac.cs` | Hesap, rol ve araç alanlarını içerir. |

## Kodu sırayla izleyin

1. Designer'da `txtAd`, `txtSoyad`, `txtKullaniciAdi`, `txtSifre`, `txtPlaka`, `txtMarka` ve `txtAracModeli` alanlarını bulun. Kayıttaki `btnKayitOl` Click olayı `Kayit_Click`. Alanların `Text` değerlerini servis metoduna aynı sırayla gönderir.
2. `KullaniciKaydet`, `string.IsNullOrWhiteSpace` ile boş alanı yakalar. `Trim` kullanıcı adının iki ucunu temizler. `foreach` ile listelerde kullanıcı adı ve plaka aranır. `PlakayiDuzenle` karşılaştırma için boşlukları kaldırır ve harfleri büyütür.
3. `kullaniciKimligi` ve `aracKimligi` kendi listelerinde en büyük kimliğin bir fazlasıdır. `yeniArac.KullaniciKimligi` müşteriyi araca bağlar. Hata varsa iki liste değişmez. Başarıda `DialogResult.OK` ile kayıt formu kapanır, giriş formu kullanıcı adını alır.
4. Girişte `btnGiris` → `Giris_Click` → `GirisYap`. Kullanıcı adında harf farkı kabul edilir. Şifre bire bir karşılaştırılır, `UseSystemPasswordChar` yazıyı ekranda gizler. `lblDurum` başarısızlık mesajını, doğru şifre sonrası rol uygun paneli gösterir.
5. `Panel_Load` anında `AktifMusterininAraci` bilgiyi getirir. Müşteri düğmeleri dört, çalışan düğmeleri üç form açar. Alt form `ShowDialog(this)` ile açılır. `Cikis_Click` mevcut hesabı temizler ve paneli kapatır. Park, yıkama ve ödeme ortak listelerde kalır.

Bu modül hizmet ücretlerini hesaplamaz. Park ve yıkama formlarının doğru araçla çalışması için aktif müşteri ve aracı sağlar. Aynı kayıt kimliği daha sonra ödeme geçmişini bağlar.

## Test, küçük deneme ve sunum

- Debug **Ömer · Kullanıcılar** → `musteri1` / `Demo123!` ve `calisan` / `ParkDemo8!`. Yanlış şifre, doğru müşteri girişi ve çalışan girişi deneyin. Panel düğmelerini tek tek açıp kapatın.
- Yeni kayıtta bir alanı boş bırakın. Sonra `MUSTERI1` veya `34pw102` ile tekrar deneyin. Son olarak `06 PW 999` ve yeni kullanıcı adı ile kaydolup giriş yapın. [U1–U7 testleri](TEST_CASES.md)
- Küçük deneme olarak Designer'da `btnGiris` düğmesinin görünen `Text` değerini değiştirin. Aynı Click olayının çalıştığını test edip geri alın.
- **Kısa anlatım.** “Önce form alanlarını okuyoruz. Boş veya tekrar değer varsa listeye eklemiyoruz. Kullanıcı kimliği araca bağlanıyor. Girişte rolüne göre ekran açılıyor, çıkışta sadece aktif hesap temizleniyor.”
- **Demo.** Boş kayıt, tekrar plaka, yeni kayıt, yanlış şifre, müşteri panelindeki plaka ve çalışan paneli sırasıyla gösterilebilir.

## Hocanın sorabileceği sorular

1. **Neden iki ayrı liste var?** Kullanıcı hesap bilgisi, araç plaka ve model bilgisi tutar. Kullanıcı kimliği aracı bağlar.

2. **`List` neden kullanıldı?** Kayıt sayısı program açıkken artabilir.

3. **Boşluklardan oluşan kullanıcı adı kabul edilir mi?** Hayır. `IsNullOrWhiteSpace` bunu da boş sayar.

4. **`Trim` ne yapar?** Metnin başındaki ve sonundaki boşluğu kaldırır.

5. **`34 PW 102` ve `34pw102` neden aynı?** Karşılaştırmada boşluklar atılır ve harfler büyütülür.

6. **`Musteri1` ve `musteri1` neden aynı?** `OrdinalIgnoreCase` harf farkını yok sayar.

7. **Şifrede büyük harf farkı kabul edilir mi?** Hayır, şifre bire bir karşılaştırılır.

8. **Şifrenin ekranda gizlenmesi nasıl?** TextBox `UseSystemPasswordChar` özelliği açık.

9. **Bu gerçek kimlik doğrulama mı?** Ders örneği. Hesaplar bellekte, örnek şifreler eğitim için.

10. **Kimlik neden kullanıcı sayısı artı bir değil?** Örnek veride kimlikler atlayabilir. En büyük kimliğin bir fazlası çakışmayı önler.

11. **Kayıt hata verirse ne değişir?** Kullanıcı ve araç listeleri olduğu gibi kalır.

12. **Rolü hangi alan tutar?** `Kullanici.Rol`, `Musteri` veya `Calisan` değeridir.

13. **Çalışan girişinde araç neden null?** Çalışan bir hizmete müşteri aracıyla katılmaz.

14. **`ShowDialog` ne yapar?** Alt pencere kapanıncaya kadar üst ekranın tıklanmasını engeller.

15. **Giriş formu panel açılınca ne olur?** `Hide` ile gizlenir, panel kapanınca `Show` ile geri gelir.

16. **Çıkışta ne silinir?** Yalnızca `AktifKullanici`. Araç ve hizmet listeleri korunur.

17. **Normal girişte `musteri1` niye yok?** O hesap Debug verisidir. Normalde müşteri kayıttan oluşturulur.

## Rapor ve yardım

Modülün amacını, verinin hangi liste veya diziden geldiğini, seçtiğiniz iki testin beklenen ve gözlenen sonucunu ve ekran görüntülerini [rapor şablonuna](REPORT_TEMPLATE.md) ekleyin. Yaptığınız inceleme ve testleri belirtin. Bir metodu sesli açıklamak ve kendinize soru sordurmak için [öğrenme promptlarını](PROMPTS.md) kullanın.
