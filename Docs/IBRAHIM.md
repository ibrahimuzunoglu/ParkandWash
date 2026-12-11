# İbrahim — Ödeme, geçmiş ve kazanç

Sorumluluğunuz bu modülün mevcut kodunu öğrenmek, test etmek, raporlamak ve sunmak. Proje .NET 8 Windows Forms ile yazılmış bir ders uygulaması. Payment klasöründeki C# dosyalarını okuyun. İnceleme dalınız `feature/payment`.

## İncelemeye başlayın

1. Depo paylaşılmışsa daveti kabul edin ve [GitHub rehberindeki](GITHUB_GUIDE.md) klon adımlarını uygulayın. Önceden klonladıysanız proje kökünde `git switch feature/payment` çalıştırın.
2. Windows'ta `ParkAndWash.sln` dosyasını açın. **Solution Explorer** içinde `ParkAndWash/Payment` klasörünü bulun. Ana `.cs` dosyasına sağ tıklayıp **View Designer** ile kontrolleri görün. **F4** ile seçilen kontrolün `(Name)` ve **⚡** sekmesindeki olayı kontrol edin. **F7** kodu açar.
3. **Debug → Park & Wash - Geliştirici menüsü (Debug)**, ardından **F5** seçin. Aynı senaryoyu açık tutarak müşteri ve çalışan ekranları arasında geçin. Adımların başında senaryoyu sıfırlayın.
4. Bir olayın ilk satırında **F9** basın. Ekranda düğmeye tıklayın, **F10** ile bir sonraki satıra, **F11** ile çağrılan metoda geçin. **Debug → Windows → Locals** değişkenlerin değerini gösterir.

## Dosyalar ve ekranlar

| Dosya | Ne yapar |
|---|---|
| `OdemeFormu.cs` | Otopark, yıkama, indirim ve toplamı gösterir. Ödeme sonucunda MessageBox açar. |
| `GecmisFormu.cs` | Oturumdaki müşterinin ödenmiş işlemlerini tarih ve ücretle gösterir. |
| `GunlukKazancFormu.cs` | Çalışan için tarih seçimi, gelir toplamları, doluluk ve ödeme tablosu. |
| `OdemeIslemleri.cs` | Önizleme, uygunluk, ödeme, geçmiş ve gün hesabı. |
| `Common/Models/Odeme.cs` ve `Common/Sabitler.cs` | Makbuz alanları, ücret ve indirim sabitleri. |

## Kodu sırayla izleyin

1. `Yenile_Click`, `AktifMusterininAraci` ile aracı alır. `ToplamUcretHesapla` dönen nesnesindeki `OtoparkUcreti`, `YikamaUcreti`, `Indirim` ve `ToplamUcret`, dört etikete yazılır. Nesne önizleme aşamasında geçmişe eklenmez.
2. Park tutarı park servisinden gelir. Yıkama tutarı yalnızca `Tamamlandi` ise eklenir. İki ücret pozitifse `indirim = otoparkUcreti × 0.20`. Otopark 150, yıkama 350 TL ise indirim 30 ve toplam 470.
3. `CikisYapabilirMi` bekleyen ve devam eden yıkamada `false` döndürür. Bu durumda `btnOdemeYap.Enabled` false olur. Hiç aktif hizmet yoksa düğme yine kapanır.
4. `btnOdemeYap` → `OdemeYap_Click` → `OdemeYap`. Servis araç sahipliğini ve çıkış koşullarını yeniden kontrol eder. Geçerli ödemeyi `OrtakVeriler.Odemeler` listesine ekler, parkı boşaltır, ödenen yıkamayı kaldırır. İkinci tıklamaya ücretlendirecek kayıt kalmaz. MessageBox sonucu ekranda verir.
5. `dgvGecmis`, `MusteriGecmisiniGetir` listesini son satırdan başlayarak `for` ile gösterir. `dtpGun` veya `btnYenile` günlük raporu yeniler. `GunlukKazanciHesapla` `foreach` ile yalnızca aynı güne ait ödemeleri toplar.
6. `otoparkGeliri` indirim düşülmüş park ücretidir. `yikamaGeliri` tam yıkama ücretidir. `aracKimlikleri` aynı gün bir aracı bir kez saymaya yarar. `lblDoluluk` seçilen günün geliri yerine o andaki park durumunu gösterir.

