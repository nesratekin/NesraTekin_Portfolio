namespace NesraTekin_Portfolio.Tests
{
    /// <summary>Yeni iletişim mesajı e-posta bildirimi ve admin test e-postası.</summary>
    public class EmailNotificationTests : IClassFixture<PortfolioAppFactory>
    {
        private readonly PortfolioAppFactory _factory;

        public EmailNotificationTests(PortfolioAppFactory factory) => _factory = factory;

        [Fact]
        public async Task ContactMessage_SendsNotification_WithReplyToVisitor()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.PostFormAsync("/contact", "/", new Dictionary<string, string>
            {
                ["ContactForm.Name"] = "Ayşe Ziyaretçi",
                ["ContactForm.Email"] = "ayse@example.test",
                ["ContactForm.Subject"] = "İş teklifi",
                ["ContactForm.Message"] = "Merhaba, bir proje için sizinle görüşmek istiyorum."
            }, new Dictionary<string, string> { ["X-Requested-With"] = "fetch" });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var mail = await _factory.EmailSender.WaitForAsync(m => m.TextBody.Contains("bir proje için sizinle görüşmek"));
            Assert.NotNull(mail);
            Assert.Equal(PortfolioAppFactory.NotificationEmail, mail.To);
            Assert.Equal("[Portfolyo] Yeni mesaj: İş teklifi", mail.Subject);
            Assert.Equal("ayse@example.test", mail.ReplyToAddress);
            Assert.Contains("Ayşe Ziyaretçi", mail.TextBody);
            Assert.Matches(@"/Admin/Message/Detail/\d+", mail.TextBody);
        }

        [Fact]
        public async Task SpamHoneypot_DoesNotSendNotification()
        {
            using var client = _factory.CreateAppClient();
            using var response = await client.PostFormAsync("/contact", "/", new Dictionary<string, string>
            {
                ["ContactForm.Name"] = "Spam Bot",
                ["ContactForm.Email"] = "bot@example.test",
                ["ContactForm.Message"] = "Buy cheap things now, honeypot test message.",
                ["ContactForm.Website"] = "http://spam.example"
            }, new Dictionary<string, string> { ["X-Requested-With"] = "fetch" });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            await Task.Delay(500);
            Assert.DoesNotContain(_factory.EmailSender.Sent, m => m.TextBody.Contains("honeypot test message"));
        }

        [Fact]
        public void SmtpErrors_AreExplainedInTurkish()
        {
            var options = new NesraTekin_Portfolio.Infrastructure.Email.EmailOptions { NotificationTo = "someone@icloud.com", Password = "x" };

            var mailbox = NesraTekin_Portfolio.Infrastructure.Email.EmailErrorExplainer.Explain(
                new MailKit.Security.AuthenticationException("550: 5.1.1 Mailbox does not exist"), options);
            Assert.Contains("someone@icloud.com", mailbox);
            Assert.Contains("posta kutusu bulamadı", mailbox);

            var password = NesraTekin_Portfolio.Infrastructure.Email.EmailErrorExplainer.Explain(
                new MailKit.Security.AuthenticationException("535: 5.7.8 Authentication failed"), options);
            Assert.Contains("uygulamaya özel şifre", password);
        }

        [Fact]
        public async Task Admin_SendTestEmail_Works()
        {
            using var client = _factory.CreateAppClient();
            await client.LoginAsync(PortfolioAppFactory.AdminEmail, _factory.AdminPassword);

            var settings = await client.GetOkAsync("/Admin/Settings");
            Assert.Contains(PortfolioAppFactory.NotificationEmail, settings);
            Assert.Contains("Test e-postası gönder", settings);

            using var response = await client.PostFormAsync("/Admin/Settings/SendTestEmail", "/Admin/Settings", new Dictionary<string, string>());
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

            Assert.Contains(_factory.EmailSender.Sent, m => m.Subject == "[Portfolyo] Test e-postası" && m.To == PortfolioAppFactory.NotificationEmail);
            Assert.Contains("Test e-postası notify@example.test adresine gönderildi", await client.GetOkAsync("/Admin/Settings"));
        }
    }
}
