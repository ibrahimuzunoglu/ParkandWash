# Test senaryoları

Windows'ta Visual Studio Debug profilini kullanın. Her bağımsız testten önce senaryoyu seçip **Test verilerini sıfırla**'ya basın. Tablolar hedef davranışı tarif eder. Ödeme, yeni park kaydı, yeni yıkama ve müşteri kaydı TODO'ları tamamlandıkça sonuçları doldurun. Denenen branch ve tarih ile gerçekleşen sonucu PR'a yazın.

## Otopark — Emre

| Kimlik | Başlangıç | İşlem | Beklenen |
|---|---|---|---|
| P1 | Otopark senaryosu, `parketmemis`, 4 dolu ve 8 boş | Park 05'e tıkla | Park 05 kırmızı, 5 dolu, 7 boş. Araç ve giriş saati kaydedilir. |
| P2 | İlk dört yer dolu | Park 01'i seçmeyi dene; servis çağrısıyla da kontrol et | Kontrol devre dışı ve servis false; mevcut araç korunur. |
| P3 | `parketmis` Park 01'de | Park 05'i seç | Servis false; araç yalnızca ilk park yerinde görünür. |
| P4 | Park 05–12 daha önce park7–park14 ile doldurulmuş | parketmemis hesabıyla yeni yer seçmeyi dene | Sayaç 0, boş yer butonu yok, kayıt değişmez. |
| P5 | `parketmis` 80 dakikalık örnek kayıt | Giriş + 80 dakika ile hesapla | 100 TL. Giriş anı 50 TL, tam 60 dakika 50 TL, 60 dakika + 1 tick 100 TL. |
| P6 | Dolmuş bir yer ve uygun tamamlanan ödeme | Ödeme yap veya Emre'nin testinde `ReleaseParkingSpot` çağır | Yer yeşil, iki nullable alan null, boş sayısı bir artar. |
| P7 | Otopark senaryosu, çalışan oturumu | Yönetim formunda Yenile | Park numarası, dolu araçların plakası ve giriş saati, 4/12 doluluk görünür. |

## Oto yıkama — Devrim

| Kimlik | Başlangıç | İşlem | Beklenen |
|---|---|---|---|
| W1 | `yikamayaaday`, ekstra seçili değil | Dış yıkamayı seç | 200 TL. |
| W2 | Aynı müşteri, boş talep | İç-dış ve cilayı seç | 500 TL. Jant temizliği de seçilirse 575 TL. |
| W3 | 3 bekleyen, 1 yıkanan, 1 tamamlanan servis | Aday müşteri için talep oluştur, tekrar dene | İlk çağrı bekleyenleri 4 yapar; ikinci çağrı mevcut kaydı korur. |
| W4 | Alan 1 dolu, alan 2 müsait | Çalışan alan 2'de başlatır | İlk bekleyen araç yıkanıyor, alan 2 dolu, bekleyen sayısı 2. |
| W5 | W4 sonrasında iki alan dolu | Herhangi bir alanda bir yıkama daha başlat | Durumlar ve bekleyen sayısı değişmez. |
| W6 | Alan 1 dolu | Alan 1'i tamamla | Araç tamamlandı, `BayNumber` null, alan müsait, ödeme öncesi fiyat korunur. |
| W7 | Entegrasyonda araç park etmiş ve sırada | Yıkamayı başlat ve tamamla | Önceki park yeri iki adımda da dolu kalır. |

## Kullanıcı — Ömer

