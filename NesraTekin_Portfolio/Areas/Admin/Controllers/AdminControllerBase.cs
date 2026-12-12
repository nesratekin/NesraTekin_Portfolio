using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NesraTekin_Portfolio.Infrastructure;

namespace NesraTekin_Portfolio.Areas.Admin.Controllers
{
    /// <summary>
    /// Tüm admin controller'larının tabanı: yalnızca giriş yapmış kullanıcılar erişebilir,
    /// yanıtlar tarayıcı/proxy önbelleğine alınmaz.
    /// </summary>
    [Area("Admin")]
    [Authorize]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public abstract class AdminControllerBase : Controller
    {
        protected void Success(string message) => TempData["AdminSuccess"] = message;

        protected void Error(string message) => TempData["AdminError"] = message;

        /// <summary>Site içeriği değiştiğinde ön yüz önbelleğini temizler.</summary>
        protected void ContentChanged() =>
            HttpContext.RequestServices.GetRequiredService<ISiteContextProvider>().Invalidate();
    }
}
