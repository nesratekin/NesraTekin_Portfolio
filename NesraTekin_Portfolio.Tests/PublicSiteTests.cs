using System.Text.Json;

namespace NesraTekin_Portfolio.Tests
{
    /// <summary>Ziyaretçi tarafı: sayfa, SEO, güvenlik başlıkları, hata sayfaları, iletişim formu.</summary>
    public class PublicSiteTests : IClassFixture<PortfolioAppFactory>
    {
        private readonly PortfolioAppFactory _factory;

        public PublicSiteTests(PortfolioAppFactory factory) => _factory = factory;

        [Fact]
        public async Task HomePage_RendersSeedContent_AndSeoTags()
        {
            using var client = _factory.CreateAppClient();
            var html = await client.GetOkAsync("/");

            Assert.Contains("<title>Nesra Tekin</title>", html);
            Assert.Contains("<link rel=\"icon\" href=\"/favicon.ico?v=", html);
            Assert.Contains("<link rel=\"apple-touch-icon\" href=\"/apple-touch-icon.png?v=", html);
            Assert.Contains("<meta name=\"description\"", html);
            Assert.Contains("<link rel=\"canonical\" href=\"https://localhost/\"", html);
            Assert.Contains("property=\"og:image\" content=\"https://localhost/Template/images/nesra.jpeg\"", html);
            Assert.Contains("\"@type\":\"Person\"", html);
            Assert.Contains("id=\"about\"", html);
            Assert.Contains("id=\"contact\"", html);
            Assert.Contains("https://github.com/nesratekin", html);

            // Boş bölümler gösterilmez ve menüde yer almaz
            Assert.DoesNotContain("id=\"skills\"", html);
            Assert.DoesNotContain("href=\"#skills\"", html);
        }

        [Fact]
        public async Task Responses_HaveSecurityHeaders_AndNoServerHeader()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.Http.GetAsync("/");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("default-src 'self'", response.Headers.GetValues("Content-Security-Policy").Single());
            Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
            Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
            Assert.True(response.Headers.Contains("Referrer-Policy"));
            Assert.True(response.Headers.Contains("Permissions-Policy"));
        }

        [Fact]
        public async Task RobotsAndSitemap_AreGenerated()
        {
            using var client = _factory.CreateAppClient();

            var robots = await client.GetOkAsync("/robots.txt");
            Assert.Contains("Disallow: /Admin/", robots);
            Assert.Contains("Sitemap: https://localhost/sitemap.xml", robots);

            var sitemap = await client.GetOkAsync("/sitemap.xml");
            Assert.Contains("<loc>https://localhost/</loc>", sitemap);
        }

        [Fact]
        public async Task UnknownPage_Returns404_WithFriendlyPage()
        {
            using var client = _factory.CreateAppClient();
            var (status, body) = await client.GetAsync("/bu-sayfa-yok");

            Assert.Equal(HttpStatusCode.NotFound, status);
            Assert.Contains("Page not found", body);
            Assert.Contains("noindex", body);
        }

        [Fact]
        public async Task HealthEndpoint_ReportsHealthy()
        {
            using var client = _factory.CreateAppClient();
            Assert.Equal("Healthy", await client.GetOkAsync("/health"));
        }

        [Fact]
        public async Task Cv_Returns404_WhenNotUploaded()
        {
            using var client = _factory.CreateAppClient();
            var (status, _) = await client.GetAsync("/cv");
            Assert.Equal(HttpStatusCode.NotFound, status);
        }

        [Fact]
        public async Task StaticAssets_AreServed()
        {
            using var client = _factory.CreateAppClient();
            foreach (var path in new[] { "/Template/css/main.css", "/css/site.css", "/js/site.js", "/admin/admin.js", "/favicon.ico", "/favicon-192.png", "/apple-touch-icon.png" })
            {
                var (status, _) = await client.GetAsync(path);
                Assert.True(status == HttpStatusCode.OK, $"{path} → {(int)status}");
            }
        }

        [Fact]
        public async Task ContactForm_ValidMessage_IsAccepted_AsJson()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.PostFormAsync("/contact", "/", new Dictionary<string, string>
            {
                ["ContactForm.Name"] = "Test Visitor",
                ["ContactForm.Email"] = "visitor@example.test",
                ["ContactForm.Subject"] = "Hello",
                ["ContactForm.Message"] = "This is a message from an automated test."
            }, new Dictionary<string, string> { ["X-Requested-With"] = "fetch" });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        }

        [Fact]
        public async Task ContactForm_InvalidInput_IsRejected()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.PostFormAsync("/contact", "/", new Dictionary<string, string>
            {
                ["ContactForm.Name"] = "A",
                ["ContactForm.Email"] = "not-an-email",
                ["ContactForm.Message"] = "short"
            }, new Dictionary<string, string> { ["X-Requested-With"] = "fetch" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var body = await response.Content.ReadAsStringAsync();
            Assert.Contains("\"success\":false", body);
            Assert.Contains("valid e-mail", body);
        }

        [Fact]
        public async Task ContactForm_WithoutJavaScript_RedirectsBackWithMessage()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.PostFormAsync("/contact", "/", new Dictionary<string, string>
            {
                ["ContactForm.Name"] = "No JS Visitor",
                ["ContactForm.Email"] = "nojs@example.test",
                ["ContactForm.Message"] = "Message sent with a classic form post."
            });

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/#contact", response.Headers.Location?.OriginalString);

            var html = await client.GetOkAsync("/");
            Assert.Contains("Thank you! Your message has been sent.", html);
        }

        [Fact]
        public async Task ContactForm_WithoutAntiforgeryToken_IsRejected()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.Http.PostAsync("/contact", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["ContactForm.Name"] = "Attacker",
                ["ContactForm.Email"] = "a@example.test",
                ["ContactForm.Message"] = "Cross-site request without a token."
            }));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
