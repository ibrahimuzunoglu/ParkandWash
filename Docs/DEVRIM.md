# Devrim — Oto yıkama

Sorumluluğunuz bu modülün mevcut kodunu öğrenmek, test etmek, raporlamak ve sunmak. Proje .NET 8 Windows Forms ile yazılmış bir ders uygulaması. CarWash klasöründeki C# dosyalarını okuyun. İnceleme dalınız `feature/wash`.

## İncelemeye başlayın

1. Depo paylaşılmışsa daveti kabul edin ve [GitHub rehberindeki](GITHUB_GUIDE.md) klon adımlarını uygulayın. Önceden klonladıysanız proje kökünde `git switch feature/wash` çalıştırın.
2. Windows'ta `ParkAndWash.sln` dosyasını açın. **Solution Explorer** içinde `ParkAndWash/CarWash` klasörünü bulun. Ana `.cs` dosyasına sağ tıklayıp **View Designer** ile kontrolleri görün. **F4** ile seçilen kontrolün `(Name)` ve **⚡** sekmesindeki olayı kontrol edin. **F7** kodu açar.
3. **Debug → Park & Wash - Geliştirici menüsü (Debug)**, ardından **F5** seçin. Aynı senaryoyu açık tutarak müşteri ve çalışan ekranları arasında geçin. Adımların başında senaryoyu sıfırlayın.
4. Bir olayın ilk satırında **F9** basın. Ekranda düğmeye tıklayın, **F10** ile bir sonraki satıra, **F11** ile çağrılan metoda geçin. **Debug → Windows → Locals** değişkenlerin değerini gösterir.

## Dosyalar ve ekranlar

| Dosya | Ne yapar |
|---|---|
| `YikamaFormu.cs` | Paket, ekstra, fiyat, alanlar ve müşteri durumunu gösterir. |
| `YikamaYonetimFormu.cs` | Çalışan için sırayı ve iki alanı gösterir, başlatma ve tamamlama olaylarını bağlar. |
| `YikamaIslemleri.cs` | Fiyatı hesaplar, talep ekler, sırayı düzenler ve durum değiştirir. |
| `Common/Models/YikamaIslemi.cs` | Paket, ekstralar, ücret, sıra zamanı ve durum alanlarını tanımlar. |
| `Common/Sabitler.cs` ve `Common/OrtakVeriler.cs` | Ortak fiyatlar, iki alan ve kayıt listesi. |

## Kodu sırayla izleyin

1. `cmbYikamaPaketi`, `chkCila` ve `chkJantTemizligi` değişince `Secim_Degisti` çalışır. `SelectedIndex` değerini enum paketine çevirir. `switch` paket fiyatını seçer, iki `if` seçili ekstraları ekler. `lblToplamUcret` sonucu gösterir.
2. `btnTalepOlustur` → `TalepOlustur_Click`, araç ve seçimi kontrol eder. Servis açık yıkama kaydı varsa ikinci talebi reddeder. Kayıtta `Ucret`, `TalepZamani`, `Durum = Bekliyor` saklanır. `AlanNumarasi` bu aşamada boştur.
3. `BekleyenYikamalariGetir`, `foreach` ile sadece bekleyenleri seçer. Geçici görüntü listesine ilgili kaydı `while` ile zaman sırasına yerleştirir. Talep saati aynıysa kimliği küçük olan önce gelir.
4. Çalışanda `lstBekleyenAraclar` sırayı, `cmbYikamaAlani` işlem yapılacak 1 veya 2 numaralı alanı gösterir. `btnYikamaBaslat` önce müsaitliği kontrol eder. Sıradaki aracın durumu `Yikaniyor` ve alan numarası seçilen alan olur.
5. `btnYikamaTamamla` seçili alana bakar. Bulduğu kaydı `Tamamlandi` yapar ve alan numarasını `null` yapar. `lblBirinciAlan`, `lblIkinciAlan` ve müşteride `lblYikamaDurumu` yenilenir. Park yeri yıkama boyunca araçta kalır.
6. Müşteride bekleyen kayıt sarı, tamamlanan kayıt yeşil görünür. Açık kayıt olduğu sürece paket ve talep düğmesi kapanır. Ödeme tamamlanana kadar kaydedilmiş ücret durur.

