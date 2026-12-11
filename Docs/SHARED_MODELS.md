# Ortak modeller

`OrtakVeriler` uygulama açıkken tüm modüllerin aynı kayıtları görmesini sağlar. Müşteri ve çalışan aynı programda hesap değiştirdiğinde sadece `AktifKullanici` değişir. Bir form kapandığında servis kaydı durur.

| Model | Alanlar |
|---|---|
| `Kullanici` | `Kimlik`, `Ad`, `Soyad`, `KullaniciAdi`, `Sifre`, `Rol` (`Musteri` veya `Calisan`) |
| `Arac` | `Kimlik`, `KullaniciKimligi`, `Plaka`, `Marka`, `Model` |
| `ParkYeri` | `Numara`, `DoluMu`, `AracKimligi` (`int?`), `GirisSaati` (`DateTime?`) |
| `YikamaIslemi` | `Kimlik`, `AracKimligi`, `Paket`, `CilaVarMi`, `JantTemizligiVarMi`, `Ucret`, `Durum`, `AlanNumarasi` (`int?`), `TalepZamani` |
| `Odeme` | `Kimlik`, `AracKimligi`, `KullaniciKimligi`, `OtoparkUcreti`, `YikamaUcreti`, `Indirim`, `ToplamUcret`, `Tarih` |

Kimlik alanları `int`, para alanları `decimal`. `KullaniciKimligi` araç ile müşteri hesabını bağlar. `AracKimligi` hizmetleri araca bağlar. `OrtakVeriler.AracBul` araç listesini `foreach` ile arar ve kayıt yoksa `null` döndürür. `ParkYerleri` bir dizidir. 12 numaralı yer dizide 11. indekstedir. Diğer kayıtlar `List` içinde tutulur.

Boş yerin araç ve zaman alanları `null` olur. Dolu yere üç alan birlikte yazılır. Bir araçta aynı anda bir park ve bir açık yıkama olabilir. `AlanNumarasi` sadece `Yikaniyor` durumunda 1 veya 2 olur. `Tamamlandi` durumu, yıkamanın yapıldığı ve ödemenin henüz alınmadığı anlamına gelir.

Başarılı ödeme `Odemeler` listesine girer, yer boşalır ve tamamlanan aktif yıkama silinir. Kazanç `Tarih.Date` ile gün bazında hesaplanır. Net park geliri `OtoparkUcreti - Indirim`, yıkama geliri tam yıkama ücretidir. Aynı gün birden fazla hizmet alan araç sayaçta bir kez bulunur.

`OrnekVeriler` yalnızca Debug içinde yer alır. Normal başlangıç `BaslangicVerileriniHazirla` ile boş hizmet listeleri ve örnek çalışan hesabı kurar. Demo şifreleri bellekte tutulan örnek metinlerdir.
