using System.Text.RegularExpressions;

namespace NesraTekin_Portfolio.Tests
{
    /// <summary>Admin panelinden içerik yönetimi (CRUD), dosya yükleme, CV, ayarlar ve mesajlar.</summary>
    public class AdminContentTests : IClassFixture<PortfolioAppFactory>
    {
        private readonly PortfolioAppFactory _factory;

        public AdminContentTests(PortfolioAppFactory factory) => _factory = factory;

        private async Task<AppClient> LoggedInClientAsync()
        {
            var client = _factory.CreateAppClient();
            await client.LoginAsync(PortfolioAppFactory.AdminEmail, _factory.AdminPassword);
            return client;
        }

        private static int FindEditId(string listHtml, string controller, string rowText)
        {
            // Satırdaki metnin ardından gelen ilk düzenleme bağlantısının ID'si
            var index = listHtml.IndexOf(rowText, StringComparison.Ordinal);
            Assert.True(index >= 0, $"'{rowText}' listede bulunamadı.");
            var match = new Regex($"/Admin/{controller}/Edit/(\\d+)").Match(listHtml, index);
            Assert.True(match.Success);
            return int.Parse(match.Groups[1].Value);
        }

        [Theory]
        [InlineData("/Admin")]
        [InlineData("/Admin/Feature")]
        [InlineData("/Admin/About")]
        [InlineData("/Admin/Contact")]
        [InlineData("/Admin/Experience")]
        [InlineData("/Admin/Experience/Create")]
        [InlineData("/Admin/Education")]
        [InlineData("/Admin/Education/Create")]
        [InlineData("/Admin/Skill")]
        [InlineData("/Admin/Skill/Create")]
        [InlineData("/Admin/Certificate")]
        [InlineData("/Admin/Certificate/Create")]
        [InlineData("/Admin/Service")]
        [InlineData("/Admin/Service/Create")]
        [InlineData("/Admin/Portfolio")]
        [InlineData("/Admin/Portfolio/Create")]
        [InlineData("/Admin/Testimonial")]
        [InlineData("/Admin/Testimonial/Create")]
        [InlineData("/Admin/SocialMedia")]
        [InlineData("/Admin/SocialMedia/Create")]
        [InlineData("/Admin/Message")]
        [InlineData("/Admin/Settings")]
        [InlineData("/Admin/Account/Profile")]
        [InlineData("/Admin/Account/ChangePassword")]
        public async Task AllAdminPages_Load(string path)
        {
            using var client = await LoggedInClientAsync();
            await client.GetOkAsync(path);
        }

        [Fact]
        public async Task Skill_FullCrud_IsReflectedOnPublicSite()
        {
            using var client = await LoggedInClientAsync();

            using (var create = await client.PostFormAsync("/Admin/Skill/Create", "/Admin/Skill/Create", new Dictionary<string, string>
            {
                ["SkillTitle"] = "Crud Skill",
                ["SkillValue"] = "85",
                ["SkillCategory"] = "Backend",
                ["DisplayOrder"] = "1",
                ["SkillID"] = "999" // overposting denemesi: yok sayılmalı
            }))
            {
                Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);
            }

            var list = await client.GetOkAsync("/Admin/Skill");
            var id = FindEditId(list, "Skill", "Crud Skill");
            Assert.NotEqual(999, id);

            var home = await client.GetOkAsync("/");
            Assert.Contains("Crud Skill", home);
            Assert.Contains("id=\"skills\"", home);
            Assert.Contains("href=\"#skills\"", home);

            using (var update = await client.PostFormAsync($"/Admin/Skill/Edit/{id}", $"/Admin/Skill/Edit/{id}", new Dictionary<string, string>
            {
                ["SkillTitle"] = "Crud Skill Updated",
                ["SkillValue"] = "90",
                ["SkillCategory"] = "Backend",
                ["DisplayOrder"] = "1"
            }))
            {
                Assert.Equal(HttpStatusCode.Redirect, update.StatusCode);
            }

            Assert.Contains("Crud Skill Updated", await client.GetOkAsync("/"));

