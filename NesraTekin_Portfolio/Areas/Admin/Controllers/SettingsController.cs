using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using NesraTekin_Portfolio.Infrastructure;
using NesraTekin_Portfolio.Infrastructure.Email;

namespace NesraTekin_Portfolio.Areas.Admin.Controllers
{
    /// <summary>Genel site ayarları, SEO ve CV yönetimi. /Admin/Settings</summary>
    public class SettingsController : AdminControllerBase
    {
        private readonly ISiteSettingService _settingService;
        private readonly IFileStorageService _storage;

        public SettingsController(ISiteSettingService settingService, IFileStorageService storage)
        {
            _settingService = settingService;
            _storage = storage;
        }

        [HttpGet]
        public IActionResult Index() => View(LoadForEdit());

        [HttpPost]
        [ActionName("Index")]
        public async Task<IActionResult> Save(IFormFile ogImageFile, bool removeOgImage = false)
        {
            var setting = LoadForEdit();
            var previousOgImage = setting.OgImageUrl;

            var updated = await TryUpdateModelAsync(setting, string.Empty,
                x => x.SiteTitle, x => x.MetaDescription, x => x.MetaKeywords, x => x.SiteUrl, x => x.OgImageUrl,
                x => x.JobTitle, x => x.FooterText, x => x.ServicesIntro, x => x.SkillsIntro,
                x => x.GoogleSiteVerification, x => x.CvDownloadName);

            var imageField = new ImageField<SiteSetting>(nameof(SiteSetting.OgImageUrl), "seo", x => x.OgImageUrl, (x, v) => x.OgImageUrl = v);
            if (!updated || !await ImageFieldHandler.ApplyAsync(setting, imageField, ogImageFile, removeOgImage, _storage, ModelState))
            {
                return View(setting);
            }

            if (!string.IsNullOrWhiteSpace(setting.SiteUrl))
            {
                setting.SiteUrl = setting.SiteUrl.Trim().TrimEnd('/');
            }

            _settingService.TUpdate(setting);
            ImageFieldHandler.CleanupReplaced(previousOgImage, setting.OgImageUrl, _storage);

            ContentChanged();
            Success("Site ayarları kaydedildi.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UploadCv(IFormFile cvFile)
        {
            var saved = await _storage.SaveDocumentAsync(cvFile, "cv");
            if (!saved.Success)
            {
                Error(saved.Error);
                return RedirectToAction(nameof(Index));
            }

            var setting = LoadForEdit();
            var previous = setting.CvFileUrl;
            setting.CvFileUrl = saved.Url;
            setting.CvUpdatedAt = DateTime.UtcNow;
            _settingService.TUpdate(setting);
            _storage.Delete(previous);

            ContentChanged();
            Success("CV yüklendi. Ziyaretçiler artık /cv adresinden indirebilir.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DeleteCv()
        {
            var setting = LoadForEdit();
            var previous = setting.CvFileUrl;
            setting.CvFileUrl = null;
            setting.CvUpdatedAt = null;
            _settingService.TUpdate(setting);
            _storage.Delete(previous);

            ContentChanged();
            Success("CV kaldırıldı.");
            return RedirectToAction(nameof(Index));
        }

        /// <summary>E-posta ayarlarını denemek için bildirim adresine test e-postası gönderir.</summary>
        [HttpPost]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("login")]
        public async Task<IActionResult> SendTestEmail(
            [FromServices] IEmailSender sender,
            [FromServices] Microsoft.Extensions.Options.IOptionsMonitor<EmailOptions> emailOptions,
            [FromServices] ILogger<SettingsController> logger)
        {
            var options = emailOptions.CurrentValue;
            if (!options.IsConfigured)
            {
                Error("E-posta ayarları eksik: " + options.MissingSettingDescription());
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(HttpContext.RequestAborted);
                timeout.CancelAfter(TimeSpan.FromSeconds(options.TimeoutSeconds + 5));
                await sender.SendAsync(new EmailMessage(
                    options.NotificationTo,
                    "[Portfolyo] Test e-postası",
                    "Bu bir test e-postasıdır. Bu e-postayı aldıysanız, sitenizin iletişim formundan gelen yeni " +
                    "mesajların bildirimleri de bu adrese ulaşacaktır." + Environment.NewLine + Environment.NewLine +
                    "Gönderim zamanı: " + TimeDisplay.Format(DateTime.UtcNow) + " (Türkiye saati)"), timeout.Token);

                Success($"Test e-postası {options.NotificationTo} adresine gönderildi. Gelen kutunuzu (ve gereksiz klasörünü) kontrol edin.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Test e-postası gönderilemedi.");
                Error("Test e-postası gönderilemedi: " + ex.Message +
                      " — SMTP şifresinin (uygulamaya özel şifre) doğru olduğunu kontrol edin.");
            }

            return RedirectToAction(nameof(Index));
        }

        private SiteSetting LoadForEdit()
        {
            var current = _settingService.TGetOrCreate();
            return _settingService.TGetByID(current.SiteSettingID);
        }
    }
}
