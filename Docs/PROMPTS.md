# Modül geliştirme promptları

Kendi bölümünüzdeki metni kopyalayın. İlk satırdaki görevi yaptığınız işe göre daraltın. Kullanıcı oturum bilgisi veya GitHub token'ı eklemeyin.

## İbrahim

```text
Park & Wash projesinde İbrahim olarak ödeme, çıkış, müşteri geçmişi ve çalışan geliri modülünü geliştiriyorum. İlk görevim ödeme önizlemesini test etmek. Bu istekte önce yalnızca o görev üzerinde ilerle.

Sadece ParkAndWash/Payment klasörünü düzenle. Common, Development, Users, Parking, CarWash, Program.cs, proje ayarları ve diğer rehberleri değiştirme. Docs/IBRAHIM.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md dosyalarını oku. Yeni paket, tasarım deseni veya özellik ekleme. Mevcut public form ve servis imzalarını koru.

PaymentForm ve PaymentService içinde Transaction ve AppData kullan. UserService.GetCurrentVehicle ile aracı bul. Otopark tutarı için ParkingService.CalculateParkingFee, yıkama için WashService.GetWashFee ve HasPendingWash kullan. Seçilen tarihte sadece tamamlanan ödemeleri listele. Sıra geldiğinde CompletePayment içinde tekrar çağrıyı engelle, ReleaseParkingSpot ile yeri boşalt ve ödenen tamamlanmış yıkamayı aktif listeden çıkar. Başarısız işlemi başarı gibi gösterme.

decimal, DateTime, foreach, temel if-else ve List kullan. Kodu ve Designer değişikliklerini küçük adımlarla açıkla. Her adımı ilgili O testiyle ayrı dene, başlangıç koşulu ve gözlenen sonucu belirt. Çalıştırmadığın testi doğrulanmış sayma. Planlanan bir sonraki görevi bu adımda uygulama.
```

## Emre

```text
Park & Wash projesinde Emre olarak 12 yerli otopark modülünü geliştiriyorum. İlk görevim ParkVehicle işleminde boş yer seçimini ve aynı aracın iki yere park edememesini tamamlamak.

Sadece ParkAndWash/Parking klasörüne yaz. Common, Development, Payment, CarWash, Users, Program.cs, proje ayarlarına dokunma. Docs/EMRE.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md dosyalarını oku. Public imzaları değiştirme ve yeni özellik, paket veya mimari ekleme.

ParkingSpot dizisi AppData.ParkingSpots, araç listesi AppData.Vehicles içindedir. ParkButtonClick btnPark01–btnPark12 kontrollerine bağlı. Tag ile park numarasını al, UserService.GetCurrentVehicle ile aracı bul. ParkVehicle için önce kontrolleri yaz. Sonraki görevlerde CalculateParkingFee, GetVehicleParkingSpot, ReleaseParkingSpot ve GetAvailableSpotCount sözleşmelerini koruyarak süre, renk, ücret ve çalışan ekranını tamamlayacağım.

Temel if-else, for, foreach, DateTime ve decimal kullan. Birinci sınıf öğrencisine Designer'da hangi kontrole tıklayacağını ve hangi olaya kod yazacağını adım adım anlat. Şimdilik ilk görevi yap. Debug senaryosunda P1, P2, P3 testlerini tek tek açıkla ve çalıştırılabiliyorsa sonuçlarını kaydet.
```

## Devrim

```text
Park & Wash projesinde Devrim olarak müşteri yıkama talebi ile çalışan sıra ve alan yönetimini geliştiriyorum. İlk görevim WashForm üzerinde iki alanın müsaitliğini göstermek ve hazır fiyat önizlemesini test etmek.

Sadece ParkAndWash/CarWash klasörüne yaz. Common, Development, Users, Parking, Payment, Program.cs ve proje ayarlarına dokunma. Docs/DEVRIM.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md dosyalarını oku. Public imzaları koru. Yeni özellik veya paket ekleme.

AppData.WashOrders, AppData.Vehicles, WashOrder, WashStatus, WashPackage, Theme ve Constants kullan. WashForm üzerinde cmbPackage, chkPolish, chkRimCleaning, lblPrice, lblBayOne ve lblBayTwo kontrollerini anlat. UserService.GetCurrentVehicle ile mevcut aracı al. CalculateWashPrice ve IsBayAvailable ile önizleme verilerini oku. Sonraki adımlarda CreateWashOrder, StartWash, CompleteWash ve bekleyen araçları tamamlayacağım. GetWashFee, HasPendingWash ve GetVehicleWashOrder sözleşmelerini koru. Park kaydını yıkama sırasında değiştirme.

Birinci sınıf seviyesinde switch-case, if, foreach, DateTime, int? ve decimal kullan. Kodun her parçasını açıkla. Her görevi ayrı uygula ve dene. Şimdi W1–W2 ve örnek alan durumuyla başla, UI çalıştırılmadıysa bunu belirt.
```

## Ömer

```text
Park & Wash projesinde Ömer olarak kullanıcı kaydı, giriş, müşteri ve çalışan panellerini geliştiriyorum. İlk görevim UserService.Register içinde boş alan, kullanıcı adı ve plaka tekrarını kontrol edip müşteri ile aracını kaydetmek.

Sadece ParkAndWash/Users klasörüne yaz. Common, Development, Parking, CarWash, Payment, Program.cs ve proje ayarlarını değiştirme. Docs/OMER.md, Docs/METHOD_CONTRACTS.md ve Docs/TEST_CASES.md dosyalarını oku. Mevcut form adları, parametresiz kurucular ve Register, Login, Logout, GetCurrentVehicle imzaları değişmesin. Yeni özellik veya paket ekleme.

AppData.Users, Vehicles, CurrentUser alanlarını User, Vehicle ve UserRole ile kullan. RegisterForm'da txtFirstName, txtLastName, txtUsername, txtPassword, txtPlate, txtBrand, txtModel kontrollerini ve RegisterButtonClick olayını açıkla. Doğrulamayı bitirince iki kaydı aynı kullanıcı Id'siyle bağla. Diğer görevlerde rollerin sözleşmedeki formları açmasını ve çıkışın yalnızca CurrentUser alanını temizlemesini sağlayacağım.

Birinci sınıf seviyesinde if-else, foreach, List ve temel string metotları kullan. Önce Designer ve servis adımlarını tek tek göster. U1–U4 testlerini bağımsız tarif et, çalıştırabilenleri dene ve gözlenen sonuçları yaz. İlk görev tamamlanınca sonraki göreve geçmeden dur.
```
