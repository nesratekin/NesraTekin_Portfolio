using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NesraTekin_Portfolio.Infrastructure;
using NesraTekin_Portfolio.Models;

namespace NesraTekin_Portfolio.Controllers
{
    /// <summary>Ziyaretçilerin gördüğü tek sayfalık portfolyo sitesi.</summary>
    public class DefaultController : Controller
    {
        private readonly IMessageService _messageService;
        private readonly ISiteContextProvider _siteContext;
        private readonly IFileStorageService _storage;
        private readonly ILogger<DefaultController> _logger;

        public DefaultController(IMessageService messageService, ISiteContextProvider siteContext,
            IFileStorageService storage, ILogger<DefaultController> logger)
        {
            _messageService = messageService;
            _siteContext = siteContext;
            _storage = storage;
            _logger = logger;
        }

        [HttpGet("/")]
        [HttpGet("/Default")]
        [HttpGet("/Default/Index")]
        public IActionResult Index() => View();

        /// <summary>İletişim formu. JavaScript açıksa fetch ile JSON döner, kapalıysa sayfaya geri yönlendirir.</summary>
        [HttpPost("/contact")]
        [EnableRateLimiting("contact")]
        public IActionResult SendMessage([Bind(Prefix = "ContactForm")] ContactFormModel form)
        {
            var isAjax = Request.Headers.XRequestedWith == "fetch";

            // Honeypot doluysa bot kabul edilir: başarılı gibi yanıt verilir ama kaydedilmez.
            if (!string.IsNullOrEmpty(form?.Website))
            {
                _logger.LogInformation("Honeypot ile spam mesaj engellendi. IP: {Ip}", HttpContext.Connection.RemoteIpAddress);
                return ContactResult(isAjax, true, "Thank you! Your message has been sent.");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Distinct().ToList();
                return ContactResult(isAjax, false, string.Join(" ", errors), StatusCodes.Status400BadRequest);
            }

            _messageService.TAdd(new Message
            {
                Name = form.Name,
                Mail = form.Email,
                Subject = form.Subject,
                Content = form.Message
            });

            return ContactResult(isAjax, true, "Thank you! Your message has been sent. I will get back to you as soon as possible.");
        }

        /// <summary>Adminden yüklenen CV'yi indirir.</summary>
        [HttpGet("/cv")]
        public IActionResult DownloadCv()
        {
            var settings = _siteContext.Get().Settings;
            var path = _storage.GetPhysicalPath(settings?.CvFileUrl);
            if (path == null || !System.IO.File.Exists(path))
            {
                return NotFound();
            }

            var downloadName = string.IsNullOrWhiteSpace(settings.CvDownloadName) ? "CV.pdf" : settings.CvDownloadName;
            if (!downloadName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                downloadName += ".pdf";
            }

            return PhysicalFile(path, "application/pdf", downloadName);
        }

        private IActionResult ContactResult(bool isAjax, bool success, string message, int statusCode = StatusCodes.Status200OK)
        {
            if (isAjax)
            {
                return StatusCode(statusCode, new { success, message });
            }

            TempData["ContactStatus"] = success ? "success" : "error";
            TempData["ContactMessage"] = message;
            return Redirect("/#contact");
        }
    }
}
