using DataAccessLayer.Concrete;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace NesraTekin_Portfolio.Infrastructure
{
    /// <summary>
    /// Uygulama açılışında:
    ///  1) (Database:ApplyMigrationsOnStartup = true ise) bekleyen migration'ları uygular,
    ///  2) Hiç admin kullanıcısı yoksa "AdminSeed" ayarlarından ilk admini oluşturur.
    /// Şifre kaynak kodda DEĞİL; User Secrets (development) veya ortam değişkeninde (production) tutulur.
    /// </summary>
    public static class AdminSeeder
    {
        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var config = services.GetRequiredService<IConfiguration>();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");

            if (config.GetValue("Database:ApplyMigrationsOnStartup", true))
            {
                var context = services.GetRequiredService<Context>();
                var pending = (await context.Database.GetPendingMigrationsAsync()).ToList();
                if (pending.Count > 0)
                {
                    logger.LogInformation("Bekleyen migration'lar uygulanıyor: {Migrations}", string.Join(", ", pending));
                    await context.Database.MigrateAsync();
                }
            }

            await SeedAdminAsync(services, config, logger);
        }

        private static async Task SeedAdminAsync(IServiceProvider services, IConfiguration config, ILogger logger)
        {
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var email = config["AdminSeed:Email"];
            var password = config["AdminSeed:Password"];

            if (await userManager.Users.AnyAsync())
            {
                // Şifre kurtarma: AdminSeed:ResetPassword=true ise belirtilen hesabın şifresi sıfırlanır.
                if (config.GetValue("AdminSeed:ResetPassword", false) &&
                    !string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
                {
                    var existing = await userManager.FindByEmailAsync(email);
                    if (existing != null)
                    {
                        var token = await userManager.GeneratePasswordResetTokenAsync(existing);
                        var reset = await userManager.ResetPasswordAsync(existing, token, password);
                        await userManager.SetLockoutEndDateAsync(existing, null);
                        await userManager.ResetAccessFailedCountAsync(existing);
                        if (reset.Succeeded)
                        {
                            logger.LogWarning("Admin şifresi AdminSeed:ResetPassword ayarı ile sıfırlandı ({Email}). Bu ayarı şimdi kaldırın.", email);
                        }
                        else
                        {
                            logger.LogError("Admin şifresi sıfırlanamadı: {Errors}", string.Join("; ", reset.Errors.Select(e => e.Description)));
                        }
                    }
                }

                return;
            }

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning(
                    "Henüz admin hesabı yok. Oluşturmak için 'AdminSeed:Email' ve 'AdminSeed:Password' ayarlarını " +
                    "User Secrets veya ortam değişkeni ile tanımlayıp uygulamayı yeniden başlatın (bkz. README.md).");
                return;
            }

            var user = new AppUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = config["AdminSeed:FullName"] ?? "Admin",
                LockoutEnabled = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                logger.LogInformation("İlk admin hesabı oluşturuldu: {Email}", email);
            }
            else
            {
                logger.LogError("Admin hesabı oluşturulamadı: {Errors}", string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
