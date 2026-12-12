# Yerel Kurulum Rehberi (Windows)

Bu rehber projeyi kendi bilgisayarınızda sıfırdan çalıştırmayı anlatır. Her komutun **nerede** çalıştırılacağı
belirtilmiştir:

| Kısaltma | Anlamı |
|---|---|
| **PowerShell** | Başlat menüsü → "PowerShell" (veya Windows Terminal). Komutlar proje klasöründe çalıştırılır. |
| **CMD** | Başlat menüsü → "Komut İstemi". Aynı komutlar CMD'de de çalışır; fark varsa belirtilmiştir. |
| **SSMS** | SQL Server Management Studio → sunucuya bağlan → *New Query* |
| **VS** | Visual Studio 2026 (Community ücretsizdir) |

Proje klasörü bu rehberde `C:\Users\Ness\Desktop\NesraTekin_Portfolio2` olarak geçer.
PowerShell'de bu klasöre geçmek için:

```powershell
cd C:\Users\Ness\Desktop\NesraTekin_Portfolio2
```

---

## 1. Gerekli programlar

Hepsi ücretsizdir.

| Program | Neden gerekli | İndirme |
|---|---|---|
| **.NET 10 SDK** (veya daha yenisi) | Derleme ve çalıştırma | https://dotnet.microsoft.com/download |
| **SQL Server 2019+** (Developer veya Express) **ya da LocalDB** | Veritabanı | https://www.microsoft.com/sql-server/sql-server-downloads |
| **SSMS** (isteğe bağlı) | Veritabanını görsel yönetmek, yedek almak | https://aka.ms/ssmsfullsetup |
| **Visual Studio 2026** veya **VS Code** (C# Dev Kit eklentisiyle) | Kod düzenleme | https://visualstudio.microsoft.com |
| **Git** (isteğe bağlı) | Sürüm kontrolü | https://git-scm.com |

Kurulumu kontrol edin (**PowerShell**):

```powershell
dotnet --list-sdks          # 10.x veya üstü bir satır görmelisiniz
dotnet --list-runtimes      # Microsoft.AspNetCore.App 10.x görmelisiniz
sqlcmd -S localhost -E -C -Q "SELECT @@VERSION"   # SQL Server çalışıyor mu?
```

> Bu bilgisayardaki kontrol sonucu: .NET SDK 11.0.100, ASP.NET Core 10.0.15 runtime ve SQL Server 2025
> (MSSQLSERVER, `localhost`) kurulu ve çalışır durumda.

---

## 2. Veritabanı bağlantısı

Geliştirme bağlantısı `NesraTekin_Portfolio\appsettings.Development.json` dosyasındadır:

```
Server=localhost;Database=NesraTekinPortfolioDb;Trusted_Connection=True;TrustServerCertificate=True
```

Bu bağlantı **Windows oturumunuzla** girer, şifre içermez; bu yüzden dosyada durmasında sakınca yoktur.

- SQL Server'ınız varsayılan örnek (`localhost`) değilse, örneğin `.\SQLEXPRESS` ise, bağlantıyı
  dosyayı değiştirmeden user-secrets ile ezebilirsiniz (**PowerShell**):

  ```powershell
  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=NesraTekinPortfolioDb;Trusted_Connection=True;TrustServerCertificate=True" --project NesraTekin_Portfolio
  ```

- Yalnızca LocalDB varsa: `Server=(localdb)\MSSQLLocalDB;Database=NesraTekinPortfolioDb;Trusted_Connection=True`

---

## 3. Admin hesabı bilgileri (gizli ayarlar)

Admin e-postası ve şifresi kaynak koda yazılmaz. Bunun yerine .NET'in **user-secrets** özelliği kullanılır.
Bilgiler `%APPDATA%\Microsoft\UserSecrets\` altında, yalnızca sizin kullanıcı hesabınıza ait bir dosyada saklanır.

**PowerShell** (proje klasöründe):

```powershell
dotnet user-secrets set "AdminSeed:Email" "sizin@e-posta-adresiniz.com" --project NesraTekin_Portfolio
dotnet user-secrets set "AdminSeed:Password" "En-Az-10-Karakter-Guclu-Sifre!" --project NesraTekin_Portfolio
dotnet user-secrets set "AdminSeed:FullName" "Nesra Tekin" --project NesraTekin_Portfolio

# Kontrol:
dotnet user-secrets list --project NesraTekin_Portfolio
```

**Şifre kuralları:** en az 10 karakter; büyük harf, küçük harf, rakam ve sembol içermeli.

> Admin hesabı **yalnızca veritabanında hiç kullanıcı yokken** oluşturulur. Hesap açıldıktan sonra şifreyi
> panelden (sağ üstteki profil menüsü → *Şifre Değiştir*) değiştirebilirsiniz. Değiştirdikten sonra user-secrets'taki şifrenin
> bir önemi kalmaz.

> **Bu bilgisayarda yapılan:** user-secrets'a admin e-postası, adı ve rastgele üretilmiş 18 karakterlik bir şifre
> kaydedildi ve hesap oluşturuldu. Şifreyi görmek için `dotnet user-secrets list --project NesraTekin_Portfolio`
> komutunu çalıştırın; ilk girişten sonra panelden değiştirin.

### E-posta bildirimi (yeni mesajlar → nesrartekin@icloud.com)

İletişim formundan gelen her yeni mesaj, iCloud'un SMTP sunucusu üzerinden **nesrartekin@icloud.com**
adresine e-postayla bildirilir. E-postayı yanıtladığınızda yanıt doğrudan mesajı gönderen kişiye gider.
Adres ve sunucu ayarları `appsettings.json` → `Email` bölümündedir. Tek eksik, Apple'ın verdiği
**uygulamaya özel şifre**dir. Bu şifre güvenlik nedeniyle koda yazılmaz.

1. https://account.apple.com adresinde Apple hesabınızla giriş yapın. Hesapta iki adımlı doğrulama açık olmalı.
2. **Giriş ve Güvenlik → Uygulamaya Özel Şifreler** bölümünde yeni bir şifre oluşturun (ad: `Portfolyo`).
   `xxxx-xxxx-xxxx-xxxx` biçiminde bir şifre gösterilir.
3. Şifreyi kaydedin (**PowerShell**, proje klasöründe):

   ```powershell
   dotnet user-secrets set "Email:Password" "xxxx-xxxx-xxxx-xxxx" --project NesraTekin_Portfolio
   ```

4. Uygulamayı yeniden başlatın. **Admin → Site, SEO ve CV → E-posta bildirimi → "Test e-postası gönder"**
   düğmesiyle deneyin. Test e-postası birkaç saniye içinde gelmelidir; gelmezse gereksiz klasörünü de kontrol edin.

Notlar:
- Apple hesap şifrenizi değil, **uygulamaya özel şifreyi** kullanın. Apple hesap şifresi çalışmaz.
- iCloud, gönderen adresi olarak yalnızca kendi adresinize izin verir. Bu yüzden bildirimler kendi adresinizden
  kendinize gelir; ziyaretçinin adresi **Yanıtla** alanında yer alır.
- E-posta gönderilemese bile mesaj kaybolmaz: veritabanına kaydedilir ve panelde görünür. Hata ayrıntısı
  `Logs` klasöründeki log dosyasına yazılır.
- Bildirim adresini değiştirmek için `appsettings.json` → `Email:NotificationTo`. Başka bir posta servisi
  kullanacaksanız `SmtpHost`, `SmtpPort` ve `Username` alanlarını da değiştirin.

---

## 4. Veritabanını oluşturma

Üç yoldan birini seçin. Hepsi aynı sonucu verir ve var olan veriyi silmez.

### Yol A – Otomatik (önerilen)

Uygulamayı çalıştırmanız yeterli (bkz. 5. adım). `Database:ApplyMigrationsOnStartup = true` olduğu için uygulama
açılışta veritabanını oluşturur, eksik migration'ları uygular ve başlangıç verilerini ekler.

### Yol B – dotnet-ef komutu (**PowerShell**)

```powershell
dotnet tool restore                      # projede sabitlenmiş dotnet-ef 10.0.16 aracını yükler
dotnet ef database update --project DataAccessLayer --startup-project NesraTekin_Portfolio
```

### Yol C – SQL scriptleri (**SSMS**)

`Database\Scripts\` klasöründeki dosyaları sırayla açıp çalıştırın (*Execute* / F5):

1. `01_CreateDatabase.sql` – veritabanını oluşturur
2. `02_Schema_and_SeedData.sql` – tabloları, ilişkileri, indexleri ve başlangıç verisini oluşturur.
   **Önemli:** SSMS'te üstteki veritabanı listesinden `NesraTekinPortfolioDb` seçili olmalı.

Komut satırından aynı işlem (**PowerShell** veya **CMD**):

```powershell
sqlcmd -S localhost -E -C -b -i Database\Scripts\01_CreateDatabase.sql
sqlcmd -S localhost -E -C -b -I -f 65001 -d NesraTekinPortfolioDb -i Database\Scripts\02_Schema_and_SeedData.sql
```

### Oluşan tablolar

| Tablo | İçerik |
|---|---|
| `SiteSettings` | Site başlığı, SEO açıklaması, site adresi, OG görseli, CV dosyası (tek kayıt) |
| `Features` | Ana giriş (hero) bölümü (tek kayıt) |
| `Abouts` | Hakkımda ve profil fotoğrafı (tek kayıt) |
| `Contacts` | İletişim bölümü metni (tek kayıt) |
| `Services`, `Skills`, `Experiences`, `Educations`, `Certificates`, `Testimonials` | Liste bölümleri |
| `Portfolios` + `PortfolioImages` | Projeler ve ek görselleri (1-N ilişki, proje silinince görselleri de silinir) |
| `SocialMedias` | Sosyal medya bağlantıları |
| `Messages` | İletişim formundan gelen mesajlar |
| `AspNetUsers` ve diğer `AspNet*` | Admin hesabı (Identity) |
| `__EFMigrationsHistory` | Uygulanan migration kayıtları |

> **Not:** `master` veritabanında eski projeden kalma, boş bir `About` tablosu bulunuyor. Bu projeyle ilgisi yok
> ve dokunulmadı. İsterseniz SSMS'ten kendiniz silebilirsiniz.

---

## 5. Uygulamayı çalıştırma

### PowerShell / CMD

```powershell
dotnet run --project NesraTekin_Portfolio --launch-profile https
```

Konsolda `Now listening on: https://localhost:5001` yazısını görünce tarayıcıda açın:

- Site: **https://localhost:5001**
- Admin paneli: **https://localhost:5001/Admin**

Durdurmak için konsolda **Ctrl + C**.

İlk çalıştırmada tarayıcı "bağlantı güvenli değil" uyarısı verirse, geliştirme sertifikasına bir kez güvenin
(**PowerShell**, açılan pencerede *Evet*):

```powershell
dotnet dev-certs https --trust
```

### Visual Studio

1. `NesraTekin_Portfolio.sln` dosyasını açın.
2. *Solution Explorer*'da `NesraTekin_Portfolio` projesine sağ tıklayın → *Set as Startup Project*.
3. Üstteki çalıştırma profilini **https** seçin ve **F5**'e basın.
4. Gizli ayarları VS içinden düzenlemek için: projeye sağ tık → *Manage User Secrets*.

### VS Code

Klasörü açın, *C# Dev Kit* eklentisini kurun ve **F5** → *C#* → `NesraTekin_Portfolio` seçin.

---

## 6. Admin paneline ilk giriş

1. https://localhost:5001/Admin adresine gidin; giriş sayfasına yönlendirilirsiniz.
2. 3. adımda belirlediğiniz e-posta ve şifreyle giriş yapın.
3. Önerilen ilk adımlar:
   - Sağ üstteki profil menüsü → **Şifre Değiştir**
   - **Site, SEO ve CV:** site başlığı, açıklama, paylaşım görseli, CV yükleme
   - **Hakkımda / Kişisel:** profil fotoğrafı ve metin
   - **Karşılama Alanı:** ana sayfadaki giriş bölümü
   - **Projeler**, **Yetenekler**, **İş Deneyimleri**, **Eğitim**, **Sertifikalar**, **Hizmetler**, **Referanslar**

**Güvenlik davranışları:**

| Durum | Sonuç |
|---|---|
| 5 hatalı giriş | Hesap 15 dakika kilitlenir |
| Aynı IP'den 5 dakikada 10'dan fazla giriş isteği | Geçici olarak engellenir (HTTP 429) |
| İletişim formu | IP başına 10 dakikada 5 mesaj |

### Şifremi unuttum

**PowerShell:**

```powershell
dotnet user-secrets set "AdminSeed:Password" "Yeni-Guclu-Sifre-2026!" --project NesraTekin_Portfolio
dotnet user-secrets set "AdminSeed:ResetPassword" "true" --project NesraTekin_Portfolio
dotnet run --project NesraTekin_Portfolio --launch-profile https
# Giriş yaptıktan sonra sıfırlama ayarını mutlaka kaldırın:
dotnet user-secrets remove "AdminSeed:ResetPassword" --project NesraTekin_Portfolio
```

---

## 7. Derleme ve test

**PowerShell:**

```powershell
dotnet build                     # tüm çözümü derler (beklenen: 0 uyarı, 0 hata)
dotnet test                      # entegrasyon testleri (SQL Server çalışıyor olmalı)
```

Testler `NesraTekinPortfolioDb_Test_xxxx` adlı geçici veritabanları oluşturur ve bitince siler. Kendi
veritabanınıza ve admin hesabınıza dokunmaz.

---

## 8. Yüklenen dosyalar ve loglar

| Klasör | İçerik |
|---|---|
| `NesraTekin_Portfolio\App_Data\uploads\` | Panelden yüklenen görseller ve CV (`/uploads/...` adresinden sunulur) |
| `NesraTekin_Portfolio\Logs\` | Günlük log dosyaları (30 gün saklanır) |

Her iki klasör de git'e eklenmez. Yedek alırken veritabanıyla birlikte `App_Data\uploads` klasörünü de kopyalayın.

---

## 9. Migration (veritabanı şeması değişikliği)

Bir entity'ye alan eklediğinizde (**PowerShell**):

```powershell
dotnet ef migrations add AlanAdiEklendi --project DataAccessLayer --startup-project NesraTekin_Portfolio --output-dir Migrations
dotnet ef database update --project DataAccessLayer --startup-project NesraTekin_Portfolio

# SSMS / sunucu için güncel idempotent SQL scripti üretmek:
dotnet ef migrations script --idempotent --project DataAccessLayer --startup-project NesraTekin_Portfolio --output Database\Scripts\02_Schema_and_SeedData.sql
```

Script yeniden üretilirse, dosyanın başına `SET QUOTED_IDENTIFIER ON;` ve `GO` satırlarını ekleyin. Filtreli
indexler bu ayarı gerektirir; mevcut dosyada eklidir.

Visual Studio'da aynı işlemler **Package Manager Console** (*Tools → NuGet Package Manager → Package Manager
Console*) ile de yapılabilir. *Default project* olarak `DataAccessLayer` seçin:

```powershell
Add-Migration AlanAdiEklendi -StartupProject NesraTekin_Portfolio -OutputDir Migrations
Update-Database -StartupProject NesraTekin_Portfolio
```

---

## 10. Sık karşılaşılan sorunlar

| Belirti | Çözüm |
|---|---|
| `'ConnectionStrings:DefaultConnection' bulunamadı` hatası | `appsettings.Development.json` dosyasının yerinde olduğundan ve ortamın Development olduğundan emin olun (`--launch-profile https`). |
| `A network-related or instance-specific error` | SQL Server servisi kapalı olabilir: **PowerShell (Yönetici)** → `Start-Service MSSQLSERVER`. Express kullanıyorsanız sunucu adı `.\SQLEXPRESS` olur. |
| `Login failed for user` | Windows kullanıcınızın SQL Server'da yetkisi yok. SSMS → *Security → Logins* bölümünden ekleyin veya LocalDB kullanın. |
| Konsolda "Henüz admin hesabı yok" uyarısı | 3. adımı yapın ve uygulamayı yeniden başlatın. |
| Giriş sayfasında "Çok fazla istek" | 5 dakika bekleyin (rate limit). |
| Port 5001 kullanımda | `NesraTekin_Portfolio\Properties\launchSettings.json` içindeki portları değiştirin. |