            using (var delete = await client.PostFormAsync($"/Admin/Skill/Delete/{id}", "/Admin/Skill", new Dictionary<string, string>()))
            {
                Assert.Equal(HttpStatusCode.Redirect, delete.StatusCode);
            }

            home = await client.GetOkAsync("/");
            Assert.DoesNotContain("Crud Skill", home);
            Assert.DoesNotContain("id=\"skills\"", home);
        }

        [Fact]
        public async Task Skill_InvalidValue_ShowsTurkishValidationError()
        {
            using var client = await LoggedInClientAsync();
            using var response = await client.PostFormAsync("/Admin/Skill/Create", "/Admin/Skill/Create", new Dictionary<string, string>
            {
                ["SkillTitle"] = "Invalid",
                ["SkillValue"] = "150"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Seviye 0 ile 100 arasında olmalıdır.", await response.Content.ReadAsStringAsync());
            Assert.DoesNotContain("Invalid", await client.GetOkAsync("/Admin/Skill"));
        }

        [Theory]
        [InlineData("Experience", "ExperienceTitle=Test Engineer|ExperienceCompany=Acme Test Co|ExperienceDate=2024 - Present|ExperienceDescription=Did things|DisplayOrder=1", "Acme Test Co", "experience")]
        [InlineData("Education", "School=Test University|Degree=B.Sc. Testing|Period=2019 - 2023|DisplayOrder=1", "Test University", "education")]
        [InlineData("Certificate", "Name=Test Certificate|Issuer=Test Academy|IssueDate=2025|CredentialUrl=https://example.test/cert|DisplayOrder=1", "Test Academy", "certificates")]
        [InlineData("Service", "ServiceTitle=Test Service|ServiceDescription=Service desc|ServiceImageUrl=/Template/images/services/web-design.svg|DisplayOrder=1", "Test Service", "services")]
        [InlineData("Testimonial", "TestimonialClientName=Test Client|TestimonialCompany=Client Co|TestimonialComment=Great work!|DisplayOrder=1", "Test Client", "testimonials")]
        [InlineData("Portfolio", "PortfolioName=Test Project|PortfolioPlatform=ASP.NET Core|PortfolioProjectUrl=https://example.test|PortfolioStatus=true|DisplayOrder=1", "Test Project", "portfolio")]
        public async Task ListContent_CreateAndDelete_AppearsOnSite(string controller, string fieldSpec, string marker, string sectionId)
        {
            using var client = await LoggedInClientAsync();
            var fields = fieldSpec.Split('|').Select(p => p.Split('=', 2)).ToDictionary(p => p[0], p => p[1]);

            using (var create = await client.PostFormAsync($"/Admin/{controller}/Create", $"/Admin/{controller}/Create", fields))
            {
                Assert.True(create.StatusCode == HttpStatusCode.Redirect, $"{controller} oluşturulamadı: {(int)create.StatusCode}\n{await create.Content.ReadAsStringAsync()}");
            }

            var home = await client.GetOkAsync("/");
            Assert.Contains(marker, home);
            Assert.Contains($"id=\"{sectionId}\"", home);

            var id = FindEditId(await client.GetOkAsync($"/Admin/{controller}"), controller, marker);
            await client.GetOkAsync($"/Admin/{controller}/Edit/{id}");

            using (var delete = await client.PostFormAsync($"/Admin/{controller}/Delete/{id}", $"/Admin/{controller}", new Dictionary<string, string>()))
            {
                Assert.Equal(HttpStatusCode.Redirect, delete.StatusCode);
            }

            Assert.DoesNotContain(marker, await client.GetOkAsync("/"));
        }

        [Fact]
        public async Task Portfolio_FullDescription_IsAvailableInDetailModal()
        {
            using var client = await LoggedInClientAsync();
            var longDescription = "Start of the description. " + string.Concat(Enumerable.Repeat("Lorem ipsum dolor sit amet. ", 20)) + "END-OF-DESCRIPTION";
            using (var create = await client.PostFormAsync("/Admin/Portfolio/Create", "/Admin/Portfolio/Create", new Dictionary<string, string>
            {
                ["PortfolioName"] = "Modal Project",
                ["PortfolioDescription"] = longDescription,
                ["PortfolioSourceUrl"] = "https://github.com/example/repo",
                ["PortfolioStatus"] = "true",
                ["DisplayOrder"] = "9"
            }))
            {
                Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);
            }

            var home = await client.GetOkAsync("/");
            Assert.Contains("id=\"portfolio-modal\"", home);
            Assert.Contains("data-project=\"", home);
            Assert.Contains("END-OF-DESCRIPTION", home);
            Assert.Contains("https://github.com/example/repo", home);
            Assert.DoesNotContain("BigPicture.min.js", home);

            var id = FindEditId(await client.GetOkAsync("/Admin/Portfolio"), "Portfolio", "Modal Project");
            using var delete = await client.PostFormAsync($"/Admin/Portfolio/Delete/{id}", "/Admin/Portfolio", new Dictionary<string, string>());
            Assert.Equal(HttpStatusCode.Redirect, delete.StatusCode);
        }

        [Fact]
        public async Task HiddenPortfolio_IsNotShownOnSite()
        {
            using var client = await LoggedInClientAsync();
            using (var create = await client.PostFormAsync("/Admin/Portfolio/Create", "/Admin/Portfolio/Create", new Dictionary<string, string>
            {
                ["PortfolioName"] = "Hidden Project",
                ["PortfolioStatus"] = "false",
                ["DisplayOrder"] = "5"
            }))
            {
                Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);
            }

            Assert.Contains("Hidden Project", await client.GetOkAsync("/Admin/Portfolio"));
            Assert.DoesNotContain("Hidden Project", await client.GetOkAsync("/"));
        }

