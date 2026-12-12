# Nesra Tekin – Personal Portfolio Website

**Live:** https://nesratekin.com

![Home page](docs/images/home.png)

My personal portfolio website, built with **ASP.NET Core MVC (.NET 10)** using an N-tier architecture
(Entity, Data Access, Business and Web layers). All content is managed from a secure admin panel.

- **Admin panel:** about, experience, education, skills, certificates, projects, CV and SEO settings, built on ASP.NET Core Identity.
- **Contact form:** with e-mail notifications (SMTP, background queue) and spam/rate-limit protection.
- **Project detail modal:** opens on the same page, with an image gallery.
- **SEO:** sitemap.xml, robots.txt, canonical URLs, Open Graph and JSON-LD structured data.
- **Security:** CSP and HSTS headers, CSRF protection, account lockout, upload validation, no secrets in source code.
- **Tests:** 77 integration tests (xUnit + WebApplicationFactory on a throw-away SQL Server database).
- **Tech:** C#, ASP.NET Core MVC, EF Core 10, SQL Server, Serilog, Bootstrap 5, MailKit.

First built with .NET 5 during my internship, later upgraded to .NET 10.

---

## Türkçe

ASP.NET Core MVC (.NET 10 LTS) ile geliştirilmiş, admin paneli üzerinden yönetilen kişisel portfolyo sitesi.

- **Ziyaretçi sitesi (İngilizce):** tek sayfa; Hero, About, Services, Skills, Portfolio, Experience, Education,
  Certificates, Testimonials ve Contact bölümleri. İçerik girilmemiş bölümler ve bunların menü bağlantıları otomatik gizlenir.
- **Admin paneli (Türkçe):** `/Admin` adresinde. Sitedeki tüm içerik, görseller, CV, SEO ayarları,
  iletişim mesajları ve admin hesabı buradan yönetilir.

## Teknolojiler

| Katman | Teknoloji |
|---|---|
| Web | ASP.NET Core MVC (.NET 10), Razor, ViewComponent |
| Kimlik doğrulama | ASP.NET Core Identity (PBKDF2 şifre hash, hesap kilitleme) |
| Veri erişimi | Entity Framework Core 10 + SQL Server, Code-First migration |
| Loglama | Serilog (konsol + günlük dosya) |
| Testler | xUnit + WebApplicationFactory (gerçek SQL Server'da geçici veritabanı) |
| Arayüz | Bootstrap 5 "Super Folio" (site), "Corona" admin şablonu (panel) |

## Klasör yapısı

```
NesraTekin_Portfolio2/
├── EntityLayer/                  Varlıklar (About, Portfolio, Skill, SiteSetting, AppUser...)
├── DataAccessLayer/              DbContext, EF yapılandırmaları, seed verisi, repository, Migrations/
├── BussinessLayer/               Servis arayüzleri ve iş kuralları (namespace: BusinessLayer)
├── NesraTekin_Portfolio/         Web uygulaması
│   ├── Areas/Admin/              Admin paneli (controller, view, model)
│   ├── Controllers/              Site, iletişim formu, CV, robots/sitemap, hata sayfaları
│   ├── Infrastructure/           Güvenlik başlıkları, dosya yükleme, site önbelleği, admin oluşturma
│   ├── ViewComponents/           Sayfa bölümleri
│   ├── Views/                    Site görünümleri
│   ├── wwwroot/                  Statik dosyalar (Template = site, AdminTemplate = panel)
│   ├── App_Data/uploads/         Yüklenen dosyalar (çalışma anında oluşur, git'e girmez)
│   └── Logs/                     Log dosyaları (çalışma anında oluşur, git'e girmez)
├── NesraTekin_Portfolio.Tests/   Entegrasyon testleri
├── Database/Scripts/             SSMS ile çalıştırılabilir SQL scriptleri (kurulum, yedek, geri yükleme)
├── docs/                         Kurulum ve yayınlama dokümanları
└── dotnet-tools.json             dotnet-ef aracının sabitlenmiş sürümü
```

## Hızlı başlangıç (Windows)

Ayrıntılı anlatım: **[docs/LOCAL_SETUP.md](docs/LOCAL_SETUP.md)**

```powershell
# PowerShell – projeyi klonladığınız klasörde
dotnet tool restore
dotnet user-secrets set "AdminSeed:Email" "admin@ornek.com" --project NesraTekin_Portfolio
dotnet user-secrets set "AdminSeed:Password" "Guclu-Bir-Sifre-2026!" --project NesraTekin_Portfolio
dotnet run --project NesraTekin_Portfolio --launch-profile https
```

- Site: https://localhost:5001
- Admin paneli: https://localhost:5001/Admin

İlk çalıştırmada `NesraTekinPortfolioDb` veritabanı ve tablolar otomatik oluşturulur, başlangıç içeriği eklenir
ve yukarıda verdiğiniz bilgilerle admin hesabı açılır.

## Testler

```powershell
dotnet test
```

Testler SQL Server'da kendilerine ait geçici bir veritabanı oluşturur ve iş bitince siler.
Kendi veritabanınıza dokunmazlar. SQL Server adresiniz `localhost` değilse:
`$env:PORTFOLIO_TEST_SQLSERVER="(localdb)\MSSQLLocalDB"`.

## Yayınlama

Hosting seçenekleri, alan adı, SSL, veritabanı taşıma, yedekleme ve geri alma:
**[docs/DEPLOYMENT.md](docs/DEPLOYMENT.md)**

## Güvenlik notları

- Bağlantı bilgisi, admin e-postası ve şifresi kaynak kodda **yoktur**.
  Geliştirmede `dotnet user-secrets`, sunucuda ortam değişkenleri kullanılır.
- Gerçek production ayarları (`appsettings.Production.json`) `.gitignore` ile dışarıda tutulur;
  `appsettings.Production.example.json` yalnızca şablondur.
- Değişiklik listesi: [CHANGELOG.md](CHANGELOG.md)
