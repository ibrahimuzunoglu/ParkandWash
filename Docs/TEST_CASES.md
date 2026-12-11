# Test ve uçtan uca demo

## Kurulum

Windows'ta `ParkAndWash.sln` dosyasını Visual Studio'da açın. Normal demo için **Park & Wash - Normal giriş**, aşağıdaki ayrı testler için **Debug → Park & Wash - Geliştirici menüsü (Debug)** seçin. Her bağımsız denemeden önce ilgili senaryoyu yükleyin. Aynı senaryoda formları kapatıp başka kullanıcı seçerken veriyi sıfırlamayın.

Servis test projesi form açmadan gerçek kaynakları derleyip çalıştırır:

~~~powershell
dotnet run --project Tests/ParkAndWash.Tests.csproj -c Release
~~~

Bu komut .NET 8 SDK ile Windows veya macOS'ta kullanılabilir. Formları ve Designer'ı Windows'ta ayrıca kontrol edin. **Gözlenen sonuç** sütunlarını test ederken kendi notlarınızda doldurun.

## Uçtan uca normal demo

1. Normal girişte **Müşteri kaydı** açın. Ada Öğrenci, `sunum`, `DemoYeni8!`, `06 PW 555`, Fiat, Egea bilgileriyle kaydolun. Giriş formuna dönün, şifreyle girin ve araç plakasını kontrol edin.
2. **Otopark** ekranında P01'e tıklayın. Kırmızı, bir dolu ve 11 boş yer beklenir. Giriş saati, süre ve 50 TL görünsün. P02'yi deneyin. İkinci yer verilmemeli.
3. **Oto Yıkama** ekranında iç-dış yıkama seçin. Ücret 350 TL. Talebi oluşturun. **Bekliyor** durumu ve bir bekleyen araç görünür. Ödeme ekranında çıkış engelini gösterin.
4. **Hesaptan Çıkış** yapıp `calisan` / `ParkDemo8!` ile girin. **Otopark Durumu** ekranında P01 ve plakayı görün. **Yıkama Yönetimi** ekranında alan 1'i seçip başlatın. Plaka sıradan çıkar, alan durumunda görünür. Park yeri dolu kalır. Ardından yıkamayı tamamlayın. Alan 1 yeniden müsait olur.
5. Çalışandan çıkıp `sunum` hesabına dönün. Yıkama ekranında **Tamamlandı** görünür. Bir saat dolmadıysa ödeme tutarı 50 + 350 − 10 = 390 TL. Ödeyince MessageBox çıkar ve ödeme düğmesi kapanır.
6. **İşlem Geçmişi** tablosuna bakın. Tek işlem görünür. Otoparkı açınca P01 yeşil ve 12 yer boş olmalı. Ödemeyi tekrar açıp yeni tahsilat yapılamadığını gösterin.
7. Çalışan hesabına tekrar geçin. Bugünkü **Günlük Kazanç** ekranında net park 40 TL, yıkama 350 TL, toplam 390 TL ve bir araç görünür. Üç saatlik 470 TL örneğini göstermek isterseniz ayrı çalıştırmada Debug Ödeme senaryosunu kullanın.

## Otopark

| Test | Başlangıç | İşlem | Beklenen |
|---|---|---|---|
| P1 | `parketmemis`, 4 dolu | P05'e bas | P05 kırmızı, 7 boş; giriş saati ve süre görünür. |
| P2 | 4 dolu | P01'e basmayı dene | Düğme kapalı, önceki plaka korunur. |
| P3 | `parketmis` zaten P01'de | P05'e tıkla | Uyarı gelir, P05 boş kalır. |
| P4 | P05–P12 ayrı ayrı `park7`–`park14` ile doldurulmuş | `parketmemis` ile ekrana dön | 0 boş, 12 dolu; yeni araç alınmaz. |
| P5 | `parketmis`, yaklaşık 80 dk | Ekranı aç; ayrı olarak sabit zamanla test et | 100 TL; tam 60 dk 50 TL, 60 dk + 1 tick 100 TL. |
| P6 | Ücret ödenen araç daha önce park etmiş | Ödeyip park ekranını aç | Boş yer yeşil, araç ve giriş saati silinmiş. |
| P7 | Debug çalışan otoparkı | Yenile'ye iki kez bas | 12 satır; ilk dört plaka ve giriş saati, tekrar satır oluşmaz. |

## Oto yıkama

