using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Concrete
{
    /// <summary>
    /// Sitenin ilk açılışta boş görünmemesi için gereken başlangıç verileri.
    /// Bu veriler yalnızca migration ilk uygulandığında eklenir; sonradan admin
    /// panelinden yapılan değişikliklerin üzerine YAZILMAZ.
    /// Admin kullanıcısı burada oluşturulmaz (şifre kaynak koda yazılmaz);
    /// bkz. NesraTekin_Portfolio/Infrastructure/AdminSeeder.cs
    /// </summary>
    internal static class SeedData
    {
        private static readonly DateTime SeedDate = new(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc);

        public static void Apply(ModelBuilder builder)
        {
            builder.Entity<SiteSetting>().HasData(new SiteSetting
            {
                SiteSettingID = 1,
                SiteTitle = "Nesra Tekin | Web & Mobile Application Developer",
                MetaDescription = "Portfolio of Nesra Tekin, web and mobile application developer: projects, skills, experience and contact information.",
                MetaKeywords = "Nesra Tekin, web developer, mobile application developer, ASP.NET Core, portfolio",
                JobTitle = "Web & Mobile Application Developer",
                FooterText = "Web Developer & Mobile Application Developer",
                ServicesIntro = "I build reliable, maintainable web and mobile applications, from database design to user interface.",
                SkillsIntro = "I am a quick learner and specialize in the skills required for web application development and product design.",
                OgImageUrl = "/Template/images/nesra.jpeg",
                CvDownloadName = "Nesra_Tekin_CV.pdf",
                UpdatedAt = SeedDate
            });

            builder.Entity<Feature>().HasData(new Feature
            {
                FeatureID = 1,
                FeatureHeader = "I'm Nesra Tekin",
                FeatureName = "Nesra Tekin",
                FeatureTitle = "Web Developer & Mobile Application Developer",
                FeatureImageUrl = "/Template/images/illustrations/1695222229564-removebg-preview.png"
            });

            builder.Entity<About>().HasData(new About
            {
                AboutID = 1,
                AboutTitle = "About Me",
                AboutDescription = "I am Nesra Tekin, a web and mobile application developer. You can update this text, your contact details and your profile photo from the admin panel.",
                AboutImageUrl = "/Template/images/nesra.jpeg"
            });

            builder.Entity<Contact>().HasData(new Contact
            {
                ContactID = 1,
                ContactTitle = "Let's work together",
                ContactDescription = "Feel free to reach out using the form or the contact details below."
            });

            builder.Entity<SocialMedia>().HasData(
                new SocialMedia { SocialMediaID = 1, SocialMediaName = "GitHub", SocialMediaUrl = "https://github.com/nesratekin", SocialMediaIcon = "fab fa-github", SocialMediaStatus = true, DisplayOrder = 1 },
                new SocialMedia { SocialMediaID = 2, SocialMediaName = "LinkedIn", SocialMediaUrl = "https://tr.linkedin.com/in/nesra-tekin-60a404259", SocialMediaIcon = "fab fa-linkedin", SocialMediaStatus = true, DisplayOrder = 2 },
                new SocialMedia { SocialMediaID = 3, SocialMediaName = "Instagram", SocialMediaUrl = "https://www.instagram.com/nesra.tekin", SocialMediaIcon = "fab fa-instagram", SocialMediaStatus = true, DisplayOrder = 3 });
        }
    }
}
