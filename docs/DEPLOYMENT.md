# Yayınlama (Deployment) Rehberi

Bu rehber siteyi internete açmayı anlatır: hosting seçimi, alan adı, SSL, veritabanı, ilk yükleme, güncelleme,
yedekleme ve geri alma.

> Hiçbir ücretli servis projeye eklenmedi. Aşağıdaki hosting ve alan adı seçenekleri yalnızca bilgi amaçlıdır;
> seçim ve satın alma size aittir. Fiyatlar firmaya ve döneme göre değişir; satın almadan önce güncel fiyatı
> kontrol edin.

---

## 1. Uygulamanın sunucudan beklentileri

| Gereksinim | Ayrıntı |
|---|---|
| Çalışma ortamı | **ASP.NET Core 10 Runtime** (Windows'ta "Hosting Bundle"). Sunucuda yoksa self-contained yayın yapılabilir (bkz. 5.2). |
| Veritabanı | **Microsoft SQL Server** 2016 veya üstü (Express yeterli; site küçük, 10 GB sınırı fazlasıyla yeter) |
| Disk | Uygulama yaklaşık 41 MB + yüklenen görseller/CV |
| Yazma izni | `App_Data\uploads\` (yüklemeler) ve `Logs\` (loglar) klasörleri |
| HTTPS | Zorunlu. Admin çerezleri yalnızca HTTPS üzerinden gönderilir. |

---

## 2. Hosting seçenekleri

| Seçenek | Artı | Eksi | Kimin için |
|---|---|---|---|
| **A) Windows paylaşımlı hosting (Plesk)** – ASP.NET Core + MSSQL destekli | En düşük maliyet. Panelden tek tıkla SSL (Let's Encrypt) ve MSSQL veritabanı. Sunucu bakımı firmada. | .NET 10 desteği firmaya bağlı (satın almadan sorun). Kaynaklar paylaşımlı. | **Önerilen.** Kişisel portfolyo için yeterli. |
| **B) Windows VPS** (IIS + SQL Server Express) | Tam kontrol. Hosting Bundle'ı kendiniz kurarsınız. | Windows lisansı nedeniyle Linux VPS'ten pahalı. Güncelleme ve güvenlik sizde. | Birden fazla site barındıracaksanız |
| **C) Linux VPS** (Ubuntu + Nginx + .NET 10) | Ucuz ve güçlü. | SQL Server for Linux en az **2 GB RAM** ister. Linux bilgisi gerekir. | Sunucu yönetmeyi seviyorsanız |
| **D) Bulut PaaS** (Azure App Service + Azure SQL vb.) | Ölçeklenebilir, yönetimi kolay. | Ücretsiz katmanların özel alan adı/SSL ve uyku kısıtları var. Uzun vadede daha pahalı. | Kurumsal ihtiyaçlar |

**Önerim:** Düşük maliyet ve az bakım için **A) Windows + Plesk + MSSQL** paylaşımlı hosting. Satın almadan önce
firmaya şunu sorun:

> "ASP.NET Core **10** destekleniyor mu? MSSQL veritabanı pakete dahil mi? Uzaktan SSMS bağlantısına izin
> veriliyor mu? Let's Encrypt SSL ücretsiz mi?"

---

## 3. Alan adı ve DNS

1. Alan adını bir kayıt firmasından alın (ör. `nesratekin.com`).
2. Hosting firması size bir **IP adresi** veya **nameserver** (ns1/ns2) bilgisi verir.
   - **Nameserver yöntemi (kolay):** Alan adı panelinde nameserver'ları hosting firmasınınkiyle değiştirin.
     DNS kayıtları hosting panelinden yönetilir.
   - **DNS kaydı yöntemi:** Alan adı panelinde şu kayıtları ekleyin:

     | Tür | Ad | Değer |
     |---|---|---|
     | `A` | `@` | Sunucu IP adresi |
     | `CNAME` | `www` | `nesratekin.com` |

3. DNS'in yayılması birkaç dakika ile 48 saat arası sürebilir. Kontrol (**PowerShell**):
   `Resolve-DnsName nesratekin.com`

---

## 4. SSL (HTTPS)

| Ortam | Yöntem |
|---|---|
| Plesk | *Websites & Domains → SSL/TLS Certificates → Let's Encrypt* (alan adı ve `www` birlikte), ardından *Redirect from HTTP to HTTPS* açın. |
| Windows VPS / IIS | Ücretsiz **win-acme** aracı (https://www.win-acme.com) IIS sitesi için Let's Encrypt sertifikası alır ve otomatik yeniler. |
| Linux VPS | `sudo apt install certbot python3-certbot-nginx` → `sudo certbot --nginx -d nesratekin.com -d www.nesratekin.com` |

Uygulama zaten HTTP isteklerini HTTPS'e yönlendirir ve Production'da HSTS başlığı (365 gün) gönderir.

---

## 5. Uygulamayı yayına hazırlama (yerel bilgisayarda)

### 5.1 Standart yayın paketi (sunucuda .NET 10 kurulu ise)

**PowerShell** (proje klasöründe):

```powershell
dotnet publish NesraTekin_Portfolio\NesraTekin_Portfolio.csproj -c Release -r win-x64 --self-contained false -o .\publish
```

- Linux sunucu için `-r win-x64` yerine `-r linux-x64` yazın.
- Çıktı `.\publish` klasörüne yazılır (yaklaşık 41 MB). Bu klasör `.gitignore` kapsamındadır.
- Pakete **girmeyenler:** `appsettings.Development.json`, örnek ayar dosyası, şablon demo sayfaları,
  kullanılmayan şablon eklentileri, `.map` dosyaları, `App_Data`, `Logs`.

### 5.2 Self-contained yayın (sunucuda .NET 10 yoksa)

```powershell
dotnet publish NesraTekin_Portfolio\NesraTekin_Portfolio.csproj -c Release -r win-x64 --self-contained true -o .\publish
```

.NET çalışma ortamı pakete dahil edilir; paket büyür (yaklaşık 100 MB veya üstü) ama sunucuda kurulum gerekmez.

### 5.3 Visual Studio ile

Projeye sağ tık → **Publish** → *Folder* (veya hosting firmasının verdiği *Web Deploy* profili).
*Configuration: Release*, *Target Runtime: win-x64*.

> **Web Deploy kullanıyorsanız:** *File Publish Options* altında **"Remove additional files at destination"**
> seçeneğini **KAPALI** tutun ve **"Exclude files from the App_Data folder"** seçeneğini **AÇIN**. Aksi hâlde
> sunucudaki yüklenen görseller, CV ve gizli ayar dosyası silinir.

---

## 6. Gizli ayarlar (Production)

Kaynak kodda hiçbir parola yoktur. Sunucuda şu ayarları tanımlamanız gerekir:

| Ayar | Ortam değişkeni adı | Örnek |
|---|---|---|
| Veritabanı bağlantısı | `ConnectionStrings__DefaultConnection` | `Server=SUNUCU;Database=DB_ADI;User Id=KULLANICI;Password=...;Encrypt=True;TrustServerCertificate=True` |
| İlk admin e-postası | `AdminSeed__Email` | `admin@nesratekin.com` |
| İlk admin şifresi | `AdminSeed__Password` | (en az 10 karakter; büyük/küçük harf, rakam, sembol) |
| E-posta bildirimi şifresi (iCloud uygulamaya özel şifre) | `Email__Password` | `xxxx-xxxx-xxxx-xxxx` (bkz. LOCAL_SETUP.md → "E-posta bildirimi") |
| İzin verilen alan adları | `AllowedHosts` | `nesratekin.com;www.nesratekin.com` |
| Ortam | `ASPNETCORE_ENVIRONMENT` | `Production` (projedeki `web.config` bunu zaten ayarlar) |
| Reverse proxy arkasında mı? | `ReverseProxy__Enabled` | `true` (yalnızca Nginx/Cloudflare gibi bir proxy HTTPS'i sonlandırıyorsa) |

Bu ayarları tanımlamanın iki yolu var. Ortamınıza uyanı seçin.

**Yol 1 – Sunucuda `appsettings.Production.json` dosyası (paylaşımlı hosting için en pratik):**
Hosting panelinin dosya yöneticisiyle, uygulama klasörüne (`NesraTekin_Portfolio.dll` ile aynı yer)
`appsettings.Production.json` adlı bir dosya oluşturun. İçeriği için projedeki
`NesraTekin_Portfolio\appsettings.Production.example.json` şablonunu kullanın.

- Bu dosya yayın paketinde yoktur. Bu yüzden güncellemelerde üzerine yazılmaz (5.3'teki uyarıya dikkat edin).
- Kök klasördeki dosyalar web üzerinden sunulmaz; yalnızca `wwwroot` sunulur.
- Dosyayı **asla** git'e eklemeyin (`.gitignore` bunu zaten engeller).

**Yol 2 – Ortam değişkenleri:**

- **IIS (VPS):** *IIS Manager → site → Configuration Editor → system.webServer/aspNetCore → environmentVariables*.
  Yönetici olarak yaptığınızda ayarlar sunucu yapılandırmasında saklanır, yayın klasörüne yazılmaz.
- **Linux (systemd):** servis dosyasında `Environment=` satırları (bkz. 8.3).

**İlk girişten sonra** admin panelinden şifrenizi değiştirin ve `AdminSeed__Password` ayarını silin. Hesap
oluşturulduktan sonra bu ayar kullanılmaz.

---

## 7. Production veritabanı

### 7.1 Veritabanını oluşturma

- **Paylaşımlı hosting:** Panelden *Databases → Add Database* (MSSQL). Panel veritabanı adı, kullanıcı adı ve
  şifre verir. Bunlarla bağlantı cümlesini oluşturun.
- **Kendi sunucunuz:** SSMS'te `Database\Scripts\01_CreateDatabase.sql`, ardından uygulamaya özel kısıtlı
  kullanıcı için `Database\Scripts\03_CreateAppLogin_Production.sql`. Şifreyi çalıştırmadan önce
  scriptte değiştirin. **sa** kullanıcısıyla bağlanmayın.

### 7.2 Tabloları oluşturma

İki yol var:

1. **Otomatik:** `Database:ApplyMigrationsOnStartup` varsayılan olarak `true`'dur. Uygulama ilk açılışta
   tabloları kendisi oluşturur. Kullanıcının tablo oluşturma yetkisi (`db_ddladmin` veya `db_owner`) olmalıdır.
2. **Elle:** SSMS ile sunucuya bağlanın, veritabanını seçin ve `Database\Scripts\02_Schema_and_SeedData.sql`
   dosyasını çalıştırın. Script idempotenttir; tekrar çalıştırmak zarar vermez. Sonra isterseniz
   `Database__ApplyMigrationsOnStartup=false` yapıp kullanıcının yetkisini `db_datareader` + `db_datawriter`
   ile sınırlayabilirsiniz.

### 7.3 Yerel verileri sunucuya taşıma

Yerelde panelden içerik girdiyseniz:

| Yöntem | Ne zaman |
|---|---|
| **Yedekten geri yükleme** | Kendi sunucunuz veya panelin `.bak` yükleme özelliği varsa: yerelde `Database\Scripts\04_Backup.sql`, sunucuda geri yükleme. |
| **SSMS → Generate Scripts** | `.bak` yüklenemiyorsa: yerel veritabanına sağ tık → *Tasks → Generate Scripts* → tüm tablolar → *Advanced → Types of data to script: Schema and data* → oluşan `.sql` dosyasını sunucudaki **boş** veritabanında çalıştırın. |
| **İçeriği panelden yeniden girme** | İçerik azsa en temiz yol. |
| **Uygulama içi tek seferlik aktarım** | Uzak SQL bağlantısı kapalı paylaşımlı hostinglerde (ör. Plesk, 1433 portu dışarı kapalı). Aşağıya bakın. |

**Uygulama içi tek seferlik aktarım:**

1. Yerelde dosyayı üretin (**PowerShell**, proje klasöründe):
   `powershell -ExecutionPolicy Bypass -File Database\Scripts\06_Export-ContentImport.ps1 -OutFile .\content-import.sql`
   İçerik tabloları aktarılır; kimlik tabloları, mesajlar ve migration geçmişi aktarılmaz. Tablo adlarında şema
   yazılmaz, çünkü Plesk tabloları `dbo` yerine veritabanı kullanıcısının şemasında oluşturabilir.
2. Sunucuda `App_Data\import\content-import.sql` olarak yükleyin. Yol `DataImport:Path` ayarıyla değiştirilebilir.
3. Uygulamayı yeniden başlatın (ör. `web.config` dosyasını açıp kaydedin).
4. Uygulama dosyayı açılışta **tek transaction** içinde çalıştırır:
   - Başarılı olursa dosyanın adına `.done-<zaman>` eklenir.
   - Hata olursa hiçbir değişiklik kalmaz ve dosyanın adına `.failed-<zaman>` eklenir; hata `Logs\` altındaki
     loga yazılır.
5. İşlem bitince bu dosyaları sunucudan silin.

**Yüklenen dosyaları da taşıyın:** yerel `NesraTekin_Portfolio\App_Data\uploads\` klasörünün içeriğini sunucuda
uygulama klasöründeki `App_Data\uploads\` altına kopyalayın. Veritabanındaki görsel yolları bu dosyalara işaret eder.

---

## 8. Sunucuya kurulum

### 8.1 Paylaşımlı hosting (Plesk)

1. Panelde *Hosting Settings*: **.NET Core / ASP.NET Core** desteğini açın. Kök dizin genellikle `httpdocs`'tur.
2. `publish` klasörünün **içeriğini** FTP (ör. FileZilla) veya panel dosya yöneticisiyle `httpdocs` içine yükleyin.
3. 6. bölümdeki `appsettings.Production.json` dosyasını oluşturun.
4. *Permissions*: uygulama havuzu kullanıcısına `App_Data` ve `Logs` klasörleri için **yazma** izni verin.
   Klasörler yoksa oluşturun.
5. SSL'i etkinleştirin (4. bölüm).
6. Siteyi açın, sonra `https://alanadiniz.com/health` adresinin `Healthy` döndüğünü kontrol edin.

### 8.2 Windows VPS (IIS)

**PowerShell (Yönetici)** – sunucuda:

```powershell
# 1) IIS'i kur
Install-WindowsFeature Web-Server -IncludeManagementTools
# 2) "ASP.NET Core 10 Hosting Bundle"ı indirip kur: https://dotnet.microsoft.com/download/dotnet/10.0
#    Kurulumdan sonra:
net stop was /y; net start w3svc
# 3) Site klasörü ve izinler
New-Item -ItemType Directory -Force C:\inetpub\nesratekin, C:\inetpub\nesratekin\App_Data, C:\inetpub\nesratekin\Logs
```

IIS Manager'da:

1. *Application Pools → Add*: ad `nesratekin`, **.NET CLR version: No Managed Code**.
2. *Sites → Add Website*: fiziksel yol `C:\inetpub\nesratekin`, uygulama havuzu `nesratekin`,
   bağlama `https` + alan adı (sertifika için win-acme).
3. İzinler (**PowerShell (Yönetici)**):

   ```powershell
   icacls C:\inetpub\nesratekin\App_Data /grant "IIS AppPool\nesratekin:(OI)(CI)M"
   icacls C:\inetpub\nesratekin\Logs /grant "IIS AppPool\nesratekin:(OI)(CI)M"
   ```

4. `publish` içeriğini `C:\inetpub\nesratekin` klasörüne kopyalayın ve 6. bölümdeki ayarları yapın.

SQL Server Express aynı makinedeyse bağlantıda `Server=.\SQLEXPRESS` kullanın.
Windows Authentication için `03_CreateAppLogin_Production.sql` yerine
`CREATE LOGIN [IIS APPPOOL\nesratekin] FROM WINDOWS` yaklaşımını tercih edebilirsiniz; böylece bağlantıda
şifre bulunmaz.

### 8.3 Linux VPS (Nginx + systemd) – kısa özet

```bash
# Ubuntu – sunucuda
sudo apt update && sudo apt install -y aspnetcore-runtime-10.0 nginx
sudo mkdir -p /var/www/nesratekin && sudo chown www-data:www-data /var/www/nesratekin
# publish (linux-x64) içeriğini /var/www/nesratekin klasörüne kopyalayın (scp / rsync)
```

`/etc/systemd/system/nesratekin.service`:

```ini
[Unit]
Description=Nesra Tekin Portfolio
After=network.target

[Service]
WorkingDirectory=/var/www/nesratekin
ExecStart=/usr/bin/dotnet /var/www/nesratekin/NesraTekin_Portfolio.dll
Restart=always
RestartSec=10
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://127.0.0.1:5000
Environment=ReverseProxy__Enabled=true
EnvironmentFile=/etc/nesratekin.env

[Install]
WantedBy=multi-user.target
```

Gizli değerleri `/etc/nesratekin.env` dosyasına yazın (`sudo chmod 600 /etc/nesratekin.env`):

```
ConnectionStrings__DefaultConnection=Server=...;Database=...;User Id=...;Password=...;Encrypt=True;TrustServerCertificate=True
AdminSeed__Email=admin@nesratekin.com
AdminSeed__Password=...
AllowedHosts=nesratekin.com;www.nesratekin.com
```

Nginx sitesi (`/etc/nginx/sites-available/nesratekin`):

```nginx
server {
    listen 80;
    server_name nesratekin.com www.nesratekin.com;
    client_max_body_size 12m;
    location / {
        proxy_pass         http://127.0.0.1:5000;
        proxy_http_version 1.1;
        proxy_set_header   Host $host;
        proxy_set_header   X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header   X-Forwarded-Proto $scheme;
    }
}
```

```bash
sudo ln -s /etc/nginx/sites-available/nesratekin /etc/nginx/sites-enabled/
sudo nginx -t && sudo systemctl reload nginx
sudo systemctl enable --now nesratekin
sudo certbot --nginx -d nesratekin.com -d www.nesratekin.com
```

> `ReverseProxy__Enabled=true` iken uygulama `X-Forwarded-*` başlıklarına güvenir. Bu yüzden uygulama portu
> yalnızca `127.0.0.1` üzerinde dinlemeli ve dışarıya açık olmamalıdır (yukarıdaki ayar böyledir).

---

## 9. Alan adı alındıktan sonra değiştirilecek yerler

Alan adı koda **sabit yazılmamıştır**. Satın aldıktan sonra yalnızca şunları güncelleyin:

| # | Nerede | Ne yapılacak |
|---|---|---|
| 1 | **Admin → Site, SEO ve CV → Site adresi (canonical URL)** | `https://www.alanadiniz.com` yazın. Canonical, Open Graph, sitemap.xml, robots.txt ve JSON-LD bu değeri kullanır. Boş bırakılırsa isteğin geldiği adres kullanılır. |
| 2 | `AllowedHosts` ayarı (6. bölüm) | `alanadiniz.com;www.alanadiniz.com` |
| 3 | **Admin → Site, SEO ve CV → Google Search Console doğrulama kodu** | Google Search Console'un verdiği `google-site-verification` değeri |
| 4 | Google Search Console | Siteyi ekleyin ve `https://www.alanadiniz.com/sitemap.xml` gönderin |
| 5 | Admin → Hakkımda / İletişim Bilgileri | Alan adlı e-posta adresi aldıysanız güncelleyin |
| 6 | `ReverseProxy__Enabled` | Yalnızca Nginx veya Cloudflare gibi bir proxy arkasındaysanız `true` |

`www` ile `www`'suz adreslerden birini ana adres seçin. Diğerini hosting panelinden veya DNS sağlayıcısından
ana adrese **301** ile yönlendirin.

---

## 10. Yayın öncesi kontrol listesi

- [ ] `https://alanadiniz.com` açılıyor; HTTP adresi HTTPS'e yönleniyor
- [ ] `https://alanadiniz.com/health` → `Healthy`
- [ ] Admin girişi çalışıyor ve **şifre değiştirildi**
- [ ] `AdminSeed__Password` ayarı sunucudan silindi
- [ ] Panelden test görseli yüklendi ve sitede göründü (yazma izni doğru)
- [ ] CV yüklendi; `/cv` indiriliyor
- [ ] İletişim formundan test mesajı gönderildi, panelde görüldü ve bildirim e-postası geldi
      (bazı paylaşımlı hostingler dışarıya SMTP bağlantısını engeller; gelmezse firmaya 587 portunu sorun)
- [ ] Site adresi (9. bölüm) girildi; `view-source` ile `canonical` etiketi doğru
- [ ] `https://alanadiniz.com/robots.txt` ve `/sitemap.xml` doğru adresi gösteriyor
- [ ] https://securityheaders.com ve https://www.ssllabs.com/ssltest ile kontrol edildi
- [ ] İlk yedek alındı (11. bölüm)

---

## 11. Yedekleme

Yedeklenmesi gereken **iki** şey vardır:

1. **Veritabanı**
   - Paylaşımlı hosting: panelin *Backup Manager* özelliğiyle otomatik günlük/haftalık yedek ayarlayın.
   - Kendi sunucunuz: `Database\Scripts\04_Backup.sql` (SSMS). Otomatik çalıştırmak için Windows
     **Görev Zamanlayıcı**'da (*Task Scheduler*) şu komutu günlük çalıştırın:
     `sqlcmd -S .\SQLEXPRESS -E -C -i C:\Scripts\04_Backup.sql`
     (SQL Express'te SQL Agent bulunmadığı için Görev Zamanlayıcı kullanılır.)
2. **Yüklenen dosyalar:** `App_Data\uploads\` klasörü (görseller ve CV). Panel yedeği bunu genellikle kapsar.
   Kendi sunucunuzda bu klasörü düzenli olarak başka bir diske veya buluta kopyalayın.

**Öneri:** En az son 7 günlük yedeği saklayın. Ayda bir yedeği yerel bilgisayarınıza indirin.
Geri yükleme için `Database\Scripts\05_Restore.sql` dosyasını kullanın; önce mutlaka güncel bir yedek alın.

---

## 12. Güncelleme

1. Yerelde değişikliği yapın, `dotnet build` ve `dotnet test` ile doğrulayın.
2. **Güncellemeden önce** sunucuda veritabanı yedeği alın ve çalışan sürümün klasörünü (veya
   `publish` zip'ini) saklayın.
3. Yeni `publish` paketini oluşturun (5. bölüm).
4. Sunucuda uygulama klasörüne `app_offline.htm` dosyası koyun. IIS/Plesk uygulamayı durdurur ve
   ziyaretçilere bu sayfayı gösterir.
5. Dosyaları kopyalayın. `App_Data`, `Logs` ve `appsettings.Production.json` dosyalarına dokunmayın.
6. `app_offline.htm` dosyasını silin. Yeni migration varsa uygulama açılışta onu kendisi uygular.
7. `/health` ve ana sayfayı kontrol edin.

## 13. Geri alma (rollback)

| Durum | Yapılacak |
|---|---|
| Yeni sürüm hata veriyor, veritabanı değişmedi | Saklanan önceki sürüm dosyalarını geri kopyalayın (`app_offline.htm` ile). |
| Yeni sürüm migration da uyguladı | Önce önceki sürüm dosyalarını geri yükleyin. Sonra güncelleme öncesi alınan veritabanı yedeğini geri yükleyin (`05_Restore.sql`). Alternatif olarak yerelde `dotnet ef migrations script YeniMigration OncekiMigration` ile geri alma scripti üretip sunucuda çalıştırın. |

## 14. Loglar ve izleme

- Uygulama logları: sunucuda `Logs\log-YYYYMMDD.txt` (günlük dosya, 30 gün saklanır, dosya başına 10 MB).
- **Uygulama hiç açılmıyorsa (HTTP 500.30 vb.):** `web.config` içinde geçici olarak
  `stdoutLogEnabled="true"` yapın, `logs` klasörü oluşturun ve siteyi açıp `logs\stdout_*.log` dosyasına bakın.
  Sorunu çözünce tekrar `false` yapın.
- Ücretsiz izleme: UptimeRobot gibi bir servisle `https://alanadiniz.com/health` adresini 5 dakikada bir
  kontrol ettirip site kapanınca e-posta alabilirsiniz (isteğe bağlı, harici servis).