| Test | Başlangıç | İşlem | Beklenen |
|---|---|---|---|
| W1 | `yikamayaaday` | Dış yıkama seç | 200 TL. |
| W2 | Aynı hesap | İç-dış ve cila seç; jantı da dene | 500 TL, ardından 575 TL. |
| W3 | 3 bekleyen | Aday için talep oluştur, tekrar dene | 4 bekleyen, bekleme durumu sarı; ikinci talep engellenir. |
| W4 | Alan 1 dolu, 2 müsait; sıfırlanmış | Alan 2'de başlat | En eski plaka yıkanıyor, 2 bekliyor. |
| W5 | İki alan dolu | Tekrar yıkama başlatmayı dene | Başlat düğmesi kapalı, sıra değişmez. |
| W6 | Alan 1 dolu | Alan 1'i tamamla ve `yikama6` ile müşteri ekranını aç | Alan boş, müşteri durumu yeşil Tamamlandı. |
| W7 | Normal demo aracı park etmiş | Yıkamayı başlat ve tamamla | Araç park yerini korur. |

## Kullanıcı

| Test | Başlangıç | İşlem | Beklenen |
|---|---|---|---|
| U1 | Kullanıcılar senaryosu, Giriş → Müşteri kaydı | Yeni kullanıcı ve `06 PW 999` ile kaydol | Bir müşteri ve aracı eklenir, giriş ekranına dönülür. |
| U2 | `musteri1` mevcut | ` MUSTERI1 ` ve yeni plaka kullan | Kullanıcı adı tekrarı reddedilir. |
| U3 | `34 PW 102` mevcut | Yeni kullanıcı ve `34pw102` kullan | Plaka tekrarı reddedilir. |
| U4 | Giriş ekranı | Yanlış şifre ve boş giriş alanı dene | Uyarı, hiçbir panel açılmaz. |
| U5 | `musteri1` ve `calisan` | İki hesapla ayrı ayrı giriş yap | Müşteri ve çalışan paneli farklı. |
| U6 | Normal demoda park veya yıkama var | Çalışana ve aynı müşteriye sırayla geç | Araç ve hizmet bilgileri korunur. |
| U7 | Debug örneği yüklü | Normal uygulamayı aç ve `musteri1` ile dene | Debug müşterisi yok; çalışan hesabı kullanılabilir. |

## Ödeme

| Test | Başlangıç | İşlem | Beklenen |
|---|---|---|---|
| O1 | `sadecepark` yaklaşık 175 dk | Ödeme ekranını hemen aç | 150 TL ve indirim 0. |
| O2 | `sadeceyikama` | Ödemeyi aç ve öde | 350 TL ve aktif yıkama kaydı kapanır. |
| O3 | `birlesik`, taze örnek veri | Hemen hesapla | 150 + 350 − 30 = 470 TL. |
| O4 | `yikamabekliyor` ve `yikaniyor` ayrı deneme | Çıkışı dene | Düğme kapalı; park ve geçmiş değişmez. |
| O5 | `birlesik` çıkabilir | Öde, tekrar ödemeyi dene | Park boş, yıkama kaldırılmış, ikinci ödeme yok. |
| O6 | `gecmis` ile başka müşteri | Geçmiş ekranını ayrı aç | Geçmiş örneği iki kayıt görür. Başka müşteri bu kayıtları görmez. |
| O7 | Ödeme senaryosu yeni sıfırlanmış | Bugün ve dün seç | Bugün 80 + 350 = 430 TL ve 1 araç; dün 50 TL ve 1 araç. |
| O8 | Araç bir günde iki ayrı hizmeti ödemiş | Günlük raporu aç | İki işlem toplamda, araç sayısında bir kez. |

## Windows teslim kontrolü

- Debug ve Release yapılarının ikisini derleyin.
- 12 formun ana `.cs` dosyasına sağ tıklayıp **View Designer** açın. Bir GroupBox, timer ve tablo sütunlarının Designer'da göründüğünü kontrol edin.
- Normal profil ilk olarak giriş ekranını açmalı. Debug profili dört senaryo açmalı. Release'de `--dev` verilse de giriş ekranı gelmeli.
- Tablolardaki sütunlara, park düğmelerindeki kırmızı/yeşil renge, üç yıkama durumuna, 100% ve 125% ekrandaki yazıların okunabilirliğine bakın.
- GitHub Windows işi derleme ve servis testini kontrol eder. Form tıklamalarını ve Designer'ı bu iş çalıştırmaz.
