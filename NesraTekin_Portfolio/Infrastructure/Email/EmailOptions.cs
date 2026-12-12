namespace NesraTekin_Portfolio.Infrastructure.Email
{
    /// <summary>
    /// SMTP ayarları (appsettings.json → "Email" bölümü).
    /// Şifre (Password) kaynak koda yazılmaz: geliştirmede user-secrets, sunucuda ortam değişkeni
    /// (Email__Password) veya sunucuya özel appsettings.Production.json kullanılır.
    /// </summary>
    public class EmailOptions
    {
        public const string SectionName = "Email";

        /// <summary>false ise hiç e-posta gönderilmez (mesajlar yine kaydedilir).</summary>
        public bool Enabled { get; set; } = true;

        public string SmtpHost { get; set; } = "smtp.mail.me.com";

        public int SmtpPort { get; set; } = 587;

        /// <summary>true: 587 portunda STARTTLS. false: 465 portunda doğrudan SSL.</summary>
        public bool UseStartTls { get; set; } = true;

        /// <summary>SMTP kullanıcı adı. Boşsa NotificationTo kullanılır (iCloud'da kullanıcı adı e-posta adresinin kendisidir).</summary>
        public string Username { get; set; }

        /// <summary>SMTP şifresi. iCloud için "uygulamaya özel şifre" (app-specific password).</summary>
        public string Password { get; set; }

        /// <summary>Gönderen adresi. Boşsa kullanıcı adı kullanılır (iCloud başka bir gönderen adresine izin vermez).</summary>
        public string FromAddress { get; set; }

        public string FromName { get; set; } = "Portfolyo Sitesi";

        /// <summary>Yeni iletişim mesajı bildirimlerinin gideceği adres.</summary>
        public string NotificationTo { get; set; }

        public int TimeoutSeconds { get; set; } = 30;

        public string EffectiveUsername => string.IsNullOrWhiteSpace(Username) ? NotificationTo : Username;

        public string EffectiveFromAddress => string.IsNullOrWhiteSpace(FromAddress) ? EffectiveUsername : FromAddress;

        /// <summary>Gönderim için gerekli tüm bilgiler girilmiş mi?</summary>
        public bool IsConfigured =>
            Enabled &&
            !string.IsNullOrWhiteSpace(SmtpHost) &&
            !string.IsNullOrWhiteSpace(NotificationTo) &&
            !string.IsNullOrWhiteSpace(EffectiveUsername) &&
            !string.IsNullOrWhiteSpace(Password);

        /// <summary>Eksik ayarı insan diliyle açıklar (admin panelinde ve logda gösterilir).</summary>
        public string MissingSettingDescription()
        {
            if (!Enabled) return "E-posta bildirimi kapalı (Email:Enabled = false).";
            if (string.IsNullOrWhiteSpace(SmtpHost)) return "SMTP sunucusu (Email:SmtpHost) girilmemiş.";
            if (string.IsNullOrWhiteSpace(NotificationTo)) return "Bildirim adresi (Email:NotificationTo) girilmemiş.";
            if (string.IsNullOrWhiteSpace(Password)) return "SMTP şifresi (Email:Password) girilmemiş.";
            return null;
        }
    }
}
