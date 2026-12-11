# Visual Studio başlangıç rehberi

1. Windows'ta [Visual Studio](https://visualstudio.microsoft.com/downloads/) yükleyicisini açın. **.NET desktop development** iş yükünü seçin. .NET 8 SDK desteğini doğrulayın. Visual Studio 2022 için minimum sürüm 17.8.
2. **File → Open → Project/Solution** ile deponun kökündeki `ParkAndWash.sln` dosyasını açın. **View → Solution Explorer** menüsü proje ağacını gösterir.
3. Proje içinde kendi klasörünüzü genişletin. Formun `.cs` dosyasına sağ tıklayıp **View Designer** seçin veya Shift+F7 kullanın. F7 kod görünümünü açar.
4. **View → Toolbox** bölümünden bir kontrolü sürükleyin. F4 ile **Properties** açılır. `(Name)` kod adıdır, `Text` ekranda görünür. Yıldırım simgesinden olayları görüntüleyin. Mevcut `Click`, `Load` veya `SelectedIndexChanged` bağlantısına çift tıklayarak koduna gidin. Olayın nasıl çalıştığını formun ana C# dosyasında inceleyin.
5. **Debug** ve **Park & Wash - Geliştirici menüsü (Debug)** profilini seçin, F5'e basın. Ctrl+Shift+B derler. Hataların dosya ve satırları **View → Error List** bölümünde görünür.
6. Normal giriş için **Park & Wash - Normal giriş** profilini seçin. Release çalıştırması normal açılır. Windows terminalinde Debug menüsü için `dotnet run --project ParkAndWash --no-launch-profile -- --dev` kullanılabilir.

Designer, uygulama çalışmadan formu açabilmek için kurucudaki `InitializeComponent()` çağrısını kullanır. Uygulama verisini `Load`, `Click` veya yenileme metodundan okuyun. `.Designer.cs` ve `.resx` değişikliklerini Visual Studio'nun kaydetmesine izin verin. Windows SDK hedefleme paketleri macOS'ta derlemeye yardım eder. Designer ve pencere testleri için Windows kullanın.
