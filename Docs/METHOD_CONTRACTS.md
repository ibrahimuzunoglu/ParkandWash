# Metot sözleşmeleri

Servisler statiktir. Formlar arası public giriş noktaları parametresiz kuruculardır. Çağıran müşteri ekranlarında araç kimliğini `UserService.GetCurrentVehicle()` ile bulur. Çalışan ekranları çalışan panelinden veya Debug menüsündeki çalışan örneğinden açılır. `bool` ve `out string message` dönen işlemlerde `false` hata veya henüz geliştirilmemiş iş demektir ve durumu değiştirmez. Başarı mesajı Türkçe yazılır veya boş bırakılır. Zaman parametresine formdan `DateTime.Now`, sınır testinden sabit değer verilir.

## ParkingService — Emre

| Public imza | Davranış |
|---|---|
| `static bool ParkVehicle(int vehicleId, int spotId, DateTime entryTime, out string message)` | Mevcut araç ve 1–12 arasındaki boş yeri doğrula. Araç zaten park etmişse reddet. `IsOccupied`, `VehicleId` ve `EntryTime` birlikte yazılır. Geçici sürüm veri yazmadan false döner. |
| `static decimal CalculateParkingFee(int vehicleId, DateTime now)` | Park yoksa veya saat girişten önceyse 0. Giriş anı dahil minimum 1 saat. Tam saat aşılınca bir sonraki saat eklenir. Hazır örnek hesap vardır. |
| `static bool ReleaseParkingSpot(int vehicleId)` | Mevcut parkı bul ve üç alanı boş duruma getir. Park yoksa false. Bu dar kapsamlı yardımcı ödeme sırasında çağrılır ve başlangıç sürümünde çalışır. |
| `static ParkingSpot? GetVehicleParkingSpot(int vehicleId)` | Aracın dolu park kaydını veya null döndür. |
| `static int GetAvailableSpotCount()` | Boş park yerlerini say. |

## WashService — Devrim

| Public imza | Davranış |
|---|---|
| `static decimal CalculateWashPrice(WashPackage package, bool hasPolish, bool hasRimCleaning)` | Paket ücreti ve seçili ekstraları toplar. Geçersiz paket 0 döner. Örnek fiyat hesabı çalışır. |
| `static bool CreateWashOrder(int vehicleId, WashPackage package, bool hasPolish, bool hasRimCleaning, DateTime createdAt, out string message)` | Mevcut araç ve paket gerekir. Ödenmemiş kaydı olan aracı reddet. Fiyatı kayda yaz, durum `Waiting`, alan null. Geçici sürüm ekleme yapmaz. |
| `static bool StartWash(int bayNumber, out string message)` | Geçerli boş alanda en eski bekleyen kaydı başlat. Eşit saatte küçük Id önce gelir. Diğer kayıtlara ve parka dokunulmaz. Geçici sürüm false döner. |
| `static bool CompleteWash(int bayNumber, out string message)` | Seçili alandaki `InProgress` kaydı `Completed` yap ve `BayNumber` alanını temizle. Boş veya geçersiz alan reddedilir. Geçici sürüm false döner. |
| `static decimal GetWashFee(int vehicleId)` | Ödenmemiş `Completed` kaydın fiyatı, aksi durumda 0. |
| `static bool HasPendingWash(int vehicleId)` | `Waiting` veya `InProgress` kaydı varsa true. |
| `static WashOrder? GetVehicleWashOrder(int vehicleId)` | Aracın tek aktif kaydı, varsa tamamlanmış kayıt dahil. Kayıt yoksa null. |
| `static int GetWaitingCount()` | Yalnızca `Waiting` kayıtlarını say. |
| `static bool IsBayAvailable(int bayNumber)` | 1–2 arasındaki alanda `InProgress` yoksa true. Geçersiz alan false. |

## UserService — Ömer

| Public imza | Davranış |
|---|---|
| `static bool Register(string firstName, string lastName, string username, string password, string plate, string brand, string model, out string message)` | Boş alanları, büyük/küçük harften bağımsız kullanıcı adı ve plaka tekrarını kontrol et. Kullanıcı adında kenar boşluklarını temizle. Plakada boşlukları kaldırıp büyük harfe çevirerek karşılaştır. Aynı doğrulama örnek plakaları da kapsar. Müşteri ve aracı birlikte ekle. Oturum açmaz. Geçici sürüm ekleme yapmaz. |
| `static bool Login(string username, string password, out string message)` | Kullanıcı adını kenar boşluklarından ve harf farkından bağımsız, şifreyi bire bir kontrol eder. Eşleşme varsa `CurrentUser` atanır. Hata oturumu boş bırakır. Örnek hesaplarla çalışır. |
| `static void Logout()` | Yalnızca `CurrentUser` alanını temizler. |
| `static Vehicle? GetCurrentVehicle()` | Aktif müşteri aracını döndürür. Çalışanda veya müşteri aracı yoksa null. |

## PaymentService — İbrahim

| Public imza | Davranış |
|---|---|
| `static bool CanCheckout(int vehicleId, out string message)` | En az bir aktif hizmet gerekir. `Waiting` veya `InProgress` yıkama varken false. Yalnızca uygunluğu kontrol eder. |
| `static Transaction CalculateTotal(int vehicleId, DateTime now)` | Park ve tamamlanan yıkama ücretlerini hesapla. İki hizmet varsa park üzerinden %20 indirim uygula. Önizleme `Id = 0` döner ve listeye eklenmez. Hizmet yoksa tutarlar sıfır. |
| `static bool CompletePayment(int vehicleId, DateTime now, out string message)` | Müşterinin aktif aracını ve çıkış uygunluğunu yeniden doğrula. Tek bir işlem kaydet, varsa parkı boşalt, ücretlendirilen yıkamayı kaldır. Aynı çağrı tekrarlandığında aktif kayıt olmadığı için false dönmeli. Yeniden park veya yıkama yeni işlem sayılır. Geçici sürüm her zaman false döner ve veri yazmaz. |
| `static List<Transaction> GetCustomerHistory(int userId)` | İstenen müşterinin ödemelerinden oluşan gösterim listesi. Sonuç elemanlarını salt veri olarak kullanın. |
| `static (decimal ParkingRevenue, decimal WashRevenue, decimal TotalRevenue, int VehicleCount) GetDailyRevenue(DateTime day)` | `Date.Date` eşleşen ödenmiş işlemler. Park geliri indirim sonrası, yıkama geliri brüt, toplam işlemlerin `Total` toplamı, sayı benzersiz araç adedidir. |

## Form bağlantıları

- Müşteri paneli `new ParkingForm()`, `new WashForm()`, `new PaymentForm()`, `new HistoryForm()` açar.
- Çalışan paneli `new ParkingManagementForm()`, `new WashManagementForm()`, `new RevenueForm()` açar.
- `LoginForm` üzerinden `RegisterForm`, `CustomerDashboard` ve `EmployeeDashboard` açılır. Alt ekranlar `ShowDialog(this)` ve `using` ile açılabilir.
