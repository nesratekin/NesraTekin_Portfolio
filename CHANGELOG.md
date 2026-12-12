# Değişiklik Listesi

## 2.3.0 – 2026-12-12
- **Tek seferlik içerik aktarımı:** uygulama açılışta `App_Data/import/content-import.sql` dosyasını varsa tek
  transaction içinde çalıştırır, sonra dosyayı `.done-*` (hata olursa `.failed-*`) olarak işaretler. Uzak SQL
  bağlantısı olmayan paylaşımlı hostinglerde yerel içeriği taşımak için kullanılır. 3 test eklendi.
- **Yayın paketi düzeltmesi:** derleme çıktısı başka klasöre yönlendirildiğinde projedeki eski `bin/` içeriği
  yayın paketine giriyordu; `bin`, `obj` ve `publish` klasörleri artık proje öğelerinden hariç.
- **Data Protection anahtarları** `App_Data/keys` klasöründe saklanıyor (Windows'ta DPAPI ile şifreli). IIS'te
  anahtarlar yalnızca bellekte tutulduğu için her yeniden başlatmada admin oturumları düşüyordu.
- `Database/Scripts/06_Export-ContentImport.ps1`: içerik aktarım dosyasını üretir; tablo adlarında şema kullanmaz
  (Plesk'te tablolar kullanıcının şemasında olabiliyor).

## 2.2.0 – 2026-12-12
- **Proje detay penceresi:** projeye tıklanınca aynı sayfada açılan pencere (modal) gösteriliyor.
  - İçeriği: büyük görsel, varsa ek görseller için küçük resimler, açıklamanın tamamı, platform ve
    "Live demo" / "Source code" bağlantıları.
  - Esc, ✕ veya dışarı tıklama ile kapanır; yeni sayfa açılmaz.
  - Kart üzerindeki özet 2 satır ve "View details" ile gösteriliyor.
- **Hata düzeltmesi:** şablondaki Bootstrap 5.0.1'de bulunmayan `getOrCreateInstance` kullanıldığı için
  mobil menü bağlantıya tıklanınca kapanmıyor ve hata veriyordu; 5.0 uyumlu koda çevrildi.
- Kullanılmayan BigPicture kütüphanesi sayfadan kaldırıldı.
- 4'ten az proje varken portfolyo kartları ortalanıyor.

## 2.1.0 – 2026-12-12
- **E-posta bildirimi:** iletişim formundan gelen her yeni mesaj iCloud SMTP üzerinden
  `nesratekin@icloud.com` adresine bildiriliyor.
  - Gönderim arka planda yapılır; ziyaretçi beklemez.
  - Başarısız gönderim 3 kez denenir ve loglanır. Mesaj her durumda kaydedilir.
  - Ziyaretçinin adresi "Yanıtla" alanına eklenir.
  - Konu satırında satır sonu temizlenir (header injection koruması).
  - Honeypot'a takılan spam için bildirim gönderilmez.
  - Admin panelinde bildirim durumu ve "Test e-postası gönder" düğmesi eklendi.
  - SMTP şifresi kodda yok: user-secrets / `Email__Password`.
  - Yeni paket: MailKit 5.1.0.
- **Sekme başlığı** "Nesra Tekin" oldu (migration `SiteTitleNesraTekin`; yalnızca bu alan güncellenir,
  panelden yine değiştirilebilir).
- **Sekme simgesi (favicon)** ana sayfadaki illüstrasyondan üretildi:
  - `favicon.ico` (16/32/48 px)
  - `favicon-192.png`
  - `apple-touch-icon.png` (180 px)
  - Önbellekteki eski simgenin yenilenmesi için dosya adlarına sürüm parametresi eklendi.
- Testler: 71 (yeni: e-posta bildirimi, spam'de bildirim olmaması, admin test e-postası, favicon).

## 2.0.0 – 2026-12-12 · .NET 10 modernizasyonu

Değişikliklerden önceki durum git'te `94c113c` ("Snapshot: state before .NET 10 modernization") commit'inde
saklıdır. Gerekirse oradan geri dönülebilir.

### Altyapı
- **.NET 5 → .NET 10 LTS.** .NET 5'in desteği 2022'de bitti ve bilgisayarda çalışma ortamı yoktu; proje bu
  yüzden derleniyor ama **çalışmıyordu**.
- EF Core 5 → 10.0.16. Paketler sabit sürümlere bağlandı ve NuGet güvenlik denetimi açıldı.
  - Serilog.AspNetCore 11, yüksek riskli açığı olan bir System.Text.Json sürümü getirdiği için 10.0.0'da tutuldu.
- `Startup.cs` kaldırıldı; minimal hosting `Program.cs` yazıldı.
- `new XManager(new EfXDal())` kullanımları kaldırıldı. Tüm katmanlar **Dependency Injection** ile bağlanıyor
  (`AddDataAccessLayer`, `AddBusinessLayer`).
- Generic repository ve servis: okumalar `AsNoTracking`, listeler `DisplayOrder`'a göre sıralı.
  Kod tekrarı `GenericManager<T>` ile giderildi.
- Ortak ayarlar `Directory.Build.props` dosyasına taşındı: hedef framework, implicit usings, NuGet audit.
- Serilog loglama eklendi: konsol + günlük dosya, 30 gün saklama.
- `/health` sağlık kontrolü eklendi (veritabanı bağlantısı dahil).
- `dotnet-ef` aracı `dotnet-tools.json` ile 10.0.16 sürümüne sabitlendi.

### Veritabanı
- Eski 5 migration kaldırıldı. Yeni `NesraTekinPortfolioDb` veritabanı için tek, temiz bir `InitialCreate`
  migration'ı oluşturuldu.
  - `master` veritabanındaki eski boş `About` tablosuna dokunulmadı.
- Tüm alanlara uzunluk sınırları, zorunluluk kuralları ve Türkçe doğrulama mesajları eklendi.
- Yeni tablolar: `Educations`, `Certificates`, `SiteSettings`, `PortfolioImages` (1-N, cascade) ve Identity tabloları.
- İndeksler (`DisplayOrder`, mesajlarda `IsRead + Date`) ve `Skills.SkillValue` için 0–100 `CHECK` kısıtı eklendi.
- Yazım hataları düzeltildi: `ExperinceDate` → `ExperienceDate`, `ExperinceDescription` → `ExperienceDescription`
  vb.
  - `Skill.SkillValue` string'den int'e çevrildi.
  - `Portfolio` tablosundaki kullanılmayan `Price`, `Value` ve `Image1–4` alanları kaldırıldı.
- Başlangıç verisi (seed): site ayarları, giriş bölümü, hakkımda, iletişim ve 3 sosyal medya bağlantısı.
- SQL scriptleri (`Database/Scripts`): veritabanı oluşturma, idempotent şema + veri, production kullanıcısı,
  yedekleme, geri yükleme.
- Düzeltildi: "gizli" olarak kaydedilen proje veya sosyal medya bağlantısı, SQL varsayılan değeri yüzünden
  sitede görünür kalabiliyordu.

### Admin paneli (yeniden yazıldı, Türkçe)
- **ASP.NET Core Identity** ile güvenli giriş:
  - Şifreler hash'lenir.
  - 5 hatalı denemede hesap 15 dakika kilitlenir.
  - Giriş sayfasına IP başına istek sınırı uygulanır.
  - Çıkış POST + CSRF korumalı.
- Tam CRUD: Karşılama alanı, Hakkımda, İletişim bilgileri, İş deneyimleri, Eğitim, Yetenekler (kategori ve
  seviye), Sertifikalar, Hizmetler, Projeler (kapak + çoklu görsel galerisi, görünür/gizli), Referanslar,
  Sosyal medya.
- Mesajlar: liste, okundu/okunmadı işaretleme, silme, e-postayla yanıtlama bağlantısı, menüde okunmamış sayısı.
- **Site, SEO ve CV:** site başlığı, meta açıklama, anahtar kelimeler, site adresi, paylaşım görseli, Google
  doğrulama kodu, footer metni, CV yükleme/değiştirme/silme.
- **Hesabım:** profil bilgileri, e-posta değişikliği (mevcut şifre ile), şifre değiştirme.
- Silme işlemleri artık GET bağlantısıyla değil, onaylı POST formuyla yapılır. Eski hâlde bir bağlantıya
  tıklamak kayıt silebiliyordu.
- Formlarda yalnızca izin verilen alanlar güncellenir (overposting koruması).
- Eski, yarım kalmış `Writer` alanı ve kullanılmayan controller/view'lar kaldırıldı.

### Ziyaretçi sitesi
- Tasarım korundu ("Super Folio" şablonu); içerik tamamen panelden gelir.
- İçeriği olmayan bölümler ve menü bağlantıları otomatik gizlenir.
- Yeni bölümler: Eğitim, Sertifikalar.
- Projelerde görsel galerisi (lightbox), kaynak kodu ve canlı demo bağlantıları.
- **İletişim formu çalışır hâle getirildi:**
  - Mesajlar veritabanına kaydedilir.
  - Doğrulama, CSRF koruması ve IP başına sınır uygulanır.
  - Spam botlarına karşı gizli honeypot alanı eklendi.
  - JavaScript varsa sayfa yenilenmeden, yoksa klasik form olarak gönderilir.
- **CV indirme:** `/cv` adresinden, panelde belirlenen dosya adıyla.
- **SEO:**
  - Sayfa başlığı, meta açıklama, canonical, Open Graph ve Twitter kartı.
  - JSON-LD `Person` yapısal verisi.
  - Dinamik `robots.txt` ve `sitemap.xml`.
  - Google doğrulama etiketi.
- **Performans ve erişilebilirlik:**
  - Script'ler `defer` ile yükleniyor, görseller `loading="lazy"`.
  - Statik dosyalar 7 gün önbellekleniyor ve sürüm parametresiyle yenileniyor.
  - Site içeriği 10 dakika bellekte tutuluyor; admin bir değişiklik kaydettiğinde önbellek anında temizleniyor.
  - Anlamsal HTML, `aria` etiketleri, klavye ile kullanılabilir galeri.
- Özel 404 ve 500 hata sayfaları eklendi; hata ayrıntıları ziyaretçiye gösterilmez.
- Türkçe karakterler HTML'de entity'ye çevrilmeden yazılır.

### Güvenlik
- Gizli bilgiler kaynak koddan çıkarıldı. Geliştirmede user-secrets, sunucuda ortam değişkeni veya sunucuya
  özel ayar dosyası kullanılıyor.
- Güvenlik başlıkları eklendi:
  - Content-Security-Policy
  - X-Frame-Options: DENY
  - X-Content-Type-Options
  - Referrer-Policy
  - Permissions-Policy
  - Cross-Origin-Opener-Policy
  - HSTS (Production)
- `Server` ve `X-Powered-By` başlıkları kaldırıldı.
- Çerezler `HttpOnly`, `SameSite=Strict` ve Production'da `Secure`.
- Tüm POST isteklerinde otomatik CSRF doğrulaması yapılıyor.
- **Dosya yükleme güvenliği:**
  - Uzantı beyaz listesi (JPG/PNG/WEBP/GIF, CV için PDF).
  - İçeriğin gerçekten o türde olduğu kontrol ediliyor (dosya imzası).
  - Boyut sınırı: görsel 5 MB, PDF 10 MB.
  - Dosyalara rastgele ad veriliyor.
  - SVG kabul edilmiyor (içine script gömülebildiği için).
  - Dosyalar `wwwroot` dışında saklanıyor.
- Sosyal medya ve proje bağlantılarında `javascript:` gibi tehlikeli adresler reddediliyor.
- Girişten sonraki yönlendirme adresi denetleniyor (open redirect koruması).

### Temizlik
- Kullanılmayan şablon dosyaları silindi (onayınızla):
  - `wwwroot/argon`
  - `AdminTemplate/node_modules`
  - gulp dosyaları
  - `Template/sass`
  - `wwwroot/lib`
  - `.DS_Store`
- `wwwroot` boyutu 47.6 MB'a indi.
- Yayın paketinden çıkarılanlar (dosyalar projede duruyor):
  - şablon demo sayfaları
  - kullanılmayan admin eklentileri ve demo görseller
  - `.map` dosyaları
  - geliştirme ayarları
- Yayın paketi 136 MB'tan 41 MB'a indi.

### Testler
- `NesraTekin_Portfolio.Tests` projesi eklendi: 68 entegrasyon testi.
  - Uygulamanın tamamını çalıştırır.
  - Gerçek SQL Server'da geçici bir veritabanı kullanır ve bitince siler.
