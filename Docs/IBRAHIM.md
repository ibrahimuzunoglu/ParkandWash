# İbrahim — Ödeme ve işlem geçmişi

Park & Wash, 12 park yerini ve 2 yıkama alanını yöneten bellekte çalışan bir WinForms ders uygulamasıdır. Bu modül çıkış tutarını, simülasyonu, müşteri geçmişini ve çalışan gelirini yönetir. Branch `feature/payment`, çalışma alanı `ParkAndWash/Payment`.

## Açılış ve test verileri

GitHub davetini kabul ettikten sonra aşağıdaki komutları çalıştırın. Depo ve yetki adımları [GitHub rehberinde](GITHUB_GUIDE.md).

```powershell
git clone https://github.com/ibrahimuzunoglu/park-and-wash.git
cd park-and-wash
git switch feature/payment
```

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

## Gönderim, sunum ve rapor

```powershell
git status
git add ParkAndWash/Payment
git commit -m "Ödeme önizlemesini örnek araçlarla doğrula"
git push
```

Kendi branch'inizden `develop` için PR açın. Gerçek test sonuçlarını yazın. Sunumda `birlesik` ile tutarı, ardından bekleyen yıkamada çıkış engelini ve ödenmiş geçmişi gösterin. [Rapor şablonunda](REPORT_TEMPLATE.md) hesap adımlarını, kullandığınız ortak metotları, ekran görüntülerini ve O1–O8 gözlemlerini doldurun.