## Test, küçük deneme ve sunum

- Debug **Devrim · Yıkama** → `yikamayaaday` / `Demo123!`. İlk durumda alan 1 dolu, alan 2 boş, 3 araç bekliyor. İç-dış + cila 500 TL, ikisine jant eklenirse 575 TL.
- Talep verin. İkinci talep kapalı ve sıra 4 olmalı. Çalışan ekranında alan 2'yi seçip başlatın, sıradaki plaka alana geçer. İki alan doluyken başlatma kapalıdır. Alan 1'i tamamlayın, `yikama6` hesabında yeşil tamamlandı görünür. [W1–W7 testleri](TEST_CASES.md)
- Kendi denemeniz için `lstBekleyenAraclar` satırında saat ile plakanın sırasını değiştirin. Yalnızca görünen metin değişmeli. Gözlemden sonra geri alın.
- **Kısa anlatım.** “Paket ve ekstraların fiyatını ayrı ayrı topluyoruz. Araç sıraya giriyor. Boş alan seçilince en eski talep başlıyor. Tamamlama alanı serbest bırakıyor, fiyat ödeme için duruyor.”
- **Demo.** 575 TL önizlemeyi gösterin. Çalışan olarak sıranın ilk aracını alan 2'ye alın. Alan 1'i tamamlayıp ilgili müşteride sonucu açın.

## Hocanın sorabileceği sorular

1. **Paketleri neden enum ile tuttunuz?** Üç geçerli paket var. Sayı yerine anlamlı isim kullanılıyor.

2. **ComboBox sırası niye önemli?** `SelectedIndex` enum değerine çevrilir. Tasarım sırası aynı olmalı.

3. **Paket fiyatı nerede?** `Sabitler` içinde. `switch` seçilen sabiti alır.

4. **İç-dış, cila ve jant toplamı kaç?** 350 + 150 + 75 = 575 TL.

5. **CheckBox `Checked` ne verir?** Ekstranın seçili olup olmadığını `bool` olarak verir.

6. **Talep verince ne olur?** Ücret kaydedilir ve durum `Bekliyor` olur.

7. **Neden ikinci talep reddediliyor?** Araç başına bir açık yıkama var. Tamamlanan kayıt ödeme beklerken de açıktır.

8. **Sıra nasıl kuruluyor?** Bekleyen işler en eski talep zamanından başlanarak geçici listeye sıralı eklenir.

9. **İki talep aynı anda görünürse?** Küçük kimlik önce gelir. Bu kural sonucu sabit tutar.

10. **`while` ne yapıyor?** Yeni kaydın geçici listede girmesi gereken yeri arıyor.

11. **Bir alanda iki araç olur mu?** `AlanBosMu` devam eden kayıt bulursa ikinci başlatma reddedilir.

12. **`AlanNumarasi` neden nullable?** Bekleyen veya tamamlanmış araç alanda değildir.

13. **Alan ne zaman boşalır?** Tamamlama durumunu değiştirip alan numarasını temizleyince.

14. **Yıkama sonunda ücret niye silinmez?** Müşteri sonra öder. Ücret ve tamamlandı bilgisi ödeme anına kadar gerekir.

15. **Müşteri durumunu hangi kayıt belirliyor?** `AracinYikamasiniBul` ile bulunan ortak kaydın `Durum` alanı.

16. **Park yeri neden korunuyor?** Yıkama servisi park dizisine yazmaz. Parkı ödeme çıkışı temizler.

17. **`Items.Clear` neyi siler?** Sadece ListBox satırlarını. `OrtakVeriler.Yikamalar` kayıtları durur.

## Rapor ve yardım

Modülün amacını, verinin hangi liste veya diziden geldiğini, seçtiğiniz iki testin beklenen ve gözlenen sonucunu ve ekran görüntülerini [rapor şablonuna](REPORT_TEMPLATE.md) ekleyin. Yaptığınız inceleme ve testleri belirtin. Bir metodu sesli açıklamak ve kendinize soru sordurmak için [öğrenme promptlarını](PROMPTS.md) kullanın.
