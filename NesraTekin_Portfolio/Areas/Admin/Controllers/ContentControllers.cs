using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using NesraTekin_Portfolio.Infrastructure;
using System.Linq.Expressions;

namespace NesraTekin_Portfolio.Areas.Admin.Controllers
{
    // ---------------------------------------------------------------------
    // Tek kayıtlı içerikler
    // ---------------------------------------------------------------------

    /// <summary>Hakkımda + kişisel bilgiler + profil fotoğrafı. /Admin/About</summary>
    public class AboutController : SingletonControllerBase<About>
    {
        public AboutController(IAboutService service, IFileStorageService storage) : base(service, storage) { }

        protected override string EntityDisplayName => "Hakkımda bilgileri";
        protected override int GetId(About e) => e.AboutID;

        protected override Expression<Func<About, object>>[] EditableFields => new Expression<Func<About, object>>[]
        {
            x => x.AboutTitle, x => x.AboutDescription, x => x.AboutAge, x => x.AboutMail,
            x => x.AboutPhone, x => x.AboutAddress, x => x.AboutImageUrl
        };

        protected override ImageField<About> Image =>
            new(nameof(About.AboutImageUrl), "profile", x => x.AboutImageUrl, (x, v) => x.AboutImageUrl = v);
    }

    /// <summary>Ana sayfa karşılama (hero) alanı. /Admin/Feature</summary>
    public class FeatureController : SingletonControllerBase<Feature>
    {
        public FeatureController(IFeatureService service, IFileStorageService storage) : base(service, storage) { }

        protected override string EntityDisplayName => "Karşılama alanı";
        protected override int GetId(Feature e) => e.FeatureID;

        protected override Expression<Func<Feature, object>>[] EditableFields => new Expression<Func<Feature, object>>[]
        {
            x => x.FeatureHeader, x => x.FeatureName, x => x.FeatureTitle, x => x.FeatureImageUrl
        };

        protected override ImageField<Feature> Image =>
            new(nameof(Feature.FeatureImageUrl), "hero", x => x.FeatureImageUrl, (x, v) => x.FeatureImageUrl = v);
    }

    /// <summary>İletişim bölümü bilgileri. /Admin/Contact</summary>
    public class ContactController : SingletonControllerBase<Contact>
    {
        public ContactController(IContactService service, IFileStorageService storage) : base(service, storage) { }

        protected override string EntityDisplayName => "İletişim bilgileri";
        protected override int GetId(Contact e) => e.ContactID;

        protected override Expression<Func<Contact, object>>[] EditableFields => new Expression<Func<Contact, object>>[]
        {
            x => x.ContactTitle, x => x.ContactDescription, x => x.ContactMail, x => x.ContactPhone, x => x.ContactLocation
        };
    }

    // ---------------------------------------------------------------------
    // Liste tipindeki içerikler
    // ---------------------------------------------------------------------

    public class ExperienceController : CrudControllerBase<Experience>
    {
        public ExperienceController(IExperienceService service, IFileStorageService storage) : base(service, storage) { }

        protected override string EntityDisplayName => "Deneyim";

        protected override Expression<Func<Experience, object>>[] EditableFields => new Expression<Func<Experience, object>>[]
        {
            x => x.ExperienceTitle, x => x.ExperienceCompany, x => x.ExperienceDate,
            x => x.ExperienceDescription, x => x.ExperienceImageUrl, x => x.DisplayOrder
        };

        protected override ImageField<Experience> Image =>
            new(nameof(Experience.ExperienceImageUrl), "experience", x => x.ExperienceImageUrl, (x, v) => x.ExperienceImageUrl = v);
    }

    public class EducationController : CrudControllerBase<Education>
    {
        public EducationController(IEducationService service, IFileStorageService storage) : base(service, storage) { }

        protected override string EntityDisplayName => "Eğitim bilgisi";

        protected override Expression<Func<Education, object>>[] EditableFields => new Expression<Func<Education, object>>[]
        {
            x => x.School, x => x.Degree, x => x.Period, x => x.Description, x => x.DisplayOrder
        };
    }

    public class SkillController : CrudControllerBase<Skill>
    {
        public SkillController(ISkillService service, IFileStorageService storage) : base(service, storage) { }

        protected override string EntityDisplayName => "Yetenek";

        protected override Expression<Func<Skill, object>>[] EditableFields => new Expression<Func<Skill, object>>[]
        {
            x => x.SkillTitle, x => x.SkillValue, x => x.SkillCategory, x => x.DisplayOrder
        };

        protected override Skill CreateNew() => new() { SkillValue = 80 };
    }

    public class CertificateController : CrudControllerBase<Certificate>
    {
        public CertificateController(ICertificateService service, IFileStorageService storage) : base(service, storage) { }

        protected override string EntityDisplayName => "Sertifika";

        protected override Expression<Func<Certificate, object>>[] EditableFields => new Expression<Func<Certificate, object>>[]
        {
            x => x.Name, x => x.Issuer, x => x.IssueDate, x => x.CredentialUrl, x => x.ImageUrl, x => x.DisplayOrder
        };

        protected override ImageField<Certificate> Image =>
            new(nameof(Certificate.ImageUrl), "certificates", x => x.ImageUrl, (x, v) => x.ImageUrl = v);
    }

    public class ServiceController : CrudControllerBase<Service>
    {
        public ServiceController(IServiceService service, IFileStorageService storage) : base(service, storage) { }

        protected override string EntityDisplayName => "Hizmet";

        protected override Expression<Func<Service, object>>[] EditableFields => new Expression<Func<Service, object>>[]
        {
            x => x.ServiceTitle, x => x.ServiceDescription, x => x.ServiceImageUrl, x => x.DisplayOrder
        };

        protected override ImageField<Service> Image =>
            new(nameof(EntityLayer.Concrete.Service.ServiceImageUrl), "services", x => x.ServiceImageUrl, (x, v) => x.ServiceImageUrl = v);
    }

    public class TestimonialController : CrudControllerBase<Testimonial>
    {
        public TestimonialController(ITestimonialService service, IFileStorageService storage) : base(service, storage) { }

        protected override string EntityDisplayName => "Referans";

        protected override Expression<Func<Testimonial, object>>[] EditableFields => new Expression<Func<Testimonial, object>>[]
        {
            x => x.TestimonialClientName, x => x.TestimonialTitle, x => x.TestimonialCompany,
            x => x.TestimonialComment, x => x.TestimonialImageUrl, x => x.DisplayOrder
        };

        protected override ImageField<Testimonial> Image =>
            new(nameof(Testimonial.TestimonialImageUrl), "testimonials", x => x.TestimonialImageUrl, (x, v) => x.TestimonialImageUrl = v);
    }

    public class SocialMediaController : CrudControllerBase<SocialMedia>
    {
        public SocialMediaController(ISocialMediaService service, IFileStorageService storage) : base(service, storage) { }

        protected override string EntityDisplayName => "Sosyal medya bağlantısı";

        protected override Expression<Func<SocialMedia, object>>[] EditableFields => new Expression<Func<SocialMedia, object>>[]
        {
            x => x.SocialMediaName, x => x.SocialMediaUrl, x => x.SocialMediaIcon, x => x.SocialMediaStatus, x => x.DisplayOrder
        };

        protected override SocialMedia CreateNew() => new() { SocialMediaStatus = true };
    }
}
