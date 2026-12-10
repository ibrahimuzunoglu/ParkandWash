# Ömer — Kullanıcı yönetimi ve paneller

Park & Wash müşterinin aracını kaydettiği, çalışanın hizmetleri yönettiği bir WinForms ders projesidir. Kayıt, giriş, rol panelleri, ekran geçişi ve çıkış sizin modülünüzdür. Branch `feature/users`, çalışma alanı `ParkAndWash/Users`.

## Projeyi açın

GitHub davetini kabul edin. PowerShell veya Git Bash ile klonlayın. [GitHub rehberi](GITHUB_GUIDE.md)

```powershell
git clone https://github.com/ibrahimuzunoglu/park-and-wash.git
cd park-and-wash
git switch feature/users
```

Visual Studio **File → Open → Project/Solution** ile `ParkAndWash.sln` dosyasını açın. **View → Solution Explorer** içinde **Users** klasörünü bulun. Sorumlu olduğunuz dosyalar `RegisterForm.cs`, `LoginForm.cs`, `CustomerDashboard.cs`, `EmployeeDashboard.cs`, `UserService.cs` ve kendi form kaynaklarınızdır. `Common`, `Development`, `Payment`, `Parking`, `CarWash`, `Program.cs` ve proje dosyasını değiştirmeyin.

Debug geliştirici profili ile F5'e basın. **Ömer · Kullanıcılar** senaryosunda `musteri1`, `musteri2`, `musteri3` hesapları `Demo123!` şifresini kullanır. Araç plakaları sırasıyla `34 PW 102`, `34 PW 103`, `34 PW 104`. Çalışan `calisan` / `ParkDemo8!`. Ekran listesinden kayıt veya giriş formunu açın, ayrıca her iki panele doğrudan erişebilirsiniz.

## Görev sırası

1. `RegisterForm.cs` dosyasına sağ tıklayıp **View Designer** seçin. `txtFirstName`, `txtLastName`, `txtUsername`, `txtPassword`, `txtPlate`, `txtBrand`, `txtModel` alanlarını bulun. `btnRegister` seçip F4 → yıldırım → **Click → RegisterButtonClick** açın. Çağrının gittiği `UserService.Register` ilk görevinizdir. Kayıt sırasında boş alan, kullanıcı adı tekrarı ve plaka tekrarı için farklı mesajlar üretin. Önce giriş verisini kontrol edin, ardından iki modeli oluşturup iki listeye ekleyin.
2. `AppData.Users` ve `AppData.Vehicles` üzerinde `foreach` kullanın. Kullanıcı adında kenar boşluklarını temizleyin ve `StringComparison.OrdinalIgnoreCase` ile karşılaştırın. Plakada örneğe ve girilen değere aynı işlemi uygulayın. Örnek plakayı boşluklarından temizleyince `34 PW 102` ile `34pw102` aynı olmalı. `Vehicle.UserId` yeni müşterinin `User.Id` değeri olmalıdır. Geçerli kayıt sonrası `lblStatus` ve dönüş akışını tamamlayın. U1'de iki nesne eklenir, U2–U4'te eklenmez.
3. `LoginForm` Designer'da `txtUsername`, `txtPassword`, `btnLogin`, `btnRegister` ve `lblStatus` bulun. `LoginButtonClick` ve `RegisterButtonClick` açık. `UserService.Login` mevcut örnek hesapları kontrol eder. Yanlış şifre, boş bilgi ve doğru hesapla rol yönlendirmesini U4–U5 ile sınayın. `UseSystemPasswordChar` şifreyi görsel olarak gizler. Kayıt ve giriş ayrı adımlardır.
4. `CustomerDashboard` içinde `btnParking`, `btnWash`, `btnPayment`, `btnHistory` düğmelerinin olaylarına gidin. `EmployeeDashboard` içinde `btnParking`, `btnWash`, `btnRevenue` vardır. Hedef form sınıfları [sözleşmede](METHOD_CONTRACTS.md) sabittir. `DashboardLoad` ve `lblWelcome` ile oturum bilgisi gösterin. `btnLogout` → `LogoutButtonClick` yalnızca aktif kullanıcıyı temizler ve formu kapatır. U6'dan sonra hizmet listeleri aynı kalmalı. U7 ile normal girişe örnek müşterilerin taşınmadığını doğrulayın.

Gerekli konular `if-else`, `foreach`, `List<User>`, `List<Vehicle>`, `string.IsNullOrWhiteSpace`, `Trim`, `UserRole` ve nullable kontrolleridir. Küçük bir başlangıç: `if (string.IsNullOrWhiteSpace(username))` bloğunda `message` ata ve false dön. Başarısızlıkta iki liste değişmez. `GetCurrentVehicle()`, müşteriyi panelden modüle aktarır. Panelden çağrılan formlar için ortak imzaları ve parametresiz kurucuları kullanın. Diğer modüllerin tamamlanmasını beklemeden formların açıldığını test edebilirsiniz.

Kayıt eklenip giriş açılmıyorsa `Username` eşlemesine ve şifrenin değiştirilip değiştirilmediğine bakın. Çalışana yanlış panel açılıyorsa `CurrentUser.Role` değerini inceleyin. Pencereler dönmüyorsa `ShowDialog`, `Hide`, `Show` ve form kapanışlarını F10 ile takip edin. [U1–U7 testleri](TEST_CASES.md)

## Gönderim, sunum ve rapor

```powershell
git status
git add ParkAndWash/Users
git commit -m "Müşteri kaydında alan ve tekrar kontrolü ekle"
git push
```

Base `develop` olan PR açın. Sunumda geçerli kayıt, tekrarlanan plaka, yanlış şifre ve iki rolü sırayla gösterin. [Rapor şablonuna](REPORT_TEMPLATE.md) kullanıcı–araç ilişkisi, test çıktıları ve iki panelin ekran görüntülerini ekleyin.
