using EntityLayer.Concrete;

namespace NesraTekin_Portfolio.Models
{
    public class HeroViewModel
    {
        public Feature Feature { get; init; }
        public IReadOnlyList<SocialMedia> SocialLinks { get; init; }
    }

    public class AboutViewModel
    {
        public About About { get; init; }
        public bool HasCv { get; init; }
    }

    public class SkillGroupViewModel
    {
        public string Category { get; init; }
        public IReadOnlyList<Skill> Skills { get; init; }
    }

    public class SkillSectionViewModel
    {
        public string Intro { get; init; }
        public IReadOnlyList<SkillGroupViewModel> Groups { get; init; }
    }

    public class ServiceSectionViewModel
    {
        public string Intro { get; init; }
        public IReadOnlyList<Service> Services { get; init; }
    }

    public class ContactSectionViewModel
    {
        public Contact Info { get; init; }
        public ContactFormModel ContactForm { get; init; } = new();
    }
}
