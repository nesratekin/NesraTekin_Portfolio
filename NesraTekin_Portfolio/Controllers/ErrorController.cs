using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace NesraTekin_Portfolio.Controllers
{
    /// <summary>404, 500 ve diğer hata kodları için kullanıcı dostu sayfalar. Teknik ayrıntı gösterilmez.</summary>
    [IgnoreAntiforgeryToken]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> _logger;

        public ErrorController(ILogger<ErrorController> logger)
        {
            _logger = logger;
        }

        [Route("/Error/{code:int}")]
        public IActionResult Index(int code)
        {
            if (code >= 500)
            {
                var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
                if (feature?.Error != null)
                {
                    _logger.LogError(feature.Error, "İşlenmeyen hata: {Path}", feature.Path);
                }
            }

            Response.StatusCode = code;
            ViewData["StatusCode"] = code;
            return View(code == 404 ? "NotFound" : "ServerError");
        }
    }
}
