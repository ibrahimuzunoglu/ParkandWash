# Devrim — Oto yıkama

Park & Wash müşterinin paket seçtiği ve çalışanın iki yıkama alanını yönettiği bir WinForms ders projesidir. Yıkama talebi, sıra, alan ve durum akışı sizin modülünüzdür. Branch `feature/wash`, çalışma alanı `ParkAndWash/CarWash`.

## Projeyi ve örnekleri açın

GitHub davetini kabul edin ve aşağıdaki komutları çalıştırın. [GitHub rehberi](GITHUB_GUIDE.md)

```powershell
git clone https://github.com/ibrahimuzunoglu/park-and-wash.git
cd park-and-wash
git switch feature/wash
```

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

## Gönderim, sunum ve rapor

```powershell
git status
git add ParkAndWash/CarWash
git commit -m "Yıkama alanlarının durumunu göster"
git push
```

Base `develop` olan PR açın. Sunumda iç-dış + cila tutarını, sıradan bir aracı alan 2'ye almayı ve tamamlamayı gösterin. [Rapor şablonuna](REPORT_TEMPLATE.md) sıra algoritmasını, ekran görüntülerini ve gerçekten yaptığınız W testlerini ekleyin.
