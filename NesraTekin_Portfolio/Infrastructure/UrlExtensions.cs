namespace NesraTekin_Portfolio.Infrastructure
{
    public static class UrlExtensions
    {
        /// <summary>
        /// Sitenin kök adresi. Admin → Site Ayarları → "Site adresi" doluysa o kullanılır
        /// (domain alındıktan sonra doldurulmalı), boşsa isteğin geldiği adres kullanılır.
        /// </summary>
        public static string GetSiteBaseUrl(this HttpRequest request, SiteContext site)
        {
            var configured = site?.Settings?.SiteUrl;
            if (!string.IsNullOrWhiteSpace(configured))
            {
                return configured.TrimEnd('/');
            }

            return $"{request.Scheme}://{request.Host}{request.PathBase}".TrimEnd('/');
        }

        /// <summary>Göreli bir yolu (/uploads/a.jpg) mutlak URL'ye çevirir; zaten mutlaksa aynen döner.</summary>
        public static string ToAbsoluteUrl(this HttpRequest request, SiteContext site, string pathOrUrl)
        {
            if (string.IsNullOrWhiteSpace(pathOrUrl))
            {
                return null;
            }

            if (Uri.TryCreate(pathOrUrl, UriKind.Absolute, out var absolute) &&
                (absolute.Scheme == Uri.UriSchemeHttps || absolute.Scheme == Uri.UriSchemeHttp))
            {
                return pathOrUrl;
            }

            return request.GetSiteBaseUrl(site) + "/" + pathOrUrl.TrimStart('~', '/');
        }

        /// <summary>Adminden girilen görsel adresinin güvenli olup olmadığını kontrol eder (site içi yol veya http/https).</summary>
        public static bool IsSafeImageUrl(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }

            if (value.StartsWith('/') && !value.StartsWith("//") && !value.Contains('\\'))
            {
                return true;
            }

            return Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
                   (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
        }
    }
}
