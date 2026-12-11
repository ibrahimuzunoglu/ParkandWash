# Proje özeti

Park & Wash tek uygulamada 12 park yerini ve 2 yıkama alanını yönetir. Müşteri bir araçla kayıt olur, boş yere park eder, yıkama talebi oluşturur ve çıkış sırasında ödeme simülasyonu yapar. Çalışan otoparkı gözlemler, yıkama sırasını yönetir ve günlük kazancı görüntüler.

| Hizmet | Ücret |
|---|---:|
| Otopark, başlayan saat | 50 TL |
| Dış yıkama | 200 TL |
| İç-dış yıkama | 350 TL |
| Detaylı temizlik | 600 TL |
| Cila | 150 TL |
| Jant temizliği | 75 TL |
| İki hizmet birlikte | Otopark ücretinden %20 |

Park yeri yıkama boyunca araç için ayrılmış kalır. Yıkama beklerken veya devam ederken çıkış engellenir. Ödeme başarıyla tamamlandığında işlem geçmişe eklenir, park serbest bırakılır ve ücretlendirilen yıkama aktif listeden çıkarılır. Çalışan geliri gerçekleşmiş ödemelerden hesaplanır.

Uygulama .NET 8 Windows Forms ve bellekteki `OrtakVeriler` ile çalışır. Oturum değişimi hizmet verilerini korur. Program kapatılınca veriler sona erer. Debug senaryolarındaki sahte müşteri hesapları ve işlemler ayrı başlangıç verileridir.