## Test, küçük deneme ve sunum

- Debug **İbrahim · Ödeme** → `birlesik` / `Demo123!`. Veri yüklendikten sonra birkaç dakika içinde 470 TL görünür. Ödeyin, geçmişte ödenen tutarı ve çalışan raporunda doluluğun bir azaldığını görün. `yikamabekliyor` ve `yikaniyor` hesaplarında düğme kapalı olmalı.
- Ödeme senaryosunu sıfırlayıp çalışan günlük kazanç ekranını açın. Bugün net park 80, yıkama 350, toplam 430 TL ve bir araç. Dün 50 TL. [O1–O8 testleri](TEST_CASES.md)
- Küçük deneme olarak `dgvGecmis` sütununun görünen “Ödenen (TL)” başlığını “Toplam (TL)” yapın. Rakam değişmemeli. Sonra geri alın.
- **Kısa anlatım.** “Park ve tamamlanan yıkamayı topluyoruz. İki hizmet varsa parkın yüzde yirmisini düşüyoruz. Başarılı ödeme geçmişe yazılır ve açık hizmetler kapanır.”
- **Demo.** 470 TL önizlemeyi, ödeme MessageBox'ını ve ikinci ödeme engelini gösterin. Ayrı sıfırlamada bekleyen yıkamanın çıkışı engellemesini ve günlük raporu açın.

## Hocanın sorabileceği sorular

1. **Neden `decimal`?** Para hesabında ondalık değerleri güvenli biçimde toplamak için.

2. **Otopark hesabı nereden geliyor?** `OtoparkIslemleri.OtoparkUcretiHesapla`, giriş ve şimdi farkından hesaplıyor.

3. **Yıkama tutarı ne zaman alınır?** Kaydın durumu `Tamamlandi` olduğunda.

4. **İndirim hangi tutar üzerinden?** Otopark ücretinin %20’si.

5. **150 park, 350 yıkama toplam kaç?** 150 + 350 − 30 = 470 TL.

6. **Sadece yıkamada indirim var mı?** Yok. İndirim için iki ücretin de sıfırdan büyük olması gerekir.

7. **Önizleme ile ödeme farkı ne?** İlki tutar nesnesini döndürür. İkincisi geçmiş ve hizmet kayıtlarını günceller.

8. **Bekleyen yıkamada ne olur?** Çıkış uygunluğu false ve düğme kapalı olur.

9. **Servis neden düğmeye ek olarak kontrol ediyor?** Durum değişmiş olabilir. Kural ödeme anında da geçerli olmalı.

10. **Başka müşterinin ödemesi mümkün mü?** Ödeme aracı, aktif müşterinin aracıyla eşleşmelidir.

11. **Ödenince hangi listeler değişir?** Ödemeye kayıt eklenir, park boşaltılır ve tamamlanan yıkama aktif listeden kaldırılır.

12. **Aynı işlem neden tekrar alınmaz?** Önceki hizmetler artık açık değildir.

13. **Aynı araç yeni hizmet alırsa?** Yeni park veya yıkama yeni bir işlem olarak ödenebilir.

14. **Geçmiş hangi kimlikle süzülür?** Ödemenin `KullaniciKimligi` alanıyla.

15. **Günlük gelirde neden `Date` kullanılır?** Saat ve dakika farklı olsa da aynı takvim gününü bulur.

16. **Park geliri ve yıkama geliri ayrımı nasıl?** Parkta indirim düşülür, yıkama tutarı tam eklenir.

17. **Bir araç aynı gün iki ödeme yaparsa kaç araç sayılır?** Gelir iki kez eklenir, araç kimliği sayaçta bir kez yer alır.

## Rapor ve yardım

Modülün amacını, verinin hangi liste veya diziden geldiğini, seçtiğiniz iki testin beklenen ve gözlenen sonucunu ve ekran görüntülerini [rapor şablonuna](REPORT_TEMPLATE.md) ekleyin. Yaptığınız inceleme ve testleri belirtin. Bir metodu sesli açıklamak ve kendinize soru sordurmak için [öğrenme promptlarını](PROMPTS.md) kullanın.
