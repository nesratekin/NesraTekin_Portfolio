namespace NesraTekin_Portfolio.Tests
{
    /// <summary>Şifre değiştirme, hesap kilitleme (brute force) ve rate limiting.</summary>
    public class AccountAndProtectionTests : IClassFixture<PortfolioAppFactory>
    {
        private readonly PortfolioAppFactory _factory;

        public AccountAndProtectionTests(PortfolioAppFactory factory) => _factory = factory;

        [Fact]
        public async Task ChangePassword_ThenBruteForce_LocksAccount()
        {
            const string newPassword = "Changed-Password-42!";

            // 1) Şifre değiştir
            using (var client = _factory.CreateAppClient())
            {
                await client.LoginAsync(PortfolioAppFactory.AdminEmail, _factory.AdminPassword);

                using var weak = await client.PostFormAsync("/Admin/Account/ChangePassword", "/Admin/Account/ChangePassword", new Dictionary<string, string>
                {
                    ["CurrentPassword"] = _factory.AdminPassword,
                    ["NewPassword"] = "weakpassword",
                    ["ConfirmPassword"] = "weakpassword"
                });
                var weakBody = await weak.Content.ReadAsStringAsync();
                Assert.Equal(HttpStatusCode.OK, weak.StatusCode);
                Assert.Contains("büyük harf", weakBody);

                using var change = await client.PostFormAsync("/Admin/Account/ChangePassword", "/Admin/Account/ChangePassword", new Dictionary<string, string>
                {
                    ["CurrentPassword"] = _factory.AdminPassword,
                    ["NewPassword"] = newPassword,
                    ["ConfirmPassword"] = newPassword
                });
                Assert.Equal(HttpStatusCode.Redirect, change.StatusCode);
            }

            // 2) Yeni şifre ile giriş yapılabilir
            using (var client = _factory.CreateAppClient())
            {
                await client.LoginAsync(PortfolioAppFactory.AdminEmail, newPassword);
            }

            // 3) 5 hatalı denemeden sonra doğru şifre de kabul edilmez (hesap kilitli)
            using (var attacker = _factory.CreateAppClient())
            {
                for (var i = 0; i < 5; i++)
                {
                    using var attempt = await attacker.PostFormAsync("/Admin/Account/Login", "/Admin/Account/Login", new Dictionary<string, string>
                    {
                        ["Email"] = PortfolioAppFactory.AdminEmail,
                        ["Password"] = $"Wrong-Password-{i}!"
                    });
                    Assert.Equal(HttpStatusCode.OK, attempt.StatusCode);
                }

                using var locked = await attacker.PostFormAsync("/Admin/Account/Login", "/Admin/Account/Login", new Dictionary<string, string>
                {
                    ["Email"] = PortfolioAppFactory.AdminEmail,
                    ["Password"] = newPassword
                });
                Assert.Equal(HttpStatusCode.OK, locked.StatusCode);
                Assert.Contains("kilitlendi", await locked.Content.ReadAsStringAsync());
            }
        }

        [Fact]
        public async Task ContactForm_IsRateLimited()
        {
            using var client = _factory.CreateAppClient();
            var statuses = new List<HttpStatusCode>();

            for (var i = 0; i < PortfolioAppFactory.ContactPermitLimit + 2; i++)
            {
                using var response = await client.PostFormAsync("/contact", "/", new Dictionary<string, string>
                {
                    ["ContactForm.Name"] = "Flood",
                    ["ContactForm.Email"] = "flood@example.test",
                    ["ContactForm.Message"] = "Rate limit test message number " + i
                }, new Dictionary<string, string> { ["X-Requested-With"] = "fetch" });
                statuses.Add(response.StatusCode);
            }

            Assert.Contains(HttpStatusCode.TooManyRequests, statuses);
            Assert.Equal(HttpStatusCode.OK, statuses[0]);
        }
    }
}
