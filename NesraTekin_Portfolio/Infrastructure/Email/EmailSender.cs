using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace NesraTekin_Portfolio.Infrastructure.Email
{
    /// <summary>Gönderilecek e-posta (düz metin).</summary>
    public sealed record EmailMessage(string To, string Subject, string TextBody, string ReplyToAddress = null, string ReplyToName = null);

    public interface IEmailSender
    {
        /// <summary>E-postayı gönderir; hata olursa istisna fırlatır.</summary>
        Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
    }

    /// <summary>MailKit ile SMTP üzerinden gönderim (iCloud, Gmail, Outlook, hosting SMTP'si vb.).</summary>
    public sealed class SmtpEmailSender : IEmailSender
    {
        private readonly IOptionsMonitor<EmailOptions> _options;

        public SmtpEmailSender(IOptionsMonitor<EmailOptions> options) => _options = options;

        public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(message);
            var options = _options.CurrentValue;
            if (!options.IsConfigured)
            {
                throw new InvalidOperationException(options.MissingSettingDescription());
            }

            var mime = new MimeMessage();
            mime.From.Add(new MailboxAddress(options.FromName ?? string.Empty, options.EffectiveFromAddress));
            mime.To.Add(MailboxAddress.Parse(message.To));
            if (!string.IsNullOrWhiteSpace(message.ReplyToAddress) &&
                MailboxAddress.TryParse(message.ReplyToAddress, out var replyTo))
            {
                replyTo.Name = EmailText.SingleLine(message.ReplyToName, 100);
                mime.ReplyTo.Add(replyTo);
            }

            mime.Subject = EmailText.SingleLine(message.Subject, 200);
            mime.Body = new TextPart("plain") { Text = message.TextBody };

            using var client = new SmtpClient { Timeout = options.TimeoutSeconds * 1000 };
            var security = options.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.SslOnConnect;
            await client.ConnectAsync(options.SmtpHost, options.SmtpPort, security, cancellationToken);
            await client.AuthenticateAsync(options.EffectiveUsername, options.Password, cancellationToken);
            await client.SendAsync(new SmtpSendRequest(mime), cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
        }
    }

    /// <summary>Sık görülen SMTP hatalarını admin için anlaşılır Türkçe açıklamaya çevirir.</summary>
    public static class EmailErrorExplainer
    {
        public static string Explain(Exception ex, EmailOptions options)
        {
            var text = ex.ToString();
            if (text.Contains("5.1.1") || text.Contains("Mailbox does not exist", StringComparison.OrdinalIgnoreCase))
            {
                return $"SMTP sunucusu '{options.EffectiveUsername}' adında bir posta kutusu bulamadı. " +
                       "Adresin yazımını kontrol edin; iCloud'da kullanıcı adı, iCloud Mail'in birincil @icloud.com adresi olmalıdır " +
                       "(takma ad / alias kabul edilmez).";
            }

            if (text.Contains("535") || ex is MailKit.Security.AuthenticationException)
            {
                return "Kullanıcı adı veya şifre kabul edilmedi. iCloud için Apple hesap şifresi değil, " +
                       "account.apple.com'dan oluşturulan 'uygulamaya özel şifre' kullanılmalıdır.";
            }

            if (ex is System.Net.Sockets.SocketException || ex is TimeoutException || ex is OperationCanceledException)
            {
                return $"{options.SmtpHost}:{options.SmtpPort} sunucusuna bağlanılamadı (ağ, güvenlik duvarı veya hosting engeli).";
            }

            return ex.Message;
        }
    }

    internal static class EmailText
    {
        /// <summary>Başlık alanları için: satır sonlarını kaldırır (header injection'a karşı) ve kısaltır.</summary>
        public static string SingleLine(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var clean = new string(value.Select(c => char.IsControl(c) ? ' ' : c).ToArray()).Trim();
            return clean.Length > maxLength ? clean[..maxLength] : clean;
        }
    }
}
