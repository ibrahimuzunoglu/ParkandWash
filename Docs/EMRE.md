# Emre — Otopark

Park & Wash müşterinin kendi park yerini seçtiği ve çalışanın doluluğu izlediği bir WinForms ders projesidir. 12 park yerini, ücret ve süre bilgisini ve çalışan otopark ekranını geliştirirsiniz. Branch `feature/parking`, çalışma alanı `ParkAndWash/Parking`.

## İlk gün — Kurulumdan ilk teste

1. E-postadaki GitHub davetini açın, kendi hesabınızla giriş yapın ve **Accept invitation** seçin. [Park & Wash depo sayfasını](https://github.com/ibrahimuzunoglu/park-and-wash) açın. 404 görüyorsanız sağ üstteki profil hesabını ve davet durumunu kontrol edin. Yayın tamamlanmadan bağlantı 404 verebilir.
2. Windows'ta [Git for Windows](https://git-scm.com/install/windows) kurun. Başlat menüsünden **PowerShell** açın. `git --version` yazın. Komut bulunamazsa PowerShell'i kapatıp yeniden açın.
3. **Visual Studio Installer → Modify/Install → Workloads → .NET desktop development** bölümünü seçin. Visual Studio 2022 17.8 veya .NET 8 destekleyen yeni bir sürümü kullanın. `dotnet --list-sdks` çıktısında 8.0.x sürümünü arayın.
4. Windows PowerShell'de aşağıdaki komutları tek tek çalıştırın. `clone` yerel bir kopya indirir. `switch` çalışma dalınızı seçer. Daha önce indirdiyseniz aynı klasörde yeniden klonlamayın.

~~~powershell
cd $env:USERPROFILE
git clone https://github.com/ibrahimuzunoglu/park-and-wash.git
cd park-and-wash
git switch feature/parking
git branch --show-current
git status --short
~~~

Son iki komut sırasıyla `feature/parking` ve boş çıktı göstermeli. GitHub giriş ekranı açılırsa daveti kabul ettiğiniz hesabı seçin. Branch bulunamazsa `git fetch origin` ve `git branch -a` ile `remotes/origin/feature/parking` satırını arayın. Varsa `git switch --track origin/feature/parking` kullanın.

5. Visual Studio'da **File → Open → Project/Solution** yoluyla kökteki `ParkAndWash.sln` dosyasını açın. **View → Solution Explorer** bölümünde çözümün altındaki **ParkAndWash** projesini genişletin. **Ctrl+Shift+B** ile derleyin. Hata olduğunda **View → Error List → Build Only** seçin ve listedeki ilk hataya çift tıklayın.
6. Üst çubukta **Debug** ve **Park & Wash - Geliştirici menüsü (Debug)** profili seçiliyken **F5** tuşuna basın. Kendi senaryonuzu, müşteriyi ve ekranı seçin. Ekranı kapatınca menüye dönersiniz. Aynı senaryoda veriler korunur. **Test verilerini sıfırla** başlangıç koşullarını geri getirir. **Shift+F5** hata ayıklamayı durdurur.

### Form ve olay düzenleme

1. Solution Explorer'da `ParkingForm.cs` üzerinde sağ tıklayın ve **View Designer** seçin. **Shift+F7** Designer, **F7** kod ekranıdır. Ana `.cs` dosyasını seçin.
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
git add ParkAndWash/Parking
git diff --cached
git commit -m "Boş park yerini ve araç kimliğini doğrula"
git push -u origin feature/parking
~~~

- İlk commit Git kimliği isterse `git config user.name "Ad Soyad"` ve `git config user.email "GitHub e-postanız"` çalıştırın. Sonra commit'i yeniden deneyin. Uzun diff ekranından **q** ile çıkabilirsiniz. Yanlışlıkla stage ettiğiniz dosyayı `git restore --staged -- DOSYA_YOLU` ile commit listesinden çıkarın.
- GitHub **Pull requests → New pull request** ekranında **base = develop**, **compare = feature/parking** seçin. **Files changed** bölümünde dosyaları kontrol edin. PR şablonuna görevleri, gözlenen testleri, ekran görüntülerini ve açık işleri yazın. **Checks** sekmesindeki derleme hatalarını kendi branch'inizde düzeltip tekrar push edin. Açık PR yeni commit'i alır.
- Ortak güncelleme gerektiğinde temiz çalışma ağacıyla kendi branch'inizde `git fetch origin` ve `git merge origin/develop` kullanın. Çakışan dosyayı `git status` gösterir. Visual Studio **Git Changes → Unmerged Changes** üzerinde kendi dosyanızı çözün. Emin değilseniz temiz başlayan merge'ü `git merge --abort` ile durdurun ve ilgili dosya sahibiyle çözün.
- Rapora kendi algoritmanızın kısa açıklamasını, iki ekran görüntüsünü, test sonuçlarını ve yapay zekâ desteğini ekleyin. [Rapor şablonu](REPORT_TEMPLATE.md)

### Bir görevde yapay zekâ desteği alın

Aşağıdaki görevlerden birinin promptunu kopyalayın. Codex'te solution klasörünü açın. ChatGPT depo dosyalarını göremiyorsa yalnızca ilgili form/servis kodunu ve sözleşmeyi paylaşın. Asistanın önerdiği değişiklikleri diff'te kontrol edin ve testi kendiniz çalıştırın. Sorun çözülmezse aşağıdaki metni doldurun.

~~~text
Park & Wash, branch feature/parking, klasörüm ParkAndWash/Parking.
Görev: [rehberdeki görev]. Denediğim adımlar: [sırayla].
Beklenen: [sonuç]. Gördüğüm: [çıktı veya hata + dosya + satır].
İlk sorunu açıkla, doğrulamak için üç adım ver ve en küçük düzeltmeyi öner.
Sadece ParkAndWash/Parking içindeki dosyaları düzenle. Ortak imzaları, veriyi ve diğer modülleri koru.
~~~

## Modül dosyaları ve örnek hesaplar

Visual Studio **File → Open → Project/Solution** ile `ParkAndWash.sln` açın. **View → Solution Explorer** içinde proje altındaki **Parking** klasörünü genişletin. `ParkingForm.cs` ve `ParkingManagementForm.cs` üzerinde Shift+F7 tasarımı açar. F7 kodu açar. `ParkingService.cs` kuralları içerir. Kendi formunuzun Designer/resx dosyaları Visual Studio ile kaydedilebilir. `Common`, `Development`, `Payment`, `CarWash`, `Users`, `Program.cs` ve proje dosyasına müdahale etmeyin.

Üst çubuktan **Debug** ve **Park & Wash - Geliştirici menüsü (Debug)** seçip F5'e basın. **Emre · Otopark** senaryosunda `parketmemis` müşterisini seçin. Şifresi `Demo123!`. `parketmis` ilk yere 80 dakika önce park etmiştir. Başlangıçta 4 dolu ve 8 boş yer vardır. `park7`–`park14` ile dolu kapasiteyi deneyebilirsiniz. Çalışan ekranı menüde **Çalışan otopark yönetimi** olarak açılır. Çalışan hesabı `calisan` / `ParkDemo8!`.

## İlk düzenleme ve sonraki görevler

1. `ParkingForm.cs` → Shift+F7. İlk yeşil görünen boş yerlerden **Park 05** düğmesini seçin. F4 → **(Name)** alanında `btnPark05` kontrolünü, yıldırım sekmesinde **Click → ParkButtonClick** bağlantısını bulun. Tüm `btnPark01`–`btnPark12` düğmeleri aynı metoda bağlıdır. `Tag` değeri park numarasıdır. Olay, mevcut aracı bulup `ParkVehicle` çağırır. İlk kodunuzu `ParkingService.ParkVehicle` içindeki TODO'ya yazın.
2. Önce araç kimliğini `AppData.Vehicles` içinde `foreach` ile arayın. Park numarasının aralıkta olduğunu kontrol edin. Başka park kaydı ve yerin müsaitliğini kontrol edin. Tüm kontroller geçerse `IsOccupied`, `VehicleId`, `EntryTime` alanlarını doldurun. Önce hatalı üç çağrının veri değiştirmediğini P2–P4 ile kontrol edin. P1'de park düğmesi kırmızıya dönmeli ve sayaç 7 boş göstermeli.
3. `RefreshParking` içinde `lblVehicleParking`, `lblDuration`, `lblCurrentFee` alanlarını düzenleyin. `GetVehicleParkingSpot` null dönebilir. Süreyi girişten `DateTime.Now` çıkararak okuyun. `CalculateParkingFee` ortak ücreti verir. `lblAvailableCount`, `lblOccupiedCount` ve `lblHourlyRate` mevcut örnekte hazırdır. `Theme.Available` ve `Theme.Occupied` ile renk ve metni tutarlı tutun. P5'te 80 dakika 100 TL. Tam saatte ücret bir üst saate geçmez.
4. `ParkingManagementForm.cs` → Shift+F7. `btnRefresh` seçin, Click bağlantısından `RefreshButtonClick` metoduna gidin. `dgvParking` için Park, Durum, Plaka, Giriş sütunlarını ekleyin. Dolu yerlerin `VehicleId` değerini araç listesiyle eşleştirin. `lblOccupancy` ve `lblStatus` bilgilerini güncelleyin. P7'de dört plaka ve 4/12 görünür. P6'da `ReleaseParkingSpot` sonrası bayrak ve iki nullable alan temizlenir.

İlk erişim için örnek: `ParkingSpot spot = AppData.ParkingSpots[spotId - 1];`. Bu satırı sınır kontrolünden sonra çalıştırın. Diğer temel konular `if`, `for`, `foreach`, `DateTime?`, `decimal` ve dizi indeksleridir. [Sözleşmeler](METHOD_CONTRACTS.md) ile [P1–P7](TEST_CASES.md) kontrollerini birlikte izleyin.

Yanlış park yeri güncelleniyorsa `Tag` ve dizi indeksini kontrol edin. Boş alan sayısı yanlışsa aynı olay iki kez eklenmiş mi bakın. Yönetim tablosu kopya satırlar gösterirse yenilemeden önce eski görüntü satırlarını temizleyin. F5'te yalnızca baştan denemek için **Test verilerini sıfırla** kullanın.

## Sunum ve rapor

Sunumda Park 05'i seçin, ardından dolu yer ve ikinci park isteğinin reddini gösterin. Yönetim ekranına geçip plakayı ve 4/12 veya güncel doluluğu gösterin. [Rapor şablonuna](REPORT_TEMPLATE.md) dizi yapısını, başlayan saat hesabını, ekran görüntüsünü ve yaptığınız P testlerini ekleyin.

## Görev kartları — birini bitirip test ederek ilerleyin

Her kart bağımsız bir geliştirme ve test adımıdır. Bir kartı tamamladığınızda gözlenen sonucu kaydedin, sonra sıradaki karta geçin.

### P-A · Araç ve boş yer doğrulaması

**Açılacak dosya ve metot** ParkingService.cs → ParkVehicle

**Başlangıç koşulu** Otopark, parketmemis. İlk denemede seçili senaryoyu sıfırlayın.

1. AppData.Vehicles içinde araç kimliği var mı foreach ile arayın. Yoksa uyarı verip false dönün.
2. spotId 1 ile Constants.ParkingCapacity arasında mı bakın; geçerliyse diziden spotId - 1 indeksini okuyun.
3. GetVehicleParkingSpot ile aynı aracın mevcut kaydını, IsOccupied ile seçilen yerin durumunu kontrol edin.
4. Bütün kontrollerden sonra IsOccupied = true, VehicleId = araç kimliği ve EntryTime = parametredeki zaman yapın. Başarı mesajını ata ve true dön. Formda ParkButtonClick zaten servisi çağırır.

**Başarı kontrolü** Park 05’i seçin. Önce 4 dolu ve 8 boş, sonra 5 dolu ve 7 boş görünür. Aynı araçla Park 06’yı deneyin: uyarı ve 5/7 korunur. Park 01 devre dışı kalır. P1–P3, kapasite için P4.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Emre olarak feature/parking dalında çalışıyorum.
Bugünkü tek görevim araç ve boş yer doğrulaması. Yalnızca ParkAndWash/Parking içinde düzenleme yap.
Bakılacak dosya ve metot: ParkingService.cs → ParkVehicle. Docs/EMRE.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
ParkVehicle için doğrulama sırasını ve en küçük uygulamayı öner. AppData.ParkingSpots, AppData.Vehicles, GetVehicleParkingSpot ve ParkButtonClick bağlantısını koru. P1–P4 adımlarını açıkla.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Otopark, parketmemis. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### P-B · Park numarası, saat ve ücret

**Açılacak dosya ve metot** ParkingForm.cs → RefreshParking

**Başlangıç koşulu** Otopark, parketmis. İlk denemede seçili senaryoyu sıfırlayın.

1. GetCurrentVehicle null ise müşteri bilgisinde uygun bir mesaj gösterin. Araç varsa GetVehicleParkingSpot çağırın.
2. Park kaydı veya EntryTime null ise üç etiketi boş park durumuna döndürün. Kayıt varsa lblVehicleParking üzerinde park numarası ve giriş saatini gösterin.
3. DateTime.Now değerini bir değişkende tutun. Girişten bu değeri çıkarıp lblDuration üzerinde saat ve dakika olarak gösterin. Aynı zamanı CalculateParkingFee metoduna verip lblCurrentFee etiketini güncelleyin.
4. Ücret metodunu mevcut çağrılarla koruyun. Saat sınırlarını sabit zamanla test edin. Girişten önceki değer ve parksız araç 0 olmalı.

**Başarı kontrolü** 80 dakika 100 TL, tam 60 dakika 50 TL, 60 dakika + 1 tick 100 TL. Hemen park 50 TL. P5.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Emre olarak feature/parking dalında çalışıyorum.
Bugünkü tek görevim park numarası, saat ve ücret. Yalnızca ParkAndWash/Parking içinde düzenleme yap.
Bakılacak dosya ve metot: ParkingForm.cs → RefreshParking. Docs/EMRE.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
RefreshParking içindeki TODO için üç etiketi açıkla. DateTime?, TimeSpan ve decimal kullan. P5 saat sınırlarını somut değerlerle göster.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Otopark, parketmis. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### P-C · Çalışanın doluluk tablosu

**Açılacak dosya ve metot** ParkingManagementForm.cs → RefreshButtonClick

**Başlangıç koşulu** Otopark, çalışan ekranı. İlk denemede seçili senaryoyu sıfırlayın.

1. Designer’da dgvParking seçin. Columns düzenleyicisiyle Park, Durum, Plaka ve Giriş sütunları ekleyin. Görünen başlık ile Name ayrıdır.
2. RefreshButtonClick içinde önce mevcut görüntü satırlarını temizleyin. Park yerlerini foreach ile gezin.
3. Yer doluysa araç listesinden ilgili VehicleId değerini bulup plakayı gösterin. Boşta plaka ve saat alanını boş bırakın. lblOccupancy için toplam kapasiteyi kullanın.
4. Müşteri ekranında yeni kayıt oluşturup çalışan ekranına dönün. Yenile düğmesine iki kez basın.

**Başarı kontrolü** 12 satır, başlangıçta 4 plaka ve 4/12, yeni parktan sonra 5/12. İkinci yenileme satır çoğaltmaz. P7.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Emre olarak feature/parking dalında çalışıyorum.
Bugünkü tek görevim çalışanın doluluk tablosu. Yalnızca ParkAndWash/Parking içinde düzenleme yap.
Bakılacak dosya ve metot: ParkingManagementForm.cs → RefreshButtonClick. Docs/EMRE.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
dgvParking sütunlarını Designer üzerinden ekleme adımlarını ve RefreshButtonClick içinde AppData’dan satırları oluşturmayı açıkla. Geçici tablo ile ortak park dizisinin farkını anlat. P7 testini yaz.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Otopark, çalışan ekranı. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### P-D · Park yerini serbest bırakma ve teslim

**Açılacak dosya ve metot** ParkingService.cs → ReleaseParkingSpot

**Başlangıç koşulu** Otopark, parketmis. İlk denemede seçili senaryoyu sıfırlayın.

1. Mevcut yardımcıda dolu yeri bulup IsOccupied, VehicleId ve EntryTime alanlarının birlikte temizlendiğini kontrol edin.
2. Ödeme modülünü beklemeden bir kesme noktasında Debug → Windows → Immediate bölümünden ParkAndWash.Parking.ParkingService.ReleaseParkingSpot(3) çağırın. Önce doğru senaryo ve araç kimliğini kontrol edin.
3. Formu kapatıp aynı senaryoda yeniden açın. İkinci çağrıda false gelmeli. Geçici doğrulama için uygulama koduna eklediğiniz denemeleri commit öncesi kaldırın.

**Başarı kontrolü** Park 01 yeşil, 9 boş ve iki nullable alan null. Sonraki çağrı kayıtları değiştirmez. P6.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Emre olarak feature/parking dalında çalışıyorum.
Bugünkü tek görevim park yerini serbest bırakma ve teslim. Yalnızca ParkAndWash/Parking içinde düzenleme yap.
Bakılacak dosya ve metot: ParkingService.cs → ReleaseParkingSpot. Docs/EMRE.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
ReleaseParkingSpot için bağımsız P6 kontrolünü tarif et. Ödeme dosyalarını düzenleme. Park 01 ve sayaçları kontrol et, deneyin başında ve sonunda neye bakacağımı yaz.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Otopark, parketmis. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### Teslimden önce son kontrol

- 4 kartın her birini ve ilgili testleri tamamladım. Sonuçlarını ve açık noktaları yazdım.
- Kendi modülümdeki geçici TODO ve geliştirme aşaması mesajlarını aradım. Tamamladığım işlerin geçici dönüşlerini kaldırdım.
- Visual Studio’da Debug derledim. Kendi müşteri/çalışan ekranım veya panellerim için tekrar F5 yaptım.
- PR karşılaştırması feature/parking → develop. Files changed altında kapsamı ve Checks altında sonucu kontrol ettim.
- Birleştirmeden sonra uçtan uca senaryoda kendi modülümün adımını test ettim ve modül raporunu doldurdum. [Birleştirme ve teslim testi](INTEGRATION_GUIDE.md)
