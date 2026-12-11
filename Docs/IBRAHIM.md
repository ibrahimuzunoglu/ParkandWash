# İbrahim — Ödeme ve işlem geçmişi

Park & Wash, 12 park yerini ve 2 yıkama alanını yöneten bellekte çalışan bir WinForms ders uygulamasıdır. Bu modül çıkış tutarını, simülasyonu, müşteri geçmişini ve çalışan gelirini yönetir. Branch `feature/payment`, çalışma alanı `ParkAndWash/Payment`.

## İlk gün — Kurulumdan ilk teste

1. E-postadaki GitHub davetini açın, kendi hesabınızla giriş yapın ve **Accept invitation** seçin. [Park & Wash depo sayfasını](https://github.com/ibrahimuzunoglu/park-and-wash) açın. 404 görüyorsanız sağ üstteki profil hesabını ve davet durumunu kontrol edin. Yayın tamamlanmadan bağlantı 404 verebilir.
2. Windows'ta [Git for Windows](https://git-scm.com/install/windows) kurun. Başlat menüsünden **PowerShell** açın. `git --version` yazın. Komut bulunamazsa PowerShell'i kapatıp yeniden açın.
3. **Visual Studio Installer → Modify/Install → Workloads → .NET desktop development** bölümünü seçin. Visual Studio 2022 17.8 veya .NET 8 destekleyen yeni bir sürümü kullanın. `dotnet --list-sdks` çıktısında 8.0.x sürümünü arayın.
4. Windows PowerShell'de aşağıdaki komutları tek tek çalıştırın. `clone` yerel bir kopya indirir. `switch` çalışma dalınızı seçer. Daha önce indirdiyseniz aynı klasörde yeniden klonlamayın.

~~~powershell
cd $env:USERPROFILE
git clone https://github.com/ibrahimuzunoglu/park-and-wash.git
cd park-and-wash
git switch feature/payment
git branch --show-current
git status --short
~~~

Son iki komut sırasıyla `feature/payment` ve boş çıktı göstermeli. GitHub giriş ekranı açılırsa daveti kabul ettiğiniz hesabı seçin. Branch bulunamazsa `git fetch origin` ve `git branch -a` ile `remotes/origin/feature/payment` satırını arayın. Varsa `git switch --track origin/feature/payment` kullanın.

5. Visual Studio'da **File → Open → Project/Solution** yoluyla kökteki `ParkAndWash.sln` dosyasını açın. **View → Solution Explorer** bölümünde çözümün altındaki **ParkAndWash** projesini genişletin. **Ctrl+Shift+B** ile derleyin. Hata olduğunda **View → Error List → Build Only** seçin ve listedeki ilk hataya çift tıklayın.
6. Üst çubukta **Debug** ve **Park & Wash - Geliştirici menüsü (Debug)** profili seçiliyken **F5** tuşuna basın. Kendi senaryonuzu, müşteriyi ve ekranı seçin. Ekranı kapatınca menüye dönersiniz. Aynı senaryoda veriler korunur. **Test verilerini sıfırla** başlangıç koşullarını geri getirir. **Shift+F5** hata ayıklamayı durdurur.

### Form ve olay düzenleme

1. Solution Explorer'da `PaymentForm.cs` üzerinde sağ tıklayın ve **View Designer** seçin. **Shift+F7** Designer, **F7** kod ekranıdır. Ana `.cs` dosyasını seçin.
2. Formdaki bir kontrole tıklayın. **F4 → Properties** içinde `(Name)` kodda kullanılan adı, `Text` görünen yazıyı gösterir. **View → Toolbox** ile yeni kontrol sürükleyebilirsiniz.
3. Properties'te **⚡** simgesini açın. Mevcut olayın karşısındaki metot adına çift tıklayın. Metot zaten bağlıysa o metodu düzenleyin. İş kuralını servis dosyasında, etiket ve tablo güncellemesini formun ana `.cs` dosyasında yazın.
4. **Ctrl+Shift+S** kaydeder. Visual Studio kendi Designer ve resx dosyalarınızı güncelleyebilir. Derleyin, ardından her görevde yazılı testi çalıştırın.
5. Bir düğmenin ne yaptığını görmek için olayın ilk çalışan satırına **F9** ile kesme noktası koyun. **F5** ve düğmeye tıklama sonrası **F10** satır satır ilerler. **Debug → Windows → Locals** seçip değişkenleri inceleyin. **F11** çağrılan metodun içine girer.

### Testi belgeleyin, commit edin ve PR açın

Her adım için başlangıç koşulunu, yaptığınız eylemi, beklenen ve gözlenen sonucu yazın. Hata varsa tam metnini, dosya yolunu ve satırı kaydedin. Kendi dosyalarınızı küçük commit'lerle gönderin.

~~~powershell
git branch --show-current
git status --short
git diff
git add ParkAndWash/Payment
git diff --cached
git commit -m "Birleşik ödeme önizlemesini doğrula"
git push -u origin feature/payment
~~~

- İlk commit Git kimliği isterse `git config user.name "Ad Soyad"` ve `git config user.email "GitHub e-postanız"` çalıştırın. Sonra commit'i yeniden deneyin. Uzun diff ekranından **q** ile çıkabilirsiniz. Yanlışlıkla stage ettiğiniz dosyayı `git restore --staged -- DOSYA_YOLU` ile commit listesinden çıkarın.
- GitHub **Pull requests → New pull request** ekranında **base = develop**, **compare = feature/payment** seçin. **Files changed** bölümünde dosyaları kontrol edin. PR şablonuna görevleri, gözlenen testleri, ekran görüntülerini ve açık işleri yazın. **Checks** sekmesindeki derleme hatalarını kendi branch'inizde düzeltip tekrar push edin. Açık PR yeni commit'i alır.
- Ortak güncelleme gerektiğinde temiz çalışma ağacıyla kendi branch'inizde `git fetch origin` ve `git merge origin/develop` kullanın. Çakışan dosyayı `git status` gösterir. Visual Studio **Git Changes → Unmerged Changes** üzerinde kendi dosyanızı çözün. Emin değilseniz temiz başlayan merge'ü `git merge --abort` ile durdurun ve ilgili dosya sahibiyle çözün.
- Rapora kendi algoritmanızın kısa açıklamasını, iki ekran görüntüsünü, test sonuçlarını ve yapay zekâ desteğini ekleyin. [Rapor şablonu](REPORT_TEMPLATE.md)

### Bir görevde yapay zekâ desteği alın

Aşağıdaki görevlerden birinin promptunu kopyalayın. Codex'te solution klasörünü açın. ChatGPT depo dosyalarını göremiyorsa yalnızca ilgili form/servis kodunu ve sözleşmeyi paylaşın. Asistanın önerdiği değişiklikleri diff'te kontrol edin ve testi kendiniz çalıştırın. Sorun çözülmezse aşağıdaki metni doldurun.

~~~text
Park & Wash, branch feature/payment, klasörüm ParkAndWash/Payment.
Görev: [rehberdeki görev]. Denediğim adımlar: [sırayla].
Beklenen: [sonuç]. Gördüğüm: [çıktı veya hata + dosya + satır].
İlk sorunu açıkla, doğrulamak için üç adım ver ve en küçük düzeltmeyi öner.
Sadece ParkAndWash/Payment içindeki dosyaları düzenle. Ortak imzaları, veriyi ve diğer modülleri koru.
~~~

## Modül dosyaları ve örnek hesaplar

Visual Studio'da **File → Open → Project/Solution** ile `ParkAndWash.sln` açın. **View → Solution Explorer** içinde ödeme klasörüne girin. `PaymentForm.cs`, `HistoryForm.cs`, `RevenueForm.cs` ve `PaymentService.cs` sizin alanınız. Formlarda Shift+F7 ile Designer, F7 ile kod, F4 → yıldırım ile olaylar açılır. Designer ve resx dosyalarınızı form kaydedilirken birlikte ekleyin. `Common`, `Development`, `Users`, `Parking`, `CarWash`, `Program.cs` ve proje dosyasını değiştirmeyin. Ortak imzaları koruyun.

Debug menüsünde **İbrahim · Ödeme** senaryosunu seçin. Müşteri şifresi `Demo123!`, çalışan `calisan` / `ParkDemo8!`. `sadecepark` üçüncü saat, `sadeceyikama` tamamlanmış iç-dış, `birlesik` ikisi birden, `yikamabekliyor` sıra, `yikaniyor` aktif yıkama, `gecmis` iki ödenmiş işlem örneğidir. **Seçili ekranı aç** ile ödeme, geçmiş ve çalışan gelirini ayrı açın. Aynı senaryoda müşteri ve ekran değiştirirken veri korunur. Sıfırlama başlangıç kayıtlarını geri yükler.

## Görevler

| Sıra | Dosya ve olay | Yapılacak iş | Başarı kontrolü |
|---|---|---|---|
| 1 | `PaymentForm.cs` → `RefreshButtonClick`, `PaymentService.CalculateTotal` | Designer'da `lblParkingFee`, `lblWashFee`, `lblDiscount` ve `lblTotal` etiketlerini bulun. `btnRefresh` Click bağlantısını açın. Mevcut önizlemeyi sabit saatle doğrulayın ve arayüzü kontrol edin. | O1–O3. F5'te `birlesik` ve anlık önizleme 150 + 350 − 30 = 470 TL. |
| 2 | `PaymentService.CanCheckout`, `CompletePayment`, `PaymentForm.PayButtonClick` | `btnPay` ve `lblStatus` ile uygunluk ve sonucu gösterin. Aktif müşteri/aracı ve yıkama durumunu doğrulayın; güncel tutar ve geçmiş kaydını hazırlayın. Varsa `ReleaseParkingSpot` sonucunu kontrol edin. Ücretlendirilen tamamlanmış kaydı kaldırın. Başarı sonrası ekranı yenileyin ve durum mesajını gösterin. | O4–O5. Başarısız ödeme hiçbir kayıt değiştirmez. İkinci çağrı ikinci işlem eklemez. |
| 3 | `HistoryForm.RefreshButtonClick` | `btnRefresh`, `dgvHistory`, `lblStatus`. `GetCustomerHistory` çağrısından gelen satırlara Türkçe sütun başlıkları verin. | O6. `gecmis` iki satır görür; diğer müşteriler bu satırları göremez. |
| 4 | `RevenueForm.RefreshButtonClick` | `dtpDay` ve `btnRefresh` aynı yenilemeye bağlı. `lblParkingRevenue`, `lblWashRevenue`, `lblTotalRevenue`, `lblVehicleCount`, `lblOccupancy` ve `dgvTransactions` alanlarını doldurun. Seçili günün geçmişiyle tablonun toplamını karşılaştırın. | O7–O8. Bugünkü başlangıç 80 + 350 = 430 TL ve 1 araç. Dünkü toplam 50 TL. |

`UserService.GetCurrentVehicle`, `ParkingService.GetVehicleParkingSpot`, `CalculateParkingFee`, `ReleaseParkingSpot`, `GetAvailableSpotCount` ile `WashService.GetVehicleWashOrder`, `GetWashFee`, `HasPendingWash` zaten örnek kayıtlarla çalışır. Parkı temizlemek için mevcut yardımcı yeterlidir. Yıkamanın ücretlendirilmiş, tamamlanmış tek kaydı `AppData.WashOrders` listesinden ödeme sırasında çıkarılır. Önizleme geçmişe yazılmaz. Geçerli ödemelerde `Id` üretimi ve kayıt sırasını [sözleşmelerle](METHOD_CONTRACTS.md) karşılaştırın.

`decimal`, `DateTime.Date`, `foreach`, `List<Transaction>`, nullable kontrol ve `if` kullanın. Örneğin `transaction.Date.Date == dtpDay.Value.Date` ile aynı günü seçebilirsiniz. Ödeme testi başarısızsa önce seçili müşteri, yıkama durumu ve park kaydını Debug **Locals** penceresinde kontrol edin. 470 TL örneği saat sınırını geçtiyse sıfırlayın. Geçmiş sızıyorsa kullanıcı kimliği filtresine bakın.

## Sunum ve rapor

Sunumda `birlesik` ile tutarı, ardından bekleyen yıkamada çıkış engelini ve ödenmiş geçmişi gösterin. [Rapor şablonunda](REPORT_TEMPLATE.md) hesap adımlarını, kullandığınız ortak metotları, ekran görüntülerini ve O1–O8 gözlemlerini doldurun.

## Görev kartları — birini bitirip test ederek ilerleyin

Her kart bağımsız bir geliştirme ve test adımıdır. Bir kartı tamamladığınızda gözlenen sonucu kaydedin, sonra sıradaki karta geçin.

### O-A · Tutar önizlemesi ve çıkış kontrolü

**Açılacak dosya ve metot** PaymentService.cs → CalculateTotal ve CanCheckout

**Başlangıç koşulu** Ödeme, sadecepark / sadeceyikama / birlesik. İlk denemede seçili senaryoyu sıfırlayın.

1. Aynı hesapta önizlemeyi önce arayüzden alın. O3’ü sabit zamanda denemek için giriş saatine tam üç saat ekleyip servise verin.
2. Eksik veya bekleyen yıkamada ücret ile çıkış uygunluğunu ayrı kontrol edin. lblParkingFee, lblWashFee, lblDiscount ve lblTotal tutarlarını okuyun.
3. CanCheckout sonuçlarını yikamabekliyor ve yikaniyor hesaplarıyla ayrı doğrulayın. Önizleme sırasında Transactions sayısını kontrol edin.

**Başarı kontrolü** O1 150, O2 350, O3 470 TL. İki bekleme durumunda ödeme düğmesi kapalı. O1–O4.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde İbrahim olarak feature/payment dalında çalışıyorum.
Bugünkü tek görevim tutar önizlemesi ve çıkış kontrolü. Yalnızca ParkAndWash/Payment içinde düzenleme yap.
Bakılacak dosya ve metot: PaymentService.cs → CalculateTotal ve CanCheckout. Docs/IBRAHIM.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
CalculateTotal ve CanCheckout okumalarını bağımsız örneklerle doğrula. O1–O4 beklenen değerleri ve sabit DateTime ile sınamayı açıkla. Önizleme geçmişe yazmasın.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Ödeme, sadecepark / sadeceyikama / birlesik. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### O-B · Çıkış ve ikinci ödeme engeli

**Açılacak dosya ve metot** PaymentService.cs → CompletePayment, PaymentForm.cs → PayButtonClick

**Başlangıç koşulu** Ödeme, birlesik. İlk denemede seçili senaryoyu sıfırlayın.

1. Oturumun sahibi ve araç kimliği eşleşiyor mu kontrol edin. Yıkama bekliyorsa veya aktif hizmet yoksa dönüş yapın.
2. Aynı now ile park, tamamlanmış yıkama ve tutarları belirleyin. Yeni işlem kaydının Id değerini hazırlayın. Yazmadan önce bütün koşulları kontrol edin.
3. Park varsa ReleaseParkingSpot çağrısının sonucunu kontrol edin. Ödenen tek tamamlanmış yıkama kaydını kaldırın ve geçmişe bir işlem ekleyin.
4. Başarıda ekranı yenileyin, düğmeyi devre dışı bırakın ve başarı mesajını koruyun. İkinci çağrıda aktif hizmet kalmamalı.

**Başarı kontrolü** Bir ödeme geçmişe eklenir, park boşalır ve ücretlendirilen yıkama kaldırılır. İkinci çağrıda geçmiş artmaz. O4–O5.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde İbrahim olarak feature/payment dalında çalışıyorum.
Bugünkü tek görevim çıkış ve ikinci ödeme engeli. Yalnızca ParkAndWash/Payment içinde düzenleme yap.
Bakılacak dosya ve metot: PaymentService.cs → CompletePayment, PaymentForm.cs → PayButtonClick. Docs/IBRAHIM.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
CompletePayment için doğrulama sırası, kayıt temizliği ve tekrarlanan çağrıyı ele al. ReleaseParkingSpot ve WashService okumalarını kullan. O4–O5’i bağımsız test et.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Ödeme, birlesik. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### O-C · Müşteri geçmişi

**Açılacak dosya ve metot** HistoryForm.cs → RefreshButtonClick

**Başlangıç koşulu** Ödeme, gecmis. İlk denemede seçili senaryoyu sıfırlayın.

1. Designer’da dgvHistory sütunlarına Tarih, Otopark, Yıkama, İndirim ve Toplam ekleyin.
2. CurrentUser müşteri rolündeyse GetCustomerHistory ile yalnızca kendi sonuçlarını alın. Yenilemede eski satırları temizleyin; listeyi sadece okumak için kullanın.
3. Başka hesaba geçip geçmişi tekrar açın. Satır sayısını ve boş durum mesajını kontrol edin.

**Başarı kontrolü** gecmis iki satır görür, diğer müşteri ikisini de görmez, yenileme satır çoğaltmaz. O6.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde İbrahim olarak feature/payment dalında çalışıyorum.
Bugünkü tek görevim müşteri geçmişi. Yalnızca ParkAndWash/Payment içinde düzenleme yap.
Bakılacak dosya ve metot: HistoryForm.cs → RefreshButtonClick. Docs/IBRAHIM.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
HistoryForm’da müşteri filtresini koruyarak sabit Türkçe sütunlarla DataGridView doldurma adımlarını anlat. O6 ile farklı iki hesabı dene.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Ödeme, gecmis. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### O-D · Çalışan gün raporu

**Açılacak dosya ve metot** RevenueForm.cs → RefreshButtonClick

**Başlangıç koşulu** Ödeme, çalışan günlük kazanç. İlk denemede seçili senaryoyu sıfırlayın.

1. dtpDay.Value.Date üzerinden günü seçin. GetDailyRevenue tuple alanlarını karşılık gelen etiketlere yazın.
2. GetAvailableSpotCount ile güncel doluluk bilgisini gösterin. dgvTransactions için AppData.Transactions içinden seçili günün ödenmiş kayıtlarını alın.
3. Bugün ve dün arasında geçiş yapın, aynı gün içinde iki işlem görmüş aracın araç sayısına bir kez girdiğini kontrol edin.

**Başarı kontrolü** Bugün 80 TL net park + 350 TL yıkama = 430 TL ve 1 araç. Dün 50 TL. Ödenmemiş kayıtlar gelirle birleşmez. O7–O8.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde İbrahim olarak feature/payment dalında çalışıyorum.
Bugünkü tek görevim çalışan gün raporu. Yalnızca ParkAndWash/Payment içinde düzenleme yap.
Bakılacak dosya ve metot: RevenueForm.cs → RefreshButtonClick. Docs/IBRAHIM.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
RevenueForm’da GetDailyRevenue sonuçlarını dört etikete ve seçili günün kayıtlarını tabloya bağla. Net park, toplam ve benzersiz araç hesabını açıkla. O7–O8 testini tarif et.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Ödeme, çalışan günlük kazanç. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### Teslimden önce son kontrol

- 4 kartın her birini ve ilgili testleri tamamladım. Sonuçlarını ve açık noktaları yazdım.
- Kendi modülümdeki geçici TODO ve geliştirme aşaması mesajlarını aradım. Tamamladığım işlerin geçici dönüşlerini kaldırdım.
- Visual Studio’da Debug derledim. Kendi müşteri/çalışan ekranım veya panellerim için tekrar F5 yaptım.
- PR karşılaştırması feature/payment → develop. Files changed altında kapsamı ve Checks altında sonucu kontrol ettim.
- Birleştirmeden sonra uçtan uca senaryoda kendi modülümün adımını test ettim ve modül raporunu doldurdum. [Birleştirme ve teslim testi](INTEGRATION_GUIDE.md)
