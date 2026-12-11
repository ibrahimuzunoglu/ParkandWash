# Ömer — Kullanıcı yönetimi ve paneller

Park & Wash müşterinin aracını kaydettiği, çalışanın hizmetleri yönettiği bir WinForms ders projesidir. Kayıt, giriş, rol panelleri, ekran geçişi ve çıkış sizin modülünüzdür. Branch `feature/users`, çalışma alanı `ParkAndWash/Users`.

## İlk gün — Kurulumdan ilk teste

1. E-postadaki GitHub davetini açın, kendi hesabınızla giriş yapın ve **Accept invitation** seçin. [Park & Wash depo sayfasını](https://github.com/ibrahimuzunoglu/park-and-wash) açın. 404 görüyorsanız sağ üstteki profil hesabını ve davet durumunu kontrol edin. Yayın tamamlanmadan bağlantı 404 verebilir.
2. Windows'ta [Git for Windows](https://git-scm.com/install/windows) kurun. Başlat menüsünden **PowerShell** açın. `git --version` yazın. Komut bulunamazsa PowerShell'i kapatıp yeniden açın.
3. **Visual Studio Installer → Modify/Install → Workloads → .NET desktop development** bölümünü seçin. Visual Studio 2022 17.8 veya .NET 8 destekleyen yeni bir sürümü kullanın. `dotnet --list-sdks` çıktısında 8.0.x sürümünü arayın.
4. Windows PowerShell'de aşağıdaki komutları tek tek çalıştırın. `clone` yerel bir kopya indirir. `switch` çalışma dalınızı seçer. Daha önce indirdiyseniz aynı klasörde yeniden klonlamayın.

~~~powershell
cd $env:USERPROFILE
git clone https://github.com/ibrahimuzunoglu/park-and-wash.git
cd park-and-wash
git switch feature/users
git branch --show-current
git status --short
~~~

Son iki komut sırasıyla `feature/users` ve boş çıktı göstermeli. GitHub giriş ekranı açılırsa daveti kabul ettiğiniz hesabı seçin. Branch bulunamazsa `git fetch origin` ve `git branch -a` ile `remotes/origin/feature/users` satırını arayın. Varsa `git switch --track origin/feature/users` kullanın.

5. Visual Studio'da **File → Open → Project/Solution** yoluyla kökteki `ParkAndWash.sln` dosyasını açın. **View → Solution Explorer** bölümünde çözümün altındaki **ParkAndWash** projesini genişletin. **Ctrl+Shift+B** ile derleyin. Hata olduğunda **View → Error List → Build Only** seçin ve listedeki ilk hataya çift tıklayın.
6. Üst çubukta **Debug** ve **Park & Wash - Geliştirici menüsü (Debug)** profili seçiliyken **F5** tuşuna basın. Kendi senaryonuzu, müşteriyi ve ekranı seçin. Ekranı kapatınca menüye dönersiniz. Aynı senaryoda veriler korunur. **Test verilerini sıfırla** başlangıç koşullarını geri getirir. **Shift+F5** hata ayıklamayı durdurur.

### Form ve olay düzenleme

1. Solution Explorer'da `RegisterForm.cs` üzerinde sağ tıklayın ve **View Designer** seçin. **Shift+F7** Designer, **F7** kod ekranıdır. Ana `.cs` dosyasını seçin.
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
git add ParkAndWash/Users
git diff --cached
git commit -m "Kayıt alanları ve tekrarları doğrula"
git push -u origin feature/users
~~~

- İlk commit Git kimliği isterse `git config user.name "Ad Soyad"` ve `git config user.email "GitHub e-postanız"` çalıştırın. Sonra commit'i yeniden deneyin. Uzun diff ekranından **q** ile çıkabilirsiniz. Yanlışlıkla stage ettiğiniz dosyayı `git restore --staged -- DOSYA_YOLU` ile commit listesinden çıkarın.
- GitHub **Pull requests → New pull request** ekranında **base = develop**, **compare = feature/users** seçin. **Files changed** bölümünde dosyaları kontrol edin. PR şablonuna görevleri, gözlenen testleri, ekran görüntülerini ve açık işleri yazın. **Checks** sekmesindeki derleme hatalarını kendi branch'inizde düzeltip tekrar push edin. Açık PR yeni commit'i alır.
- Ortak güncelleme gerektiğinde temiz çalışma ağacıyla kendi branch'inizde `git fetch origin` ve `git merge origin/develop` kullanın. Çakışan dosyayı `git status` gösterir. Visual Studio **Git Changes → Unmerged Changes** üzerinde kendi dosyanızı çözün. Emin değilseniz temiz başlayan merge'ü `git merge --abort` ile durdurun ve ilgili dosya sahibiyle çözün.
- Rapora kendi algoritmanızın kısa açıklamasını, iki ekran görüntüsünü, test sonuçlarını ve yapay zekâ desteğini ekleyin. [Rapor şablonu](REPORT_TEMPLATE.md)

### Bir görevde yapay zekâ desteği alın

Aşağıdaki görevlerden birinin promptunu kopyalayın. Codex'te solution klasörünü açın. ChatGPT depo dosyalarını göremiyorsa yalnızca ilgili form/servis kodunu ve sözleşmeyi paylaşın. Asistanın önerdiği değişiklikleri diff'te kontrol edin ve testi kendiniz çalıştırın. Sorun çözülmezse aşağıdaki metni doldurun.

~~~text
Park & Wash, branch feature/users, klasörüm ParkAndWash/Users.
Görev: [rehberdeki görev]. Denediğim adımlar: [sırayla].
Beklenen: [sonuç]. Gördüğüm: [çıktı veya hata + dosya + satır].
İlk sorunu açıkla, doğrulamak için üç adım ver ve en küçük düzeltmeyi öner.
Sadece ParkAndWash/Users içindeki dosyaları düzenle. Ortak imzaları, veriyi ve diğer modülleri koru.
~~~

## Modül dosyaları ve örnek hesaplar

Visual Studio **File → Open → Project/Solution** ile `ParkAndWash.sln` dosyasını açın. **View → Solution Explorer** içinde **Users** klasörünü bulun. Sorumlu olduğunuz dosyalar `RegisterForm.cs`, `LoginForm.cs`, `CustomerDashboard.cs`, `EmployeeDashboard.cs`, `UserService.cs` ve kendi form kaynaklarınızdır. `Common`, `Development`, `Payment`, `Parking`, `CarWash`, `Program.cs` ve proje dosyasını değiştirmeyin.

Debug geliştirici profili ile F5'e basın. **Ömer · Kullanıcılar** senaryosunda `musteri1`, `musteri2`, `musteri3` hesapları `Demo123!` şifresini kullanır. Araç plakaları sırasıyla `34 PW 102`, `34 PW 103`, `34 PW 104`. Çalışan `calisan` / `ParkDemo8!`. Ekran listesinden kayıt veya giriş formunu açın, ayrıca her iki panele doğrudan erişebilirsiniz.

## Görev sırası

1. `RegisterForm.cs` dosyasına sağ tıklayıp **View Designer** seçin. `txtFirstName`, `txtLastName`, `txtUsername`, `txtPassword`, `txtPlate`, `txtBrand`, `txtModel` alanlarını bulun. `btnRegister` seçip F4 → yıldırım → **Click → RegisterButtonClick** açın. Çağrının gittiği `UserService.Register` ilk görevinizdir. Kayıt sırasında boş alan, kullanıcı adı tekrarı ve plaka tekrarı için farklı mesajlar üretin. Önce giriş verisini kontrol edin, ardından iki modeli oluşturup iki listeye ekleyin.
2. `AppData.Users` ve `AppData.Vehicles` üzerinde `foreach` kullanın. Kullanıcı adında kenar boşluklarını temizleyin ve `StringComparison.OrdinalIgnoreCase` ile karşılaştırın. Plakada örneğe ve girilen değere aynı işlemi uygulayın. Örnek plakayı boşluklarından temizleyince `34 PW 102` ile `34pw102` aynı olmalı. `Vehicle.UserId` yeni müşterinin `User.Id` değeri olmalıdır. Geçerli kayıt sonrası `lblStatus` ve dönüş akışını tamamlayın. U1'de iki nesne eklenir, U2–U4'te eklenmez.
3. `LoginForm` Designer'da `txtUsername`, `txtPassword`, `btnLogin`, `btnRegister` ve `lblStatus` bulun. `LoginButtonClick` ve `RegisterButtonClick` açık. `UserService.Login` mevcut örnek hesapları kontrol eder. Yanlış şifre, boş bilgi ve doğru hesapla rol yönlendirmesini U4–U5 ile sınayın. `UseSystemPasswordChar` şifreyi görsel olarak gizler. Kayıt ve giriş ayrı adımlardır.
4. `CustomerDashboard` içinde `btnParking`, `btnWash`, `btnPayment`, `btnHistory` düğmelerinin olaylarına gidin. `EmployeeDashboard` içinde `btnParking`, `btnWash`, `btnRevenue` vardır. Hedef form sınıfları [sözleşmede](METHOD_CONTRACTS.md) sabittir. `DashboardLoad` ve `lblWelcome` ile oturum bilgisi gösterin. `btnLogout` → `LogoutButtonClick` yalnızca aktif kullanıcıyı temizler ve formu kapatır. U6'dan sonra hizmet listeleri aynı kalmalı. U7 ile normal girişe örnek müşterilerin taşınmadığını doğrulayın.

Gerekli konular `if-else`, `foreach`, `List<User>`, `List<Vehicle>`, `string.IsNullOrWhiteSpace`, `Trim`, `UserRole` ve nullable kontrolleridir. Küçük bir başlangıç: `if (string.IsNullOrWhiteSpace(username))` bloğunda `message` ata ve false dön. Başarısızlıkta iki liste değişmez. `GetCurrentVehicle()`, müşteriyi panelden modüle aktarır. Panelden çağrılan formlar için ortak imzaları ve parametresiz kurucuları kullanın. Diğer modüllerin tamamlanmasını beklemeden formların açıldığını test edebilirsiniz.

Kayıt eklenip giriş açılmıyorsa `Username` eşlemesine ve şifrenin değiştirilip değiştirilmediğine bakın. Çalışana yanlış panel açılıyorsa `CurrentUser.Role` değerini inceleyin. Pencereler dönmüyorsa `ShowDialog`, `Hide`, `Show` ve form kapanışlarını F10 ile takip edin. [U1–U7 testleri](TEST_CASES.md)

## Sunum ve rapor

Sunumda geçerli kayıt, tekrarlanan plaka, yanlış şifre ve iki rolü sırayla gösterin. [Rapor şablonuna](REPORT_TEMPLATE.md) kullanıcı–araç ilişkisi, test çıktıları ve iki panelin ekran görüntülerini ekleyin.

## Görev kartları — birini bitirip test ederek ilerleyin

Her kart bağımsız bir geliştirme ve test adımıdır. Bir kartı tamamladığınızda gözlenen sonucu kaydedin, sonra sıradaki karta geçin.

### U-A · Kayıt alanları ve tekrar kontrolü

**Açılacak dosya ve metot** UserService.cs → Register, RegisterForm.cs → RegisterButtonClick

**Başlangıç koşulu** Kullanıcılar, Müşteri kaydı. İlk denemede seçili senaryoyu sıfırlayın.

1. Yedi TextBox değerinin servise doğru sırayla geldiğini breakpoint ile kontrol edin. Her boş alan için anlaşılır mesaj verip false dönün.
2. Kullanıcı adını Trim edin, mevcut kullanıcılarla OrdinalIgnoreCase karşılaştırın. Hem kayıtlı hem yeni plakayı boşluklardan arındırıp büyük harfle karşılaştırın.
3. İki kontrol bittikten sonra Users ve Vehicles listelerinden ayrı Id üretin. Customer rolünde User ve bir Vehicle oluşturun. Vehicle.UserId, User.Id ile aynı olsun.
4. Başarı durumunda iki kaydı ekleyip true dönün. Form false durumunda lblStatus mesajını gösterir, true durumunda girişe dönmek için kayıt formunu kapatır.

**Başarı kontrolü** Geçerli kayıt bir kullanıcı ve bir araç ekler. MUSTERI1, 34pw102 ve boş alan denemelerinde sayaçlar artmaz. U1–U4.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Ömer olarak feature/users dalında çalışıyorum.
Bugünkü tek görevim kayıt alanları ve tekrar kontrolü. Yalnızca ParkAndWash/Users içinde düzenleme yap.
Bakılacak dosya ve metot: UserService.cs → Register, RegisterForm.cs → RegisterButtonClick. Docs/OMER.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
Register için yedi alanı, kullanıcı adı ve plaka tekrarının nasıl karşılaştırılacağını ve iki kaydın nasıl bağlanacağını anlat. RegisterButtonClick sonucunu bağla, U1–U4 için birer test ver.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Kullanıcılar, Müşteri kaydı. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### U-B · Giriş ve doğru role gönderme

**Açılacak dosya ve metot** LoginForm.cs → LoginButtonClick, UserService.cs → Login

**Başlangıç koşulu** Kullanıcılar, Giriş. İlk denemede seçili senaryoyu sıfırlayın.

1. Kullanıcı adında kenar boşluğu ve harf farkı kabulünü, şifrede bire bir eşleşmeyi ayrı test edin.
2. Başarısızlıkta lblStatus mesajını ve CurrentUser null durumunu kontrol edin. Başarıda txtPassword temizlenmeli.
3. Çalışan oturumu EmployeeDashboard, müşteri oturumu CustomerDashboard açmalı. Form kapanınca giriş penceresi görünmeli.

**Başarı kontrolü** Yanlış şifre hiçbir panel açmaz. musteri1 doğru şifreyle müşteri, calisan çalışan paneline gider. U4–U5.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Ömer olarak feature/users dalında çalışıyorum.
Bugünkü tek görevim giriş ve doğru role gönderme. Yalnızca ParkAndWash/Users içinde düzenleme yap.
Bakılacak dosya ve metot: LoginForm.cs → LoginButtonClick, UserService.cs → Login. Docs/OMER.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
Mevcut Login ve LoginButtonClick kodunu U4–U5 için incele. Gerekirse yalnızca Users içinde küçük düzeltme öner. Şifre karşılaştırmasını değiştirmeden teknik nedeni açıkla.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Kullanıcılar, Giriş. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### U-C · Paneller, araç bilgisi ve çıkış

**Açılacak dosya ve metot** CustomerDashboard.cs ve EmployeeDashboard.cs → DashboardLoad ve LogoutButtonClick

**Başlangıç koşulu** Kullanıcılar, iki paneli ayrı ayrı aç. İlk denemede seçili senaryoyu sıfırlayın.

1. Designer’da lblWelcome adını doğrulayın. Müşteri panelinde GetCurrentVehicle ile araç ve plaka bilgisi gösterin. Çalışan panelinde rol ve kullanıcı adını gösterin.
2. Müşteri olarak dört, çalışan olarak üç modül düğmesini aç/kapat. Açılan formun sınıfını METHOD_CONTRACTS.md ile karşılaştırın.
3. Oturumu kapatınca yalnızca CurrentUser temizlensin. Giriş ekranı ve geliştirici menüsünde tekrar giriş yapın.

**Başarı kontrolü** Her düğme doğru formu açar ve kapanınca üst pencereye döner. Çıkışta hizmet listeleri korunur. U5–U6.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Ömer olarak feature/users dalında çalışıyorum.
Bugünkü tek görevim paneller, araç bilgisi ve çıkış. Yalnızca ParkAndWash/Users içinde düzenleme yap.
Bakılacak dosya ve metot: CustomerDashboard.cs ve EmployeeDashboard.cs → DashboardLoad ve LogoutButtonClick. Docs/OMER.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
İki panelin açtığı form adlarını sözleşmeye göre kontrol et. DashboardLoad’a müşteri plakasını ve çalışan rolünü ekleme adımlarını ver. Logout davranışını U6 ile test et.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Kullanıcılar, iki paneli ayrı ayrı aç. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### U-D · Normal başlangıç ve son kontrol

**Açılacak dosya ve metot** LoginForm.cs → RegisterButtonClick ve LoginButtonClick

**Başlangıç koşulu** Debug menüsü, sonra Normal uygulamayı aç. İlk denemede seçili senaryoyu sıfırlayın.

1. Normal girişte musteri1 ile dene. Ardından calisan ile giriş yap ve çıkış yap.
2. Normal uygulamada yeni plakalı bir müşteri kaydı açın. Giriş ekranına dönüp yeni hesapla giriş yapın, araç bilgisini kontrol edin.
3. Uygulamayı kapatıp yeniden açın. Bellek kayıtlarının sıfırlanması gerekir. Git’te yalnızca Users dosyalarını gönderin.

**Başarı kontrolü** Debug müşteri hesabı normal girişte çalışmaz. Yeni kayıt aynı oturumda kullanılabilir. U7.

**Kopyalanabilir görev promptu**

~~~text
Park & Wash (.NET 8 WinForms) projesinde Ömer olarak feature/users dalında çalışıyorum.
Bugünkü tek görevim normal başlangıç ve son kontrol. Yalnızca ParkAndWash/Users içinde düzenleme yap.
Bakılacak dosya ve metot: LoginForm.cs → RegisterButtonClick ve LoginButtonClick. Docs/OMER.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md belgelerine uy.
U7 için Debug ve normal başlangıcı ayrı adımlarla denetle. Kullanıcı modülünde eksik kalan TODO varsa göster. Program.cs ve Development dosyalarını değiştirme.
Common, Development, Program.cs, proje ayarları ve diğer modülleri koru. Public imzaları değiştirme ve yeni paket ekleme.
Birinci sınıf seviyesinde temel if, foreach, List ve DateTime kullan. Önce nereye tıklayacağımı, sonra hangi satırı neden değiştireceğimi açıkla.
Başlangıç örneğim: Debug menüsü, sonra Normal uygulamayı aç. Sonunda manuel testin adımlarını, beklenen sonucu ve çalıştırabildiğin kontrolleri ayrı yaz.
Bu görev bitince sonraki göreve geçme.
~~~

### Teslimden önce son kontrol

- 4 kartın her birini ve ilgili testleri tamamladım. Sonuçlarını ve açık noktaları yazdım.
- Kendi modülümdeki geçici TODO ve geliştirme aşaması mesajlarını aradım. Tamamladığım işlerin geçici dönüşlerini kaldırdım.
- Visual Studio’da Debug derledim. Kendi müşteri/çalışan ekranım veya panellerim için tekrar F5 yaptım.
- PR karşılaştırması feature/users → develop. Files changed altında kapsamı ve Checks altında sonucu kontrol ettim.
- Birleştirmeden sonra uçtan uca senaryoda kendi modülümün adımını test ettim ve modül raporunu doldurdum. [Birleştirme ve teslim testi](INTEGRATION_GUIDE.md)
