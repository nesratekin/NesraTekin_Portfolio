namespace NesraTekin_Portfolio.Infrastructure
{
    /// <summary>
    /// Tüm yanıtlara güvenlik başlıklarını ekler (CSP, clickjacking, MIME sniffing, referrer, izinler).
    /// </summary>
    public class SecurityHeadersMiddleware
    {
        // Harici kaynaklar: yalnızca Google Fonts. Görseller için https (adminden girilen harici URL'ler) ve data: izinli.
        private const string ContentSecurityPolicy =
            "default-src 'self'; " +
            "script-src 'self'; " +
            "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; " +
            "font-src 'self' https://fonts.gstatic.com data:; " +
            "img-src 'self' https: data:; " +
            "connect-src 'self'; " +
            "frame-ancestors 'none'; " +
            "form-action 'self'; " +
            "base-uri 'self'; " +
            "object-src 'none'";

        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers["Content-Security-Policy"] = ContentSecurityPolicy;
                headers["X-Content-Type-Options"] = "nosniff";
                headers["X-Frame-Options"] = "DENY";
                headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=(), usb=()";
                headers["Cross-Origin-Opener-Policy"] = "same-origin";
                headers.Remove("X-Powered-By");
                headers.Remove("Server");
                return Task.CompletedTask;
            });

            return _next(context);
        }
    }
}
