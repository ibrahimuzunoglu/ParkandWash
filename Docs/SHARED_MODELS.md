# Ortak modeller ve veri sahipliği

Tüm modeller `ParkAndWash.Common.Models` ad alanındadır. Kimlikler pozitif `int` değerleridir. Yeni bir kayıt için ilgili listedeki en büyük kimliği bir artırabilirsiniz. Kayıt silinebilen listelerde `Count + 1` çakışabilir. Metin alanlarının tipi `string` ve başlangıç değeri boş metindir.

| Model | Alanlar ve anlamları |
|---|---|
| `User` | `Id`, `FirstName`, `LastName`, `Username`, `Password` ve `Role: UserRole` (`Customer`, `Employee`). Yerel ders hesabı örneğidir. |
| `Vehicle` | `Id`, `UserId`, `Plate`, `Brand`, `Model`. Her müşteriye bir araç, çalışan hesabına sıfır araç. |
| `ParkingSpot` | `Id`, `IsOccupied: bool`, `VehicleId: int?`, `EntryTime: DateTime?`. Boş yerde iki nullable alan `null`; dolu yerde ikisi de dolu. |
| `WashOrder` | `Id`, `VehicleId`, `Package: WashPackage`, `HasPolish: bool`, `HasRimCleaning: bool`, `Price: decimal`, `Status: WashStatus`, `BayNumber: int?`, `CreatedAt: DateTime`. |
| `Transaction` | `Id`, `VehicleId`, `UserId`, `ParkingFee`, `WashFee`, `Discount`, `Total`, `Date: DateTime`. Dört tutar alanı `decimal`. |

`WashPackage` değerleri `Exterior`, `InteriorExterior`, `Detail` sırasındadır. `WashStatus` değerleri `Waiting`, `InProgress`, `Completed` şeklindedir. Yalnızca `InProgress` kaydında alan numarası 1 veya 2 vardır. Bir araç için ödeme öncesinde en fazla bir yıkama kaydı tutulur. Tamamlanmış kayıt ödeme beklediği sürece aktiftir.

`AppData.Users`, `Vehicles`, `WashOrders` ve `Transactions` listelerinin yanı sıra `ParkingSpots` dizisi ve `User? CurrentUser` vardır. Park 1 dizinin 0. elemanıdır. Ekranda göstermek için geçici liste veya tablo kurulabilir. Asıl kayıtlar her zaman `AppData` üzerinden okunur. Hizmet kayıtlarını sahip servis değiştirir. Ödeme, tüketilen tamamlanmış yıkama kaydını ve parkı sözleşmeye göre temizler.

`Transaction.Date` ödeme anıdır. Otopark ücreti brüttür. İndirim otoparka uygulanır. Günlük gelirde net otopark = brüt otopark − indirim. Yıkama geliri tam tutardır. Araç sayısı aynı gün içindeki benzersiz `VehicleId` sayısıdır. Saatler yerel `DateTime` ile alınır.