        [Fact]
        public async Task SocialMedia_RejectsJavascriptUrl()
        {
            using var client = await LoggedInClientAsync();
            using var response = await client.PostFormAsync("/Admin/SocialMedia/Create", "/Admin/SocialMedia/Create", new Dictionary<string, string>
            {
                ["SocialMediaName"] = "Evil",
                ["SocialMediaUrl"] = "javascript:alert(1)",
                ["SocialMediaIcon"] = "fab fa-github",
                ["SocialMediaStatus"] = "true"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Geçerli bir URL girin", await response.Content.ReadAsStringAsync());
            Assert.DoesNotContain("javascript:alert", await client.GetOkAsync("/"));
        }

        [Fact]
        public async Task About_Update_WithValidImageUpload_IsShownOnSite()
        {
            using var client = await LoggedInClientAsync();
            using var response = await client.PostMultipartAsync("/Admin/About", "/Admin/About", new Dictionary<string, string>
            {
                ["AboutTitle"] = "About Me Test",
                ["AboutDescription"] = "Updated description from test.",
                ["AboutAddress"] = "Istanbul, Türkiye"
            }, "imageFile", "photo.png", TestFiles.Png, "image/png");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

            var home = await client.GetOkAsync("/");
            Assert.Contains("About Me Test", home);
            Assert.Contains("Istanbul, Türkiye", home);

            var imageUrl = Regex.Match(home, "src=\"(/uploads/profile/[^\"]+\\.png)\"").Groups[1].Value;
            Assert.False(string.IsNullOrEmpty(imageUrl), "Yüklenen profil fotoğrafı sayfada bulunamadı.");

            using var image = await client.Http.GetAsync(imageUrl);
            Assert.Equal(HttpStatusCode.OK, image.StatusCode);
            Assert.Equal(TestFiles.Png, await image.Content.ReadAsByteArrayAsync());
        }

        [Theory]
        [InlineData("fake.png", "image/png", "FakePng", "Dosya içeriği uzantısıyla uyuşmuyor")]
        [InlineData("vector.svg", "image/svg+xml", "Svg", "Yalnızca JPG, PNG, WEBP veya GIF")]
        public async Task ImageUpload_RejectsDangerousFiles(string fileName, string contentType, string sample, string expectedError)
        {
            using var client = await LoggedInClientAsync();
            var content = sample == "Svg" ? TestFiles.Svg : TestFiles.FakePng;

            using var response = await client.PostMultipartAsync("/Admin/Feature", "/Admin/Feature", new Dictionary<string, string>
            {
                ["FeatureHeader"] = "Header",
                ["FeatureName"] = "Name"
            }, "imageFile", fileName, content, contentType);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(expectedError, await response.Content.ReadAsStringAsync());
            Assert.False(Directory.Exists(Path.Combine(_factory.UploadsRoot, "hero")) &&
                         Directory.EnumerateFiles(Path.Combine(_factory.UploadsRoot, "hero")).Any(),
                "Reddedilen dosya diske yazılmamalı.");
        }

        [Fact]
        public async Task Cv_UploadDownloadAndDelete()
        {
            using var client = await LoggedInClientAsync();

            using (var invalid = await client.PostMultipartAsync("/Admin/Settings/UploadCv", "/Admin/Settings", new Dictionary<string, string>(),
                "cvFile", "cv.pdf", TestFiles.FakePng, "application/pdf"))
            {
                Assert.Equal(HttpStatusCode.Redirect, invalid.StatusCode);
            }
            Assert.Contains("Dosya içeriği uzantısıyla uyuşmuyor", await client.GetOkAsync("/Admin/Settings"));

            using (var upload = await client.PostMultipartAsync("/Admin/Settings/UploadCv", "/Admin/Settings", new Dictionary<string, string>(),
                "cvFile", "my-cv.pdf", TestFiles.Pdf, "application/pdf"))
            {
                Assert.Equal(HttpStatusCode.Redirect, upload.StatusCode);
            }

            Assert.Contains("Download CV", await client.GetOkAsync("/"));

            using (var download = await client.Http.GetAsync("/cv"))
            {
                Assert.Equal(HttpStatusCode.OK, download.StatusCode);
                Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
                Assert.Equal("Nesra_Tekin_CV.pdf", download.Content.Headers.ContentDisposition?.FileNameStar ?? download.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
                Assert.Equal(TestFiles.Pdf, await download.Content.ReadAsByteArrayAsync());
            }

            using (var delete = await client.PostFormAsync("/Admin/Settings/DeleteCv", "/Admin/Settings", new Dictionary<string, string>()))
            {
                Assert.Equal(HttpStatusCode.Redirect, delete.StatusCode);
            }

            var (status, _) = await client.GetAsync("/cv");
            Assert.Equal(HttpStatusCode.NotFound, status);
        }

        [Fact]
        public async Task Settings_SiteUrl_IsUsedForCanonicalAndSitemap()
        {
            using var client = await LoggedInClientAsync();
            var settingsHtml = await client.GetOkAsync("/Admin/Settings");
            Assert.Contains("value=\"Nesra Tekin\"", settingsHtml);

            using (var save = await client.PostFormAsync("/Admin/Settings", "/Admin/Settings", new Dictionary<string, string>
            {
                ["SiteTitle"] = "Test Title | Portfolio",
                ["MetaDescription"] = "Test description",
                ["SiteUrl"] = "https://www.example.test/",
                ["CvDownloadName"] = "Nesra_Tekin_CV.pdf"
            }))
            {
                Assert.Equal(HttpStatusCode.Redirect, save.StatusCode);
            }

            var home = await client.GetOkAsync("/");
            Assert.Contains("<title>Test Title | Portfolio</title>", home);
            Assert.Contains("<link rel=\"canonical\" href=\"https://www.example.test/\"", home);
            Assert.Contains("<loc>https://www.example.test/</loc>", await client.GetOkAsync("/sitemap.xml"));
            Assert.Contains("Sitemap: https://www.example.test/sitemap.xml", await client.GetOkAsync("/robots.txt"));

            // Geri al
            using var restore = await client.PostFormAsync("/Admin/Settings", "/Admin/Settings", new Dictionary<string, string>
            {
                ["SiteTitle"] = "Nesra Tekin",
                ["SiteUrl"] = "",
                ["CvDownloadName"] = "Nesra_Tekin_CV.pdf"
            });
            Assert.Equal(HttpStatusCode.Redirect, restore.StatusCode);
        }

        [Fact]
        public async Task Messages_ListReadUnreadDelete_AndXssIsEncoded()
        {
            using (var visitor = _factory.CreateAppClient())
            using (var sent = await visitor.PostFormAsync("/contact", "/", new Dictionary<string, string>
            {
                ["ContactForm.Name"] = "Xss Visitor",
                ["ContactForm.Email"] = "xss@example.test",
                ["ContactForm.Message"] = "Hello <script>alert('xss')</script> world"
            }, new Dictionary<string, string> { ["X-Requested-With"] = "fetch" }))
            {
                Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
            }

            using var client = await LoggedInClientAsync();
            var list = await client.GetOkAsync("/Admin/Message");
            Assert.Contains("Xss Visitor", list);
            Assert.Contains("Yeni", list);

            var id = int.Parse(Regex.Match(list[list.IndexOf("Xss Visitor", StringComparison.Ordinal)..], "/Admin/Message/Detail/(\\d+)").Groups[1].Value);
            var detail = await client.GetOkAsync($"/Admin/Message/Detail/{id}");
            Assert.Contains("&lt;script&gt;", detail);
            Assert.DoesNotContain("<script>alert('xss')", detail);

            using (var unread = await client.PostFormAsync($"/Admin/Message/MarkUnread/{id}", $"/Admin/Message/Detail/{id}", new Dictionary<string, string>()))
            {
                Assert.Equal(HttpStatusCode.Redirect, unread.StatusCode);
            }

            using (var delete = await client.PostFormAsync($"/Admin/Message/Delete/{id}", "/Admin/Message", new Dictionary<string, string>()))
            {
                Assert.Equal(HttpStatusCode.Redirect, delete.StatusCode);
            }

            Assert.DoesNotContain("Xss Visitor", await client.GetOkAsync("/Admin/Message"));
        }

        [Fact]
        public async Task Portfolio_ExtraImages_AddAndDelete()
        {
            using var client = await LoggedInClientAsync();
            using (var create = await client.PostFormAsync("/Admin/Portfolio/Create", "/Admin/Portfolio/Create", new Dictionary<string, string>
            {
                ["PortfolioName"] = "Gallery Project",
                ["PortfolioStatus"] = "true",
                ["DisplayOrder"] = "2"
            }))
            {
                Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);
            }

            var id = FindEditId(await client.GetOkAsync("/Admin/Portfolio"), "Portfolio", "Gallery Project");

            using (var add = await client.PostMultipartAsync($"/Admin/Portfolio/AddImage/{id}", $"/Admin/Portfolio/Edit/{id}",
                new Dictionary<string, string> { ["caption"] = "Screenshot one", ["displayOrder"] = "1" },
                "file", "shot.png", TestFiles.Png, "image/png"))
            {
                Assert.Equal(HttpStatusCode.Redirect, add.StatusCode);
            }

            var edit = await client.GetOkAsync($"/Admin/Portfolio/Edit/{id}");
            Assert.Contains("Screenshot one", edit);
            Assert.Contains("Screenshot one", await client.GetOkAsync("/")); // galeri verisinde

            var imageId = Regex.Match(edit, "/Admin/Portfolio/DeleteImage\\?imageId=(\\d+)").Groups[1].Value;
            Assert.False(string.IsNullOrEmpty(imageId));

            using (var delete = await client.PostFormAsync($"/Admin/Portfolio/DeleteImage?imageId={imageId}", $"/Admin/Portfolio/Edit/{id}", new Dictionary<string, string>()))
            {
                Assert.Equal(HttpStatusCode.Redirect, delete.StatusCode);
            }

            Assert.DoesNotContain("Screenshot one", await client.GetOkAsync($"/Admin/Portfolio/Edit/{id}"));

            using var deleteProject = await client.PostFormAsync($"/Admin/Portfolio/Delete/{id}", "/Admin/Portfolio", new Dictionary<string, string>());
            Assert.Equal(HttpStatusCode.Redirect, deleteProject.StatusCode);
        }
    }
}
