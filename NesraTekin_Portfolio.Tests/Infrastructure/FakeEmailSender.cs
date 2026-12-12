using System.Collections.Concurrent;
using NesraTekin_Portfolio.Infrastructure.Email;

namespace NesraTekin_Portfolio.Tests.Infrastructure
{
    /// <summary>Testlerde gerçek e-posta göndermek yerine gönderilenleri bellekte toplar.</summary>
    public sealed class FakeEmailSender : IEmailSender
    {
        public ConcurrentQueue<EmailMessage> Sent { get; } = new();

        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            Sent.Enqueue(message);
            return Task.CompletedTask;
        }

        /// <summary>Arka planda gönderilen e-postanın gelmesini bekler (en fazla 5 sn).</summary>
        public async Task<EmailMessage> WaitForAsync(Func<EmailMessage, bool> predicate)
        {
            for (var i = 0; i < 100; i++)
            {
                var match = Sent.FirstOrDefault(predicate);
                if (match != null)
                {
                    return match;
                }

                await Task.Delay(50);
            }

            return null;
        }
    }
}
