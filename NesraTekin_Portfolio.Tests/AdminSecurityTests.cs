namespace NesraTekin_Portfolio.Tests
{
    /// <summary>Admin paneli erişim güvenliği: yetkilendirme, giriş, CSRF, GET ile silme.</summary>
    public class AdminSecurityTests : IClassFixture<PortfolioAppFactory>
    {
        private readonly PortfolioAppFactory _factory;

        public AdminSecurityTests(PortfolioAppFactory factory) => _factory = factory;

        [Theory]
        [InlineData("/Admin")]
        [InlineData("/Admin/Dashboard")]
        [InlineData("/Admin/About")]
        [InlineData("/Admin/Message")]
        [InlineData("/Admin/Skill/Create")]
        [InlineData("/Admin/Settings")]
        [InlineData("/Admin/Account/ChangePassword")]
        public async Task AdminPages_RedirectAnonymousUsers_ToLogin(string path)
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.Http.GetAsync(path);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("/Admin/Account/Login", response.Headers.Location?.OriginalString);
        }

        [Fact]
        public async Task AnonymousPost_ToDelete_IsNotAllowed()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.PostFormAsync("/Admin/SocialMedia/Delete/1", "/Admin/Account/Login", new Dictionary<string, string>());

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("/Admin/Account/Login", response.Headers.Location?.OriginalString);
        }

        [Fact]
        public async Task Login_WithWrongPassword_Fails()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.PostFormAsync("/Admin/Account/Login", "/Admin/Account/Login", new Dictionary<string, string>
            {
                ["Email"] = PortfolioAppFactory.AdminEmail,
                ["Password"] = "Wrong-Password-1!"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("E-posta veya şifre hatalı.", await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task Login_WithUnknownUser_GivesSameGenericError()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.PostFormAsync("/Admin/Account/Login", "/Admin/Account/Login", new Dictionary<string, string>
            {
                ["Email"] = "nobody@example.test",
                ["Password"] = "Whatever-Password-1!"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("E-posta veya şifre hatalı.", await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task Login_WithoutAntiforgeryToken_IsRejected()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.Http.PostAsync("/Admin/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Email"] = PortfolioAppFactory.AdminEmail,
                ["Password"] = _factory.AdminPassword
            }));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Login_Succeeds_SetsSecureHttpOnlyCookie_AndLogoutWorks()
        {
            using var client = _factory.CreateAppClient();
            using (var response = await client.PostFormAsync("/Admin/Account/Login", "/Admin/Account/Login", new Dictionary<string, string>
            {
                ["Email"] = PortfolioAppFactory.AdminEmail,
                ["Password"] = _factory.AdminPassword
            }))
            {
                Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
                var cookie = response.Headers.GetValues("Set-Cookie").First(c => c.StartsWith(".NT.Admin="));
                Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
            }

            Assert.Contains("Kontrol Paneli", await client.GetOkAsync("/Admin"));

            using (var logout = await client.PostFormAsync("/Admin/Account/Logout", "/Admin", new Dictionary<string, string>()))
            {
                Assert.Equal(HttpStatusCode.Redirect, logout.StatusCode);
            }

            using var after = await client.Http.GetAsync("/Admin");
            Assert.Equal(HttpStatusCode.Redirect, after.StatusCode);
        }

        [Fact]
        public async Task Delete_ViaGet_IsNotPossible()
        {
            using var client = _factory.CreateAppClient();
            await client.LoginAsync(PortfolioAppFactory.AdminEmail, _factory.AdminPassword);

            var (status, _) = await client.GetAsync("/Admin/SocialMedia/Delete/1");
            Assert.True(status is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed, $"GET Delete → {(int)status}");

            // Kayıt hâlâ yerinde
            Assert.Contains("https://github.com/nesratekin", await client.GetOkAsync("/"));
        }

        [Fact]
        public async Task OpenRedirect_AfterLogin_IsPrevented()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.PostFormAsync("/Admin/Account/Login", "/Admin/Account/Login", new Dictionary<string, string>
            {
                ["Email"] = PortfolioAppFactory.AdminEmail,
                ["Password"] = _factory.AdminPassword,
                ["ReturnUrl"] = "https://evil.example/phishing"
            });

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/Admin", response.Headers.Location?.OriginalString);
        }
    }
}
