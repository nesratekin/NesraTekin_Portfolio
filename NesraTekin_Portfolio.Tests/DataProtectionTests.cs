using NesraTekin_Portfolio.Tests.Infrastructure;

namespace NesraTekin_Portfolio.Tests
{
    /// <summary>Data Protection anahtarları diskte saklanır (yeniden başlatmada oturumlar düşmesin).</summary>
    public class DataProtectionTests : IClassFixture<PortfolioAppFactory>
    {
        private readonly PortfolioAppFactory _factory;

        public DataProtectionTests(PortfolioAppFactory factory) => _factory = factory;

        [Fact]
        public async Task Keys_ArePersistedToConfiguredFolder()
        {
            using var client = _factory.CreateAppClient();
            // Antiforgery belirteci üreten bir sayfa, anahtar oluşturulmasını tetikler.
            await client.GetOkAsync("/Admin/Account/Login");

            var keysDir = Path.Combine(_factory.UploadsRoot, "keys");
            Assert.True(Directory.Exists(keysDir));
            Assert.NotEmpty(Directory.GetFiles(keysDir, "key-*.xml"));
        }
    }
}
