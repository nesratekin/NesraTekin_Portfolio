using Microsoft.AspNetCore.Mvc;
using NesraTekin_Portfolio.Infrastructure;
using System.Text;
using System.Xml.Linq;

namespace NesraTekin_Portfolio.Controllers
{
    /// <summary>
    /// robots.txt ve sitemap.xml dinamik üretilir; adresler Site Ayarları'ndaki
    /// "Site adresi" alanından (boşsa isteğin geldiği adresten) alınır.
    /// </summary>
    public class SeoController : Controller
    {
        private readonly ISiteContextProvider _siteContext;

        public SeoController(ISiteContextProvider siteContext)
        {
            _siteContext = siteContext;
        }

        [HttpGet("/robots.txt")]
        [ResponseCache(Duration = 3600)]
        public ContentResult Robots()
        {
            var baseUrl = Request.GetSiteBaseUrl(_siteContext.Get());
            var sb = new StringBuilder()
                .AppendLine("User-agent: *")
                .AppendLine("Allow: /")
                .AppendLine("Disallow: /Admin/")
                .AppendLine("Disallow: /health")
                .AppendLine()
                .AppendLine($"Sitemap: {baseUrl}/sitemap.xml");

            return Content(sb.ToString(), "text/plain", Encoding.UTF8);
        }

        [HttpGet("/sitemap.xml")]
        [ResponseCache(Duration = 3600)]
        public ContentResult Sitemap()
        {
            var site = _siteContext.Get();
            var baseUrl = Request.GetSiteBaseUrl(site);
            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

            var urls = new List<XElement>
            {
                new(ns + "url",
                    new XElement(ns + "loc", baseUrl + "/"),
                    new XElement(ns + "lastmod", site.Settings.UpdatedAt.ToString("yyyy-MM-dd")),
                    new XElement(ns + "changefreq", "monthly"),
                    new XElement(ns + "priority", "1.0"))
            };

            if (site.HasCv)
            {
                urls.Add(new XElement(ns + "url",
                    new XElement(ns + "loc", baseUrl + "/cv"),
                    new XElement(ns + "lastmod", (site.Settings.CvUpdatedAt ?? site.Settings.UpdatedAt).ToString("yyyy-MM-dd")),
                    new XElement(ns + "priority", "0.5")));
            }

            var document = new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement(ns + "urlset", urls));
            return Content(document.Declaration + Environment.NewLine + document.Root, "application/xml", Encoding.UTF8);
        }
    }
}
