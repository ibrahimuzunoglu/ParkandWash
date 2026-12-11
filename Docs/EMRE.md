# Emre — Otopark

Sorumluluğunuz bu modülün mevcut kodunu öğrenmek, test etmek, raporlamak ve sunmak. Proje .NET 8 Windows Forms ile yazılmış bir ders uygulaması. Parking klasöründeki C# dosyalarını okuyun. İnceleme dalınız `feature/parking`.

## İncelemeye başlayın

1. Depo paylaşılmışsa daveti kabul edin ve [GitHub rehberindeki](GITHUB_GUIDE.md) klon adımlarını uygulayın. Önceden klonladıysanız proje kökünde `git switch feature/parking` çalıştırın.
2. Windows'ta `ParkAndWash.sln` dosyasını açın. **Solution Explorer** içinde `ParkAndWash/Parking` klasörünü bulun. Ana `.cs` dosyasına sağ tıklayıp **View Designer** ile kontrolleri görün. **F4** ile seçilen kontrolün `(Name)` ve **⚡** sekmesindeki olayı kontrol edin. **F7** kodu açar.
3. **Debug → Park & Wash - Geliştirici menüsü (Debug)**, ardından **F5** seçin. Aynı senaryoyu açık tutarak müşteri ve çalışan ekranları arasında geçin. Adımların başında senaryoyu sıfırlayın.
4. Bir olayın ilk satırında **F9** basın. Ekranda düğmeye tıklayın, **F10** ile bir sonraki satıra, **F11** ile çağrılan metoda geçin. **Debug → Windows → Locals** değişkenlerin değerini gösterir.

## Dosyalar ve ekranlar

| Dosya | Ne yapar |
|---|---|
| `OtoparkFormu.cs` | Müşterinin 12 park düğmesini, sayaçlarını, park süresini ve anlık ücretini gösterir. |
| `OtoparkDurumFormu.cs` | Çalışan için 12 yeri durum, plaka ve giriş saatiyle listeler. |
| `OtoparkIslemleri.cs` | Geçerli aracı ve boş yeri kontrol eder, parkı kaydeder, ücreti ve boş yerleri hesaplar. |
| `Common/Models/ParkYeri.cs` | Yer numarası, doluluk, araç kimliği ve giriş saati. |
| `Common/OrtakVeriler.cs` ve `Common/Sabitler.cs` | Paylaşılan dizi, fiyat ve kapasite. |

## Kodu sırayla izleyin

1. Designer'da `btnPark05` seçin. Özelliklerde `Tag` değeri `5`, Click olayı `ParkYeri_Click`. Diğer 11 düğme de aynı olaya bağlıdır. `gonderen` tıklanan butondur. `int.TryParse` `Tag` içindeki numarayı güvenle okur.
2. `AktifMusterininAraci()` oturumdaki aracın `Kimlik` değerini verir. `AracParkEt` önce aracın kaydını, numaranın 1–12 aralığını, aracın parkta olup olmadığını ve yerin boşluğunu kontrol eder. Başarılıysa `DoluMu`, `AracKimligi` ve `GirisSaati` birlikte yazılır.
3. `ParkYerleriniGuncelle` metodu butonlar ve park yerlerini aynı indeksle `for` döngüsünde gezer. Yeşil boş buton açıktır, kırmızı dolu buton kapalıdır. `lblBosYer`, `lblDoluYer` ve `lblSaatlikUcret` güncellenir.
4. `tmrParkSuresi` bir saniyede bir `ParkSuresi_Tick` olayını çalıştırır. `ParkSuresiniGuncelle` içinde `parkSuresi` bir `TimeSpan` değeridir. `lblParkBilgisi`, `lblParkSuresi` ve `lblGuncelUcret` böyle yenilenir.
5. Ücret için süreyi saate bölüp `Math.Ceiling` ile yukarı yuvarlarız. Minimum bir saat vardır. Tam 60 dakika 50 TL, 60 dakika + bir tick veya 80 dakika 100 TL. `decimal` sonucu `Sabitler.SaatlikOtoparkUcreti` ile çarparız.
6. Çalışan ekranında `btnYenile` → `Yenile_Click`. `dgvParkYerleri.Rows.Clear()` eski gösterimi temizler. `foreach` ile her park için satır eklenir. Plaka `OrtakVeriler.AracBul` ile bulunur.