| Kimlik | Başlangıç | İşlem | Beklenen |
|---|---|---|---|
| U1 | Kullanıcılar senaryosu | Ada, Yılmaz, aday, DemoYeni8!, 06 PW 999, Fiat, Egea ile kayıt | Bir müşteri ve ilişkili tek araç eklenir. Giriş ekranına dönülebilir. |
| U2 | `musteri1` var | ` MUSTERI1 ` ve yeni plaka ile kayıt | Kullanıcı adı tekrarı uyarısı, iki liste aynı kalır. |
| U3 | `34 PW 102` mevcut | Yeni kullanıcı, `34pw102` plakasıyla kayıt | Plaka tekrarı uyarısı, iki liste aynı kalır. |
| U4 | Bilinen müşteri ve çalışan | Eksik kayıt alanı ve yanlış şifreyi ayrı ayrı dene | Hiçbiri başarıyla sonuçlanmaz; oturum açılmaz. |
| U5 | `musteri1` ve `calisan` mevcut | Her ikisiyle sırayla giriş yap | İlkinde müşteri, ikincisinde çalışan paneli. |
| U6 | Otopark veya ödeme örnekleri bulunan aynı süreç | Debug senaryosu içinde panelden çık; çalışan ekranını aç | Aktif kullanıcı temizlenir, hizmet/veri listeleri değişmez. |
| U7 | Debug örnekleri etkin | **Normal uygulamayı aç** ardından `musteri1` ile giriş dene | Örnek müşteri giriş yapamaz, `calisan` girebilir. |

## Ödeme — İbrahim

| Kimlik | Başlangıç | İşlem | Beklenen |
|---|---|---|---|
| O1 | `sadecepark`, 175 dakika park | Ödemeyi aç | 150 TL otopark, diğer tutarlar sıfır, toplam 150 TL. |
| O2 | `sadeceyikama`, iç-dış tamamlanmış | Ekranı aç ve öde | 350 TL, park indirimi yok, ödeme sonrası aktif yıkama yok. |
| O3 | `birlesik`, üçüncü saat ve tamamlanmış iç-dış | Giriş + 3 saat ile ya da sıfırlayıp hemen önizleme al | Otopark 150, yıkama 350, indirim 30, toplam 470 TL. |
| O4 | `yikamabekliyor`; ayrı denemede `yikaniyor` hesabı yıkanıyor | Çıkışı dene | Düğme kapalı, `CompletePayment` false, park ve geçmiş korunur. |
| O5 | `birlesik`, çıkışa uygun | Öde ve aynı araca tekrar ödeme çağır | İlkinde park boş, yıkama silinmiş, tek işlem; ikincisinde false. |
| O6 | `gecmis` ve başka örnek müşteri | Her ikisinin geçmişini ayrı aç | `gecmis` iki kayıt görür. Diğer müşteri bu iki kaydı görmez. |
| O7 | Ödeme senaryosu yeni sıfırlanmış, çalışan | Bugün ve dünü seç | Bugün 80 TL net park + 350 TL yıkama = 430 TL, 1 araç. Dün 50 TL, 1 araç. Ödenmemiş hizmetler hesaba girmez. |
| O8 | Aynı müşteri bugün iki ayrı hizmet alıp iki kez ödeme yapmış | Günlük raporu aç | İki işlem de gelirde yer alır, araç sayısına bir kez girer. |

## Teslim doğrulaması

| Başlangıç | İşlem | Beklenen |
|---|---|---|
| Windows ve .NET 8 SDK | Debug ve Release derleyin | İki yapı da derlenir. |
| Windows ve Visual Studio | 12 formu Shift+F7 ile açın, Toolbox'tan bir kontrol sürükleyip işlemi geri alın | Formlar görsel düzenlenebilir, olay bağlantıları görünür. |
| Debug, geliştirici profili | Tüm senaryoları yükleyip müşteri ve çalışan ekranlarını açın | Modül başına ayrı örnek hesap, sıfırlama ve doğrudan erişim çalışır. |
| Release | Uygulamayı normal ve `--dev` ile açın | İkisinde de normal giriş. |
| Normal uygulama, modüller tamamlanmış | Kayıt → park → talep → çalışan başlat/tamamla → müşteri öde → çalışan raporu | Bekleyen yıkama çıkışı engeller; park korunur; son ödeme geçmişi ve otopark doluluğu güncellenir. |
