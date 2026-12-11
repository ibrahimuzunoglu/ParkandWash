# Devrim — Oto yıkama

Park & Wash müşterinin paket seçtiği ve çalışanın iki yıkama alanını yönettiği bir WinForms ders projesidir. Yıkama talebi, sıra, alan ve durum akışı sizin modülünüzdür. Branch `feature/wash`, çalışma alanı `ParkAndWash/CarWash`.

## İlk gün — Kurulumdan ilk teste

1. E-postadaki GitHub davetini açın, kendi hesabınızla giriş yapın ve **Accept invitation** seçin. [Park & Wash depo sayfasını](https://github.com/ibrahimuzunoglu/park-and-wash) açın. 404 görüyorsanız sağ üstteki profil hesabını ve davet durumunu kontrol edin. Yayın tamamlanmadan bağlantı 404 verebilir.
2. Windows'ta [Git for Windows](https://git-scm.com/install/windows) kurun. Başlat menüsünden **PowerShell** açın. `git --version` yazın. Komut bulunamazsa PowerShell'i kapatıp yeniden açın.
3. **Visual Studio Installer → Modify/Install → Workloads → .NET desktop development** bölümünü seçin. Visual Studio 2022 17.8 veya .NET 8 destekleyen yeni bir sürümü kullanın. `dotnet --list-sdks` çıktısında 8.0.x sürümünü arayın.
4. Windows PowerShell'de aşağıdaki komutları tek tek çalıştırın. `clone` yerel bir kopya indirir. `switch` çalışma dalınızı seçer. Daha önce indirdiyseniz aynı klasörde yeniden klonlamayın.

~~~powershell
cd $env:USERPROFILE
git clone https://github.com/ibrahimuzunoglu/park-and-wash.git
cd park-and-wash
git switch feature/wash
git branch --show-current
git status --short
~~~

Son iki komut sırasıyla `feature/wash` ve boş çıktı göstermeli. GitHub giriş ekranı açılırsa daveti kabul ettiğiniz hesabı seçin. Branch bulunamazsa `git fetch origin` ve `git branch -a` ile `remotes/origin/feature/wash` satırını arayın. Varsa `git switch --track origin/feature/wash` kullanın.

5. Visual Studio'da **File → Open → Project/Solution** yoluyla kökteki `ParkAndWash.sln` dosyasını açın. **View → Solution Explorer** bölümünde çözümün altındaki **ParkAndWash** projesini genişletin. **Ctrl+Shift+B** ile derleyin. Hata olduğunda **View → Error List → Build Only** seçin ve listedeki ilk hataya çift tıklayın.
6. Üst çubukta **Debug** ve **Park & Wash - Geliştirici menüsü (Debug)** profili seçiliyken **F5** tuşuna basın. Kendi senaryonuzu, müşteriyi ve ekranı seçin. Ekranı kapatınca menüye dönersiniz. Aynı senaryoda veriler korunur. **Test verilerini sıfırla** başlangıç koşullarını geri getirir. **Shift+F5** hata ayıklamayı durdurur.

### Form ve olay düzenleme

1. Solution Explorer'da `WashForm.cs` üzerinde sağ tıklayın ve **View Designer** seçin. **Shift+F7** Designer, **F7** kod ekranıdır. Ana `.cs` dosyasını seçin.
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
git add ParkAndWash/CarWash
git diff --cached
git commit -m "Yıkama alanlarının durumunu göster"
git push -u origin feature/wash
~~~

- İlk commit Git kimliği isterse `git config user.name "Ad Soyad"` ve `git config user.email "GitHub e-postanız"` çalıştırın. Sonra commit'i yeniden deneyin. Uzun diff ekranından **q** ile çıkabilirsiniz. Yanlışlıkla stage ettiğiniz dosyayı `git restore --staged -- DOSYA_YOLU` ile commit listesinden çıkarın.
- GitHub **Pull requests → New pull request** ekranında **base = develop**, **compare = feature/wash** seçin. **Files changed** bölümünde dosyaları kontrol edin. PR şablonuna görevleri, gözlenen testleri, ekran görüntülerini ve açık işleri yazın. **Checks** sekmesindeki derleme hatalarını kendi branch'inizde düzeltip tekrar push edin. Açık PR yeni commit'i alır.
- Ortak güncelleme gerektiğinde temiz çalışma ağacıyla kendi branch'inizde `git fetch origin` ve `git merge origin/develop` kullanın. Çakışan dosyayı `git status` gösterir. Visual Studio **Git Changes → Unmerged Changes** üzerinde kendi dosyanızı çözün. Emin değilseniz temiz başlayan merge'ü `git merge --abort` ile durdurun ve ilgili dosya sahibiyle çözün.
- Rapora kendi algoritmanızın kısa açıklamasını, iki ekran görüntüsünü, test sonuçlarını ve yapay zekâ desteğini ekleyin. [Rapor şablonu](REPORT_TEMPLATE.md)

### Bir görevde yapay zekâ desteği alın

Aşağıdaki görevlerden birinin promptunu kopyalayın. Codex'te solution klasörünü açın. ChatGPT depo dosyalarını göremiyorsa yalnızca ilgili form/servis kodunu ve sözleşmeyi paylaşın. Asistanın önerdiği değişiklikleri diff'te kontrol edin ve testi kendiniz çalıştırın. Sorun çözülmezse aşağıdaki metni doldurun.

~~~text
Park & Wash, branch feature/wash, klasörüm ParkAndWash/CarWash.
Görev: [rehberdeki görev]. Denediğim adımlar: [sırayla].
Beklenen: [sonuç]. Gördüğüm: [çıktı veya hata + dosya + satır].
İlk sorunu açıkla, doğrulamak için üç adım ver ve en küçük düzeltmeyi öner.
Sadece ParkAndWash/CarWash içindeki dosyaları düzenle. Ortak imzaları, veriyi ve diğer modülleri koru.
~~~

## Modül dosyaları ve örnek hesaplar

Visual Studio **File → Open → Project/Solution** ile `ParkAndWash.sln` açın. **View → Solution Explorer** içinde **CarWash** klasörüne girin. `WashForm.cs`, `WashManagementForm.cs` ve `WashService.cs` sizin alanınız. Formda Shift+F7 ile Designer, F4 → yıldırım ile olay, F7 ile kodu açın. Kendi kaynak ve Designer dosyalarınızı Visual Studio kaydeder. `Common`, `Development`, `Parking`, `Payment`, `Users`, `Program.cs` ve proje dosyasına müdahale etmeyin.

F5 öncesi **Debug** ve **Park & Wash - Geliştirici menüsü (Debug)** seçin. **Devrim · Oto yıkama** senaryosunda `yikamayaaday` için henüz kayıt yoktur. `yikama3`–`yikama5` sırada, `yikama6` alan 1'de, `yikama7` tamamlanmış durumdadır. Müşteri şifresi `Demo123!`, çalışan `calisan` / `ParkDemo8!`. Ekran listesinden **Çalışan yıkama yönetimi** açılır. Ekranlar arasında geçerken senaryoyu değiştirmediğiniz sürece veriler korunur.

## Görev sırası

| Sıra | Yer | Uygulama ve kontrol |
|---|---|---|
| 1 | `WashForm`, `SelectionChanged` | Designer'da `cmbPackage`, `chkPolish`, `chkRimCleaning` alanlarını bulun. ComboBox **SelectedIndexChanged** ve CheckBox **CheckedChanged** olaylarını kontrol edin. `lblPrice` üzerindeki hazır örnek hesabı W1–W2 ile doğrulayın. İlk geliştirmede `RefreshButtonClick` içine iki alanın müsaitlik ve rengini ekleyin. `lblBayOne`, `lblBayTwo`, `lblWaitingCount`, `lblOrderStatus` kullanılır. |
| 2 | `WashService.CreateWashOrder`, `WashForm.CreateOrderButtonClick` | `btnCreateOrder` ve `lblStatus` üzerinden sonucu gösterin. Araç, paket ve mevcut kayıt kontrolleri bittikten sonra ortak listeye `Waiting` kaydı ekleyin. Fiyatı `CalculateWashPrice` ile bir kez kaydedin. W3'te 3 → 4 bekleyen olur ve tekrar talep reddedilir. |
| 3 | `WashService.StartWash`, `WashManagementForm.StartButtonClick` | Designer'da `cmbBay` ve `btnStartWash` bulun. Alan numarası `SelectedIndex + 1`. `IsBayAvailable` sonrası bekleyen siparişleri `foreach` ile gezip en eski `CreatedAt`, eşitlikte en küçük Id kaydını seçin. `InProgress` ve alan numarasını yazın. W4–W5 ile boş ve dolu alanları deneyin. |
| 4 | `WashService.CompleteWash`, `WashManagementForm.CompleteButtonClick` | `btnCompleteWash` seçili alanın aktif kaydını tamamlar. `BayNumber` null olur. Yönetimde `lstQueue`, `lblQueue`, alan etiketleri, `btnRefresh` ve `lblStatus` güncellenir. W6'da müşteri tamamlandıyı görür ve alan açılır. W7 parkın korunduğunu doğrular. |

`WashService.GetVehicleWashOrder` ve `UserService.GetCurrentVehicle` ile müşterinin kaydını bulun. `AppData.WashOrders`, `AppData.Vehicles`, `Constants` ve `Theme` kullanın. Ödeme `GetWashFee` ve `HasPendingWash` sonuçlarını okur. [Metot sözleşmelerini](METHOD_CONTRACTS.md) değiştirmeyin. Basit `switch`, `if`, `List<WashOrder>`, `foreach`, `int?`, `decimal` yeterlidir.

Durum metni için örnek eşleme: `WashStatus.Waiting` → “Bekliyor”, `InProgress` → “Yıkanıyor”, `Completed` → “Tamamlandı”. Alan 1 boş görünüyorsa doluluğun yalnızca aktif siparişten hesaplandığına ve `BayNumber` değerine bakın. Paket fiyatı yanlışsa ComboBox sırasını enum ile karşılaştırın. [W1–W7 adımları](TEST_CASES.md)

## Sunum ve rapor

Sunumda iç-dış + cila tutarını, sıradan bir aracı alan 2'ye almayı ve tamamlamayı gösterin. [Rapor şablonuna](REPORT_TEMPLATE.md) sıra algoritmasını, ekran görüntülerini ve gerçekten yaptığınız W testlerini ekleyin.

## Görev kartları — birini bitirip test ederek ilerleyin

Her kart bağımsız bir geliştirme ve test adımıdır. Bir kartı tamamladığınızda gözlenen sonucu kaydedin, sonra sıradaki karta geçin.

### W-A · Müşteri önizlemesi ve alan göstergeleri

**Açılacak dosya ve metot** WashForm.cs → SelectionChanged ve RefreshButtonClick

**Başlangıç koşulu** Oto yıkama, yikamayaaday. İlk denemede seçili senaryoyu sıfırlayın.

1. cmbPackage sırasının WashPackage enum sırasıyla aynı olduğunu Designer’da doğrulayın. CheckBox olayları aynı SelectionChanged metoduna bağlıdır.
2. WashService.IsBayAvailable(1) ve (2) ile alan durumlarını ayrı ayrı okuyun. lblBayOne ve lblBayTwo üzerinde müsait veya dolu yazın. Theme.Available ve Theme.Occupied kullanın.
3. Kayıt varsa GetVehicleWashOrder ile durumu bulun. Waiting, InProgress, Completed değerlerine Türkçe karşılık verin. Kaydı olmayan araçta henüz talep olmadığını yazın.

**Başarı kontrolü** Alan 1 dolu, alan 2 müsait, 3 bekleyen. Dış yıkama 200 TL, iç-dış + cila 500 TL, jant da eklenince 575 TL. W1–W2.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Devrim olarak feature/wash dalında çalışıyorum.
Bugünkü tek görevim müşteri önizlemesi ve alan göstergeleri. Yalnızca ParkAndWash/CarWash içinde düzenleme yap.
Bakılacak dosya ve metot: WashForm.cs → SelectionChanged ve RefreshButtonClick. Docs/DEVRIM.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
WashForm önizlemesi ve alan durumları için mevcut SelectionChanged ve RefreshButtonClick üzerinden ilerle. Theme ve IsBayAvailable kullan. Yalnızca bu adımı yap ve W1–W2 senaryosunu açıkla.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Oto yıkama, yikamayaaday. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### W-B · Talep ve bekleme sırası

**Açılacak dosya ve metot** WashService.cs → CreateWashOrder

**Başlangıç koşulu** Oto yıkama, yikamayaaday. İlk denemede seçili senaryoyu sıfırlayın.

1. Araç kimliğini AppData.Vehicles içinde arayın. Paket geçersizse veya araçta ödeme bekleyen herhangi bir sipariş varsa false ve durum mesajı dönün.
2. Yeni sipariş kimliğini listedeki en büyük Id üzerinden verin. Hesaplanan fiyatı siparişe kaydedin, BayNumber null ve Status Waiting yapın.
3. CreatedAt parametresini kullanın. btnCreateOrder olayından sonucu okuyun, lblStatus ile kullanıcıya gösterin ve yenileyin.

**Başarı kontrolü** İlk talep sonrası 4 bekleyen. Tekrar basınca 4 kalır. yikama7’nin tamamlanmış fakat ödenmemiş kaydı da ikinci talebi engeller. W3.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Devrim olarak feature/wash dalında çalışıyorum.
Bugünkü tek görevim talep ve bekleme sırası. Yalnızca ParkAndWash/CarWash içinde düzenleme yap.
Bakılacak dosya ve metot: WashService.cs → CreateWashOrder. Docs/DEVRIM.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
CreateWashOrder için önce doğrulamaları, sonra tek kayıt eklemeyi adım adım anlat. Geçerli paketi ve tekrarlanan talebi ayır. Hatalı çağrıda AppData değişmesin. W3 ile doğrula.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Oto yıkama, yikamayaaday. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### W-C · Çalışan sıradaki aracı başlatır

**Açılacak dosya ve metot** WashService.cs → StartWash, WashManagementForm.cs → StartButtonClick

**Başlangıç koşulu** Oto yıkama, çalışan ekranı. İlk denemede seçili senaryoyu sıfırlayın.

1. cmbBay seçiminin 1 veya 2 olarak servise ulaştığını kontrol edin. IsBayAvailable false ise kayıtları değiştirmeyin.
2. foreach ile Waiting siparişlerini gezin. En erken CreatedAt, eşitlikte en düşük Id kaydını seçin. Kuyruk boşsa false dönün.
3. Seçilen siparişi InProgress yapıp alan numarasını yazın. lstQueue’yu yenilerken kayıtları sıra düzeninde gösterin. Araç plakası için VehicleId ile AppData.Vehicles kaydını eşleyin.

**Başarı kontrolü** Alan 2’de başlatınca en eski plaka yıkanıyor ve 2 araç bekliyor. Sonraki başlatma iki alan doluyken reddedilir. W4–W5.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Devrim olarak feature/wash dalında çalışıyorum.
Bugünkü tek görevim çalışan sıradaki aracı başlatır. Yalnızca ParkAndWash/CarWash içinde düzenleme yap.
Bakılacak dosya ve metot: WashService.cs → StartWash, WashManagementForm.cs → StartButtonClick. Docs/DEVRIM.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
StartWash için tek alan ve en eski Waiting sırası algoritmasını foreach ile öğret. Eşit CreatedAt durumunu da anlat. Çalışan ekranı güncellemesini ve W4–W5 testini ver.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Oto yıkama, çalışan ekranı. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### W-D · Yıkamayı tamamla ve alanı aç

**Açılacak dosya ve metot** WashService.cs → CompleteWash, WashManagementForm.cs → CompleteButtonClick

**Başlangıç koşulu** Oto yıkama, çalışan ekranı. İlk denemede seçili senaryoyu sıfırlayın.

1. Seçili numarayı ve o alandaki InProgress kaydı doğrulayın. Boş alan false dönmeli.
2. Kaydı Completed yapıp BayNumber alanını null yapın. Fiyatı ve siparişi ödeme yapılana kadar koruyun. Park dizisini olduğu gibi bırakın.
3. Yönetim ekranının iki alan etiketini yenileyin. Müşteri ekranına dönüp yikama6 seçerek tamamlandı durumunu görün.

**Başarı kontrolü** Alan 1 açılır, aynı alanı tekrar tamamlamak kayıt değiştirmez. W6. Park korunumu birleştirme sonrası W7.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Devrim olarak feature/wash dalında çalışıyorum.
Bugünkü tek görevim yıkamayı tamamla ve alanı aç. Yalnızca ParkAndWash/CarWash içinde düzenleme yap.
Bakılacak dosya ve metot: WashService.cs → CompleteWash, WashManagementForm.cs → CompleteButtonClick. Docs/DEVRIM.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
CompleteWash geçişinde kaydedilen fiyatın ve müşterinin kaydının nasıl korunacağını açıkla. W6 testini bağımsız, W7 testini entegrasyon adımı olarak göster.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Oto yıkama, çalışan ekranı. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### Teslimden önce son kontrol

- 4 kartın her birini ve ilgili testleri tamamladım. Sonuçlarını ve açık noktaları yazdım.
- Kendi modülümdeki geçici TODO ve geliştirme aşaması mesajlarını aradım. Tamamladığım işlerin geçici dönüşlerini kaldırdım.
- Visual Studio’da Debug derledim. Kendi müşteri/çalışan ekranım veya panellerim için tekrar F5 yaptım.
- PR karşılaştırması feature/wash → develop. Files changed altında kapsamı ve Checks altında sonucu kontrol ettim.
- Birleştirmeden sonra uçtan uca senaryoda kendi modülümün adımını test ettim ve modül raporunu doldurdum. [Birleştirme ve teslim testi](INTEGRATION_GUIDE.md)
