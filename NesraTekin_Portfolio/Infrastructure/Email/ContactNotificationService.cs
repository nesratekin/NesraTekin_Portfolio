using System.Text;
using System.Threading.Channels;
using EntityLayer.Concrete;
using Microsoft.Extensions.Options;

namespace NesraTekin_Portfolio.Infrastructure.Email
{
    /// <summary>Bildirimi gönderilecek iletişim mesajının özeti.</summary>
    public sealed record ContactNotification(int MessageId, string Name, string Email, string Subject, string Content, DateTime DateUtc, string AdminUrl);

    public interface IContactNotificationQueue
    {
        /// <summary>Bildirimi kuyruğa ekler; ziyaretçinin isteğini bekletmez. Kuyruk doluysa false döner.</summary>
        bool TryEnqueue(ContactNotification notification);
    }

    /// <summary>
    /// Yeni iletişim mesajlarını arka planda e-postayla bildirir.
    /// Mesaj önce veritabanına kaydedilir; e-posta gönderilemese bile mesaj kaybolmaz ve admin panelinde görünür.
    /// </summary>
    public sealed class ContactNotificationService : BackgroundService, IContactNotificationQueue
    {
        // Rate limit zaten olduğu için küçük bir kuyruk yeterli; taşarsa yeni bildirimler atlanır (mesajlar yine kaydedilir).
        private readonly Channel<ContactNotification> _channel = Channel.CreateBounded<ContactNotification>(
            new BoundedChannelOptions(100) { FullMode = BoundedChannelFullMode.DropWrite, SingleReader = true });

        private readonly IEmailSender _sender;
        private readonly IOptionsMonitor<EmailOptions> _options;
        private readonly ILogger<ContactNotificationService> _logger;

        public ContactNotificationService(IEmailSender sender, IOptionsMonitor<EmailOptions> options, ILogger<ContactNotificationService> logger)
        {
            _sender = sender;
            _options = options;
            _logger = logger;
        }

        public bool TryEnqueue(ContactNotification notification)
        {
            if (!_options.CurrentValue.IsConfigured)
            {
                return false;
            }

            var queued = _channel.Writer.TryWrite(notification);
            if (!queued)
            {
                _logger.LogWarning("E-posta bildirim kuyruğu dolu; mesaj #{Id} için bildirim gönderilmeyecek.", notification.MessageId);
            }

            return queued;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var options = _options.CurrentValue;
            if (options.IsConfigured)
            {
                _logger.LogInformation("Yeni mesaj bildirimleri {To} adresine gönderilecek ({Host}:{Port}).",
                    options.NotificationTo, options.SmtpHost, options.SmtpPort);
            }
            else
            {
                _logger.LogWarning("E-posta bildirimi devre dışı: {Reason}", options.MissingSettingDescription());
            }

            await foreach (var notification in _channel.Reader.ReadAllAsync(stoppingToken))
            {
                await SendWithRetryAsync(notification, stoppingToken);
            }
        }

        private async Task SendWithRetryAsync(ContactNotification notification, CancellationToken stoppingToken)
        {
            const int maxAttempts = 3;
            for (var attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    await _sender.SendAsync(Build(notification, _options.CurrentValue), stoppingToken);
                    _logger.LogInformation("Mesaj #{Id} için e-posta bildirimi gönderildi.", notification.MessageId);
                    return;
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Mesaj #{Id} için e-posta bildirimi gönderilemedi (deneme {Attempt}/{Max}): {Reason}",
                        notification.MessageId, attempt, maxAttempts, EmailErrorExplainer.Explain(ex, _options.CurrentValue));
                    if (attempt < maxAttempts)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(10 * attempt), stoppingToken);
                    }
                }
            }
        }

        internal static EmailMessage Build(ContactNotification n, EmailOptions options)
        {
            var subject = string.IsNullOrWhiteSpace(n.Subject)
                ? $"[Portfolyo] Yeni mesaj: {n.Name}"
                : $"[Portfolyo] Yeni mesaj: {n.Subject}";

            var body = new StringBuilder()
                .AppendLine("Portfolyo sitenizin iletişim formundan yeni bir mesaj geldi.")
                .AppendLine()
                .AppendLine($"Gönderen : {n.Name}")
                .AppendLine($"E-posta  : {n.Email}")
                .AppendLine($"Konu     : {(string.IsNullOrWhiteSpace(n.Subject) ? "-" : n.Subject)}")
                .AppendLine($"Tarih    : {TimeDisplay.Format(n.DateUtc)} (Türkiye saati)")
                .AppendLine()
                .AppendLine("Mesaj:")
                .AppendLine("------------------------------------------------------------")
                .AppendLine(n.Content)
                .AppendLine("------------------------------------------------------------")
                .AppendLine()
                .AppendLine("Bu e-postayı yanıtladığınızda yanıtınız doğrudan gönderene gider.");

            if (!string.IsNullOrWhiteSpace(n.AdminUrl))
            {
                body.AppendLine($"Admin panelinde görüntüle: {n.AdminUrl}");
            }

            return new EmailMessage(options.NotificationTo, subject, body.ToString(), n.Email, n.Name);
        }
    }
}
