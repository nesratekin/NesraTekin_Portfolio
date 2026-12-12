using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.Extensions.Caching.Memory;

namespace NesraTekin_Portfolio.Infrastructure
{
    /// <summary>Her sayfada (layout, SEO, menü, footer) kullanılan ve önbelleğe alınan site bilgileri.</summary>
    public sealed class SiteContext
    {
        public SiteSetting Settings { get; init; }
        public IReadOnlyList<SocialMedia> SocialLinks { get; init; }
        public string OwnerName { get; init; }
        public string ProfileImageUrl { get; init; }

        /// <summary>İçeriği olan bölümler (boş bölümler menüde ve sayfada gösterilmez).</summary>
        public IReadOnlySet<string> Sections { get; init; }

        public bool HasCv => !string.IsNullOrWhiteSpace(Settings?.CvFileUrl);
        public bool Has(string section) => Sections.Contains(section);
    }

    public static class SiteSections
    {
        public const string Services = "services";
        public const string Skills = "skills";
        public const string Portfolio = "portfolio";
        public const string Experience = "experience";
        public const string Education = "education";
        public const string Certificates = "certificates";
        public const string Testimonials = "testimonials";
    }

    public interface ISiteContextProvider
    {
        SiteContext Get();
        void Invalidate();
    }

    /// <summary>
    /// Site bilgilerini 10 dakika bellekte tutar; admin panelinde yapılan her
    /// değişiklikte Invalidate() çağrılarak önbellek anında temizlenir.
    /// </summary>
    public class SiteContextProvider : ISiteContextProvider
    {
        private const string CacheKey = "site-context";

        private readonly IMemoryCache _cache;
        private readonly ISiteSettingService _settings;
        private readonly ISocialMediaService _social;
        private readonly IFeatureService _feature;
        private readonly IAboutService _about;
        private readonly IServiceService _services;
        private readonly ISkillService _skills;
        private readonly IPortfolioService _portfolio;
        private readonly IExperienceService _experience;
        private readonly IEducationService _education;
        private readonly ICertificateService _certificates;
        private readonly ITestimonialService _testimonials;

        public SiteContextProvider(IMemoryCache cache, ISiteSettingService settings, ISocialMediaService social,
            IFeatureService feature, IAboutService about, IServiceService services, ISkillService skills,
            IPortfolioService portfolio, IExperienceService experience, IEducationService education,
            ICertificateService certificates, ITestimonialService testimonials)
        {
            _cache = cache;
            _settings = settings;
            _social = social;
            _feature = feature;
            _about = about;
            _services = services;
            _skills = skills;
            _portfolio = portfolio;
            _experience = experience;
            _education = education;
            _certificates = certificates;
            _testimonials = testimonials;
        }

        public SiteContext Get() =>
            _cache.GetOrCreate(CacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                return Build();
            });

        public void Invalidate() => _cache.Remove(CacheKey);

        private SiteContext Build()
        {
            var sections = new HashSet<string>();
            void AddIf(bool condition, string name)
            {
                if (condition) sections.Add(name);
            }

            AddIf(_services.TCount() > 0, SiteSections.Services);
            AddIf(_skills.TCount() > 0, SiteSections.Skills);
            AddIf(_portfolio.TCount(x => x.PortfolioStatus) > 0, SiteSections.Portfolio);
            AddIf(_experience.TCount() > 0, SiteSections.Experience);
            AddIf(_education.TCount() > 0, SiteSections.Education);
            AddIf(_certificates.TCount() > 0, SiteSections.Certificates);
            AddIf(_testimonials.TCount() > 0, SiteSections.Testimonials);

            return new SiteContext
            {
                Settings = _settings.TGetOrCreate(),
                SocialLinks = _social.TGetActive(),
                OwnerName = _feature.TGetFirst()?.FeatureName ?? "Portfolio",
                ProfileImageUrl = _about.TGetFirst()?.AboutImageUrl,
                Sections = sections
            };
        }
    }
}
