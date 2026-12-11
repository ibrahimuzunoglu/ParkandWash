# Metot sözleşmeleri

Metotlar statiktir ve orijinal dört modül klasöründedir. Araç kimliği müşteride `AktifMusterininAraci()` ile alınır. `bool` dönen işlem başarısızsa `false` verir. `out string mesaj` kullanıcıya gösterilecek kısa durum metnidir. Testler zamanı parametre olarak verebilir. Formlar `DateTime.Now` kullanır.

## KullaniciIslemleri

| Public imza | İşlev |
|---|---|
| `bool KullaniciKaydet(string ad, string soyad, string kullaniciAdi, string sifre, string plaka, string marka, string model, out string mesaj)` | Boş alanı, tekrar kullanıcı adını ve boşluk/harf farkıyla tekrar plakayı reddeder. Bir kullanıcı ve bağlı araç ekler. |
| `bool GirisYap(string kullaniciAdi, string sifre, out string mesaj)` | Kullanıcı adında kenar boşluğu ve harf farkı kabul edilir. Şifre bire bir eşleşir. Başarıda oturum açılır. |
| `void OturumuKapat()` | Aktif hesabı temizler. Hizmetleri korur. |
| `Arac? AktifMusterininAraci()` | Müşteriye bağlı tek aracı veya `null` döndürür. |

## OtoparkIslemleri

| Public imza | İşlev |
|---|---|
| `bool AracParkEt(int aracKimligi, int parkNumarasi, DateTime girisSaati, out string mesaj)` | Kayıtlı aracı, park aralığını, boş yeri ve çifte parkı kontrol eder. |
| `decimal OtoparkUcretiHesapla(int aracKimligi, DateTime simdi)` | Park yoksa veya saat geçersizse 0; giriş anından itibaren minimum 50 TL, başlayan her saat 50 TL. |
| `bool ParkYeriniBosalt(int aracKimligi)` | Park yerindeki doluluk, araç ve saat alanlarını temizler. |
| `ParkYeri? AracinParkYeriniBul(int aracKimligi)` | Dolu yeri veya `null` döndürür. |
| `int BosYerSayisiniBul()` | Dizi içindeki boş yerleri sayar. |

## YikamaIslemleri

| Public imza | İşlev |
|---|---|
| `decimal YikamaUcretiHesapla(YikamaPaketi paket, bool cila, bool jantTemizligi)` | Seçili paket ve ekstraları toplar. Bilinmeyen paket 0 TL. |
| `bool YikamaTalebiOlustur(int aracKimligi, YikamaPaketi paket, bool cila, bool jantTemizligi, DateTime talepZamani, out string mesaj)` | Fiyatı kaydeder ve sıraya alır. Araçta açık kayıt varsa reddeder. |
| `List<YikamaIslemi> BekleyenYikamalariGetir()` | Bekleyen kayıtları talep zamanı ve kimlik sırasıyla döndürür. |
| `bool YikamaBaslat(int alanNumarasi, out string mesaj)` | Seçilen boş alana sıradaki aracı alır. |
| `bool YikamaTamamla(int alanNumarasi, out string mesaj)` | Alandaki yıkamayı tamamlar, alanı boşaltır. Kayıt ödemeye kadar kalır. |
| `YikamaIslemi? AracinYikamasiniBul(int aracKimligi)` | Araçtaki aktif yıkama veya `null`. |
| `YikamaIslemi? AlandakiYikamayiBul(int alanNumarasi)` | Alandaki devam eden yıkama veya `null`. |
| `bool AlanBosMu(int alanNumarasi)` | Numara 1 veya 2 ve aktif yıkama yoksa `true`. |

## OdemeIslemleri

| Public imza | İşlev |
|---|---|
| `bool CikisYapabilirMi(int aracKimligi, out string mesaj)` | Bekleyen veya devam eden yıkamayı ve hizmeti olmayan aracı reddeder. |
| `Odeme ToplamUcretHesapla(int aracKimligi, DateTime simdi)` | Önizleme hazırlar. İki ücret pozitifse park üzerinden indirim uygular. |
| `bool OdemeYap(int aracKimligi, DateTime simdi, out string mesaj)` | Oturuma ait aracı ve ödeme koşullarını kontrol eder, geçmişe yazar, parkı boşaltır ve ödenmiş yıkamayı siler. |
| `List<Odeme> MusteriGecmisiniGetir(int kullaniciKimligi)` | Müşterinin ödemelerini döndürür. |
| `void GunlukKazanciHesapla(DateTime gun, out decimal otoparkGeliri, out decimal yikamaGeliri, out decimal toplamKazanc, out int aracSayisi)` | Seçili günün ödemelerinden net parkı, yıkamayı, toplamı ve farklı araç sayısını hesaplar. |

## Form bağlantıları

`GirisFormu`, `KayitFormu` ve role göre `MusteriFormu` ya da `CalisanFormu` açar. Müşteri `OtoparkFormu`, `YikamaFormu`, `OdemeFormu` ve `GecmisFormu` ekranlarına gider. Çalışan `OtoparkDurumFormu`, `YikamaYonetimFormu` ve `GunlukKazancFormu` açar.
