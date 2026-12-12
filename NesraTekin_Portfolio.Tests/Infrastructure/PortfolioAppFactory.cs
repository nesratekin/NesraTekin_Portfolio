using DataAccessLayer.Concrete;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NesraTekin_Portfolio.Infrastructure.Email;

namespace NesraTekin_Portfolio.Tests.Infrastructure
{
    /// <summary>
    /// Uygulamayı bellekte (TestServer) çalıştırır. Her test sınıfı için:
    ///  - SQL Server'da GEÇİCİ ve benzersiz adlı bir test veritabanı oluşturulur (migration'lar uygulanır),
    ///  - geçici bir yükleme klasörü ve test admin hesabı kullanılır,
    ///  - testler bitince veritabanı ve klasör SİLİNİR.
    /// Geliştirme veritabanınıza (NesraTekinPortfolioDb) ve gerçek admin hesabınıza dokunulmaz.
    ///
    /// SQL Server adresi varsayılan olarak "localhost"tur; farklıysa PORTFOLIO_TEST_SQLSERVER
    /// ortam değişkeniyle değiştirilebilir (ör. (localdb)\MSSQLLocalDB).
    /// </summary>
    public class PortfolioAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        public const string AdminEmail = "admin@example.test";

        /// <summary>Testlerde kullanılan iletişim formu limiti (10 dakikalık pencerede).</summary>
        public const int ContactPermitLimit = 10;

        public const string NotificationEmail = "notify@example.test";

        /// <summary>Uygulamanın gönderdiği e-postalar (gerçekte gönderilmez).</summary>
        public FakeEmailSender EmailSender { get; } = new();

        private readonly string _databaseName = "NesraTekinPortfolioDb_Test_" + Guid.NewGuid().ToString("N")[..12];

        public string AdminPassword { get; } = "Test-" + Guid.NewGuid().ToString("N")[..10] + "!Aa1";

        public string UploadsRoot { get; } = Path.Combine(Path.GetTempPath(), "nesratekin-portfolio-tests", Guid.NewGuid().ToString("N"));

        private static string SqlServer => Environment.GetEnvironmentVariable("PORTFOLIO_TEST_SQLSERVER") ?? "localhost";

        public string ConnectionString =>
            $"Server={SqlServer};Database={_databaseName};Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=False";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:DefaultConnection", ConnectionString);
            builder.UseSetting("Database:ApplyMigrationsOnStartup", "true");
            builder.UseSetting("AdminSeed:Email", AdminEmail);
            builder.UseSetting("AdminSeed:Password", AdminPassword);
            builder.UseSetting("AdminSeed:FullName", "Test Admin");
            builder.UseSetting("FileStorage:RootPath", UploadsRoot);
            builder.UseSetting("DataProtection:KeysPath", Path.Combine(UploadsRoot, "keys"));
            builder.UseSetting("Serilog:MinimumLevel:Default", "Warning");

            // Testlerde tüm istekler aynı adresten geldiği için limitler yükseltilir;
            // limitin kendisi AccountAndProtectionTests'te ayrıca doğrulanır.
            builder.UseSetting("RateLimiting:LoginPermitLimit", "1000");
            builder.UseSetting("RateLimiting:ContactPermitLimit", ContactPermitLimit.ToString());

            // E-posta: gerçek SMTP yerine sahte gönderici
            builder.UseSetting("Email:NotificationTo", NotificationEmail);
            builder.UseSetting("Email:Password", "test-only");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEmailSender>();
                services.AddSingleton<IEmailSender>(EmailSender);
            });
        }

        public AppClient CreateAppClient() =>
            new(CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true,
                BaseAddress = new Uri("https://localhost")
            }));

        public Task InitializeAsync() => Task.CompletedTask;

        public new async Task DisposeAsync()
        {
            try
            {
                using var scope = Services.CreateScope();
                await scope.ServiceProvider.GetRequiredService<Context>().Database.EnsureDeletedAsync();
            }
            finally
            {
                await base.DisposeAsync();
                if (Directory.Exists(UploadsRoot))
                {
                    Directory.Delete(UploadsRoot, recursive: true);
                }
            }
        }
    }
}
