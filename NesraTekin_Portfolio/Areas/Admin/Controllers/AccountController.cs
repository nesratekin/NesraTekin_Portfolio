using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NesraTekin_Portfolio.Areas.Admin.Models;

namespace NesraTekin_Portfolio.Areas.Admin.Controllers
{
    /// <summary>Admin girişi, çıkışı, profil ve şifre yönetimi. Yeni kullanıcı kaydı yoktur.</summary>
    public class AccountController : AdminControllerBase
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, ILogger<AccountController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user == null)
            {
                _logger.LogWarning("Başarısız giriş denemesi (kullanıcı yok). IP: {Ip}", HttpContext.Connection.RemoteIpAddress);
                ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                user.LastLoginAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
                _logger.LogInformation("Admin girişi: {Email}", user.Email);

                return Url.IsLocalUrl(model.ReturnUrl) && model.ReturnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase)
                    ? LocalRedirect(model.ReturnUrl)
                    : RedirectToAction("Index", "Dashboard");
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("Admin hesabı kilitlendi: {Email}. IP: {Ip}", user.Email, HttpContext.Connection.RemoteIpAddress);
                ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme yapıldı. Hesap 15 dakika süreyle kilitlendi.");
                return View(model);
            }

            _logger.LogWarning("Başarısız giriş denemesi: {Email}. IP: {Ip}", user.Email, HttpContext.Connection.RemoteIpAddress);
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return await ForceLogout();
            }

            return View(new ProfileViewModel { FullName = user.FullName, Email = user.Email, LastLoginAt = user.LastLoginAt });
        }

        [HttpPost]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return await ForceLogout();
            }

            model.LastLoginAt = user.LastLoginAt;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!await _userManager.CheckPasswordAsync(user, model.CurrentPassword))
            {
                ModelState.AddModelError(nameof(model.CurrentPassword), "Mevcut şifre hatalı.");
                return View(model);
            }

            user.FullName = model.FullName.Trim();
            var newEmail = model.Email.Trim();
            if (!string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
            {
                user.Email = newEmail;
                user.UserName = newEmail;
                user.EmailConfirmed = true;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);
            Success("Profil bilgileri güncellendi.");
            return RedirectToAction(nameof(Profile));
        }

        [HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return await ForceLogout();
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            // Güvenlik damgası değiştiği için diğer cihazlardaki oturumlar geçersizleşir; bu oturum yenilenir.
            await _signInManager.RefreshSignInAsync(user);
            _logger.LogInformation("Admin şifresi değiştirildi: {Email}", user.Email);
            Success("Şifreniz değiştirildi.");
            return RedirectToAction(nameof(ChangePassword));
        }

        private async Task<IActionResult> ForceLogout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}
