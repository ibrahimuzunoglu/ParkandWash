# Emre — Otopark

Park & Wash müşterinin kendi park yerini seçtiği ve çalışanın doluluğu izlediği bir WinForms ders projesidir. 12 park yerini, ücret ve süre bilgisini ve çalışan otopark ekranını geliştirirsiniz. Branch `feature/parking`, çalışma alanı `ParkAndWash/Parking`.

## Projeyi açın

GitHub davetini kabul edin, PowerShell veya Git Bash açıp aşağıdakileri yazın. Hesap ve Git adımları [GitHub rehberinde](GITHUB_GUIDE.md).

```powershell
git clone https://github.com/ibrahimuzunoglu/park-and-wash.git
cd park-and-wash
git switch feature/parking
```

Visual Studio **File → Open → Project/Solution** ile `ParkAndWash.sln` açın. **View → Solution Explorer** içinde proje altındaki **Parking** klasörünü genişletin. `ParkingForm.cs` ve `ParkingManagementForm.cs` üzerinde Shift+F7 tasarımı açar. F7 kodu açar. `ParkingService.cs` kuralları içerir. Kendi formunuzun Designer/resx dosyaları Visual Studio ile kaydedilebilir. `Common`, `Development`, `Payment`, `CarWash`, `Users`, `Program.cs` ve proje dosyasına müdahale etmeyin.

Üst çubuktan **Debug** ve **Park & Wash - Geliştirici menüsü (Debug)** seçip F5'e basın. **Emre · Otopark** senaryosunda `parketmemis` müşterisini seçin. Şifresi `Demo123!`. `parketmis` ilk yere 80 dakika önce park etmiştir. Başlangıçta 4 dolu ve 8 boş yer vardır. `park7`–`park14` ile dolu kapasiteyi deneyebilirsiniz. Çalışan ekranı menüde **Çalışan otopark yönetimi** olarak açılır. Çalışan hesabı `calisan` / `ParkDemo8!`.

## İlk düzenleme ve sonraki görevler

1. `ParkingForm.cs` → Shift+F7. İlk yeşil görünen boş yerlerden **Park 05** düğmesini seçin. F4 → **(Name)** alanında `btnPark05` kontrolünü, yıldırım sekmesinde **Click → ParkButtonClick** bağlantısını bulun. Tüm `btnPark01`–`btnPark12` düğmeleri aynı metoda bağlıdır. `Tag` değeri park numarasıdır. Olay, mevcut aracı bulup `ParkVehicle` çağırır. İlk kodunuzu `ParkingService.ParkVehicle` içindeki TODO'ya yazın.
2. Önce araç kimliğini `AppData.Vehicles` içinde `foreach` ile arayın. Park numarasının aralıkta olduğunu kontrol edin. Başka park kaydı ve yerin müsaitliğini kontrol edin. Tüm kontroller geçerse `IsOccupied`, `VehicleId`, `EntryTime` alanlarını doldurun. Önce hatalı üç çağrının veri değiştirmediğini P2–P4 ile kontrol edin. P1'de park düğmesi kırmızıya dönmeli ve sayaç 7 boş göstermeli.
3. `RefreshParking` içinde `lblVehicleParking`, `lblDuration`, `lblCurrentFee` alanlarını düzenleyin. `GetVehicleParkingSpot` null dönebilir. Süreyi girişten `DateTime.Now` çıkararak okuyun. `CalculateParkingFee` ortak ücreti verir. `lblAvailableCount`, `lblOccupiedCount` ve `lblHourlyRate` mevcut örnekte hazırdır. `Theme.Available` ve `Theme.Occupied` ile renk ve metni tutarlı tutun. P5'te 80 dakika 100 TL. Tam saatte ücret bir üst saate geçmez.
4. `ParkingManagementForm.cs` → Shift+F7. `btnRefresh` seçin, Click bağlantısından `RefreshButtonClick` metoduna gidin. `dgvParking` için Park, Durum, Plaka, Giriş sütunlarını ekleyin. Dolu yerlerin `VehicleId` değerini araç listesiyle eşleştirin. `lblOccupancy` ve `lblStatus` bilgilerini güncelleyin. P7'de dört plaka ve 4/12 görünür. P6'da `ReleaseParkingSpot` sonrası bayrak ve iki nullable alan temizlenir.

İlk erişim için örnek: `ParkingSpot spot = AppData.ParkingSpots[spotId - 1];`. Bu satırı sınır kontrolünden sonra çalıştırın. Diğer temel konular `if`, `for`, `foreach`, `DateTime?`, `decimal` ve dizi indeksleridir. [Sözleşmeler](METHOD_CONTRACTS.md) ile [P1–P7](TEST_CASES.md) kontrollerini birlikte izleyin.

Yanlış park yeri güncelleniyorsa `Tag` ve dizi indeksini kontrol edin. Boş alan sayısı yanlışsa aynı olay iki kez eklenmiş mi bakın. Yönetim tablosu kopya satırlar gösterirse yenilemeden önce eski görüntü satırlarını temizleyin. F5'te yalnızca baştan denemek için **Test verilerini sıfırla** kullanın.

## Gönderim, sunum ve rapor

```powershell
git status
git add ParkAndWash/Parking
git commit -m "Boş park yeri seçimini doğrula"
git push
```

PR'da hedef `develop` olsun. Sunumda Park 05'i seçin, ardından dolu yer ve ikinci park isteğinin reddini gösterin. Yönetim ekranına geçip plakayı ve 4/12 veya güncel doluluğu gösterin. [Rapor şablonuna](REPORT_TEMPLATE.md) dizi yapısını, başlayan saat hesabını, ekran görüntüsünü ve yaptığınız P testlerini ekleyin.