## Test, küçük deneme ve sunum

- Debug **Emre · Otopark** → `parketmemis` / `Demo123!`. Başlangıçta 4 dolu ve 8 boş görünmeli. P05'e tıklayıp kırmızı, 5 dolu ve 7 boş olduğunu görün. P06 ile ikinci parkı deneyin.
- Senaryoyu sıfırlayıp `parketmis` hesabını açın. Yaklaşık 80 dakika ve 100 TL beklenir. Çalışan otopark durumunda plakayı ve giriş saatini görün. [P1–P7 testleri](TEST_CASES.md)
- Kendi deneme değişikliğiniz olarak `lblParkSuresi` yazısının ön ekini değiştirin ya da Timer aralığını Designer'da 1000'den 2000'e çıkarın. Davranışı gözleyip eski değere dönün.
- **Kısa anlatım.** “Dizi sabit 12 yer tutuyor. Düğme numarasını dizi indeksine çeviriyoruz. Kontroller geçince parkı kaydediyoruz. Geçen zamandan başlayan saat ücretini hesaplıyoruz.”
- **Demo.** P05'i seçin, ikinci denemeyi reddettirin, süre ve ücreti gösterin. Ardından çalışan ekranında P05'in plakasını ve giriş saatini gösterin.

## Hocanın sorabileceği sorular

1. **Park yerleri neden dizi?** Kapasite sabit 12. Her yer aynı tipte ve sıra numarasıyla erişilebilir.

2. **P05 hangi indekste?** 4. C# dizilerinin ilk indeksi 0.

3. **İndeks sınırını neden kontrol ettik?** 0 veya 13 gibi numaralar dizide geçersiz olur.

4. **Aynı araç ikinci yeri neden alamaz?** `AracinParkYeriniBul` dolu bir kayıt bulursa metot yazma yapmadan döner.

5. **`Tag` ne tutar?** O düğmenin park numarasını.

6. **`TryParse` ne kazandırır?** Sayıya çevrilemeyen değerde hata fırlatmadan `false` döndürür.

7. **Renk nerede değişir?** `ParkYerleriniGuncelle`, `BackColor` değerini doluluğa göre ayarlar.

8. **Dolu düğme niye kapatılır?** Kullanıcının dolu yeri seçmesini engellemek için. Servis de doluluğu doğrular.

9. **Neden `for`?** Aynı sıradaki buton ve park yerini eşleştiririz.

10. **Nerede `foreach`?** Boş yer sayarken ve çalışan tablosuna satır eklerken.

11. **`DateTime` ne tutar?** Girişin tarihini ve saatini.

12. **`TimeSpan` ne tutar?** Şimdiki zaman ile giriş arasındaki süreyi.

13. **`DateTime?` içindeki soru işareti ne?** Boş yerin giriş saati olmayabilir. Alan `null` olabilir.

14. **1 saat 20 dakika ne kadar?** İkinci saat başlamıştır. 2 × 50 = 100 TL.

15. **Tam 1 saat ne kadar?** `Math.Ceiling` tam 1 dönünce 50 TL.

16. **Timer veri kaydediyor mu?** Ekrandaki süre ve ücreti yeniden gösterir. Park kaydını ilk tıklama yapar.

17. **Ödeme parkı nasıl boşaltır?** `ParkYeriniBosalt` doluluğu false, aracı ve giriş saatini null yapar.

## Rapor ve yardım

Modülün amacını, verinin hangi liste veya diziden geldiğini, seçtiğiniz iki testin beklenen ve gözlenen sonucunu ve ekran görüntülerini [rapor şablonuna](REPORT_TEMPLATE.md) ekleyin. Yaptığınız inceleme ve testleri belirtin. Bir metodu sesli açıklamak ve kendinize soru sordurmak için [öğrenme promptlarını](PROMPTS.md) kullanın.
