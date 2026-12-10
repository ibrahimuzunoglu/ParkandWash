# GitHub başlangıç rehberi

Hedef private depo `https://github.com/ibrahimuzunoglu/park-and-wash`. GitHub'da adres ve erişim doğrulandıktan sonra aşağıdaki klon komutlarını kullanın. Yerelde proje kökünden `git branch --list` ile branch'leri görebilirsiniz.

## Hesap, Git ve davet

1. [Git for Windows](https://git-scm.com/install/windows) sayfasından Git'i yükleyin. Varsayılan ayarlarla ilerleyin ve Git Bash veya PowerShell'i yeniden açın. `git --version` ile kontrol edin.
2. GitHub hesabınız yoksa [github.com](https://github.com/) üzerinden hesap açıp e-postanızı doğrulayın. Kullanıcı adınızı depo sahibine verin.
3. Depo sahibi **Settings → Collaborators → Add people** yoluyla Emre, Devrim ve Ömer'in kullanıcı adlarını ekler. Daveti aldığınızda tarayıcıda doğru hesapla oturum açıp daveti kabul edin. [GitHub davet adımları](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/repository-access-and-collaboration/inviting-collaborators-to-a-personal-repository)
4. İlk commit'ten önce Git kimliğinizi kendi ad ve GitHub e-postanızla ayarlayın. GitHub hesabınızın **Settings → Emails** bölümünden isterseniz noreply adresinizi bulun.

```powershell
git config --global user.name "Ad Soyad"
git config --global user.email "GITHUB_EPOSTANIZ"
git clone https://github.com/ibrahimuzunoglu/park-and-wash.git
cd park-and-wash
git branch -a
```

Klon sırasında tarayıcıda GitHub kimlik doğrulaması istenebilir. Visual Studio'da alternatif olarak **Git → Clone Repository** üzerinden adresi yapıştırıp bir yerel klasör seçin. GitHub hesabınızı ekleyin ve **Clone** düğmesine basın.

## Kendi branch'inize geçin

İlk geçişte `git switch` aynı adlı tek bir uzak branch bulduğunda yerel takip branch'ini oluşturur. Tekrar açtığınızda aynı komutla geçebilirsiniz.

| Kişi | Komut |
|---|---|
| İbrahim | `git switch feature/payment` |
| Emre | `git switch feature/parking` |
| Devrim | `git switch feature/wash` |
| Ömer | `git switch feature/users` |

Visual Studio'da **Git → Manage Branches** içinde `remotes/origin` dalını açın ve kendi branch'inize sağ tıklayıp **Checkout** seçin. Ardından **File → Open → Project/Solution** ile `ParkAndWash.sln` dosyasını açın. [Designer ve F5 adımları](VISUAL_STUDIO_GUIDE.md)

## Commit ve push

1. Kendi modülünüzde tek bir görevi yapın, derleyip test edin.
2. `git status` dosyaları, `git diff` kaydedilmemiş değişiklikleri gösterir. `git add` komutuna yalnızca kendi klasörünüzü veya görevin dosyalarını yazın.
3. Aşağıdaki örnek Emre içindir. Kendi klasörünüzü yazın.

```powershell
git branch --show-current
git status --short
git diff
git add ParkAndWash/Parking
git diff --cached
git commit -m "Boş park yeri seçimini doğrula"
git push
```

Visual Studio'da **Git → Git Changes** ile diff'i inceleyin. Kendi dosyalarınızı **Stage (+)** ile seçin. Mesajı yazın ve **Commit Staged** ardından **Push** seçin. `git status` ile branch ve çalışma ağacı durumunu kontrol edin.

## Pull Request ve develop güncellemeleri

GitHub'da **Pull requests → New pull request** açın. **base: develop**, **compare: kendi feature branch'iniz** olmalı. **Files changed** sekmesini kontrol edip şablonu doldurun. Visual Studio sürümünüzde PR eylemi görünüyorsa **Git → GitHub → New Pull Request** yolunu kullanabilir, görünmüyorsa tarayıcıdan açabilirsiniz.

Kendi branch'inizde temiz çalışma ağacıyla aşağıdaki komutları çalıştırın.

```powershell
git status
git fetch origin
git merge origin/develop
git push
```

Visual Studio'da **Git → Fetch**, sonra **Manage Branches** altında `origin/develop` üzerine sağ tıklayıp **Merge into Current Branch** kullanın. Önce aktif branch'inizin kendi feature branch'iniz olduğunu doğrulayın.

Çakışma oluşursa `git status` ile dosyayı bulun. Visual Studio **Git Changes → Unmerged Changes** içinde birleştirme düzenleyicisini açın. Kendi kodunuzdaki iki değişikliği anlamına göre birleştirin, çakışma işaretlerini temizleyin, derleyin, dosyayı **Stage** edin ve merge commit'ini oluşturun. Kendi modülünüzün dışındaki çakışmayı ekipçe çözün. İşleme daha sonra devam edecekseniz temiz çalışma ağacıyla başlattığınız birleştirmeden `git merge --abort` ile çıkabilirsiniz.

## Depo sahibi için ilk yayın ve koruma

GitHub CLI ile önce `gh auth status` ve `gh api user --jq .login` çalıştırın. Gerekirse `gh auth login --hostname github.com --git-protocol https --web` başlatıp tarayıcıda yetkilendirin. `gh repo view ibrahimuzunoglu/park-and-wash --json name,visibility,defaultBranchRef` sonucuna bakın. Bağlantı veya yetki hatası depo yok anlamına gelmez. Mevcut depo varsa branch'leri ve geçmişi karşılaştırmadan yazmayın. Depo adı boş ve hesap doğruysa proje kökünde:

```sh
gh auth setup-git
gh repo create ibrahimuzunoglu/park-and-wash --private --source=. --remote=origin
git push -u origin develop main feature/payment feature/parking feature/wash feature/users
gh repo edit ibrahimuzunoglu/park-and-wash --default-branch develop
git ls-remote --heads origin
```

GitHub **Settings → Branches** veya **Rules → Rulesets** üzerinden `main` ve `develop` için PR zorunluluğu oluşturun. En az bir ekip incelemesi, yöneticiler dahil uygulama ve force push/silme engeli seçin. **Actions** altında ilk Windows işi görünür olduktan sonra **Windows WinForms build** kontrolünü zorunlu kılın. Private kişisel depoda koruma kullanılabilirliği hesabın planına bağlıdır. Ayar yoksa ekip feature branch'ine push edip PR üzerinden çalışır, teknik engel bulunmadığını bilerek doğrudan push yapmaz. [GitHub branch koruması](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches)
