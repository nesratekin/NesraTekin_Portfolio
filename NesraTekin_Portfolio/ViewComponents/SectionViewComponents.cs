using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using NesraTekin_Portfolio.Infrastructure;
using NesraTekin_Portfolio.Models;

namespace NesraTekin_Portfolio.ViewComponents
{
    // Ana sayfadaki her bölüm bir ViewComponent'tir (Views/Shared/Components/{Ad}/Default.cshtml).
    // İçeriği olmayan bölümler hiç render edilmez.

    public class FeatureList : ViewComponent
    {
        private readonly IFeatureService _featureService;
        private readonly ISiteContextProvider _site;

        public FeatureList(IFeatureService featureService, ISiteContextProvider site)
        {
            _featureService = featureService;
            _site = site;
        }

        public IViewComponentResult Invoke()
        {
            var feature = _featureService.TGetFirst();
            if (feature == null) return Content(string.Empty);
            return View(new HeroViewModel { Feature = feature, SocialLinks = _site.Get().SocialLinks });
        }
    }

    public class AboutList : ViewComponent
    {
        private readonly IAboutService _aboutService;
        private readonly ISiteContextProvider _site;

        public AboutList(IAboutService aboutService, ISiteContextProvider site)
        {
            _aboutService = aboutService;
            _site = site;
        }

        public IViewComponentResult Invoke()
        {
            var about = _aboutService.TGetFirst();
            if (about == null) return Content(string.Empty);
            return View(new AboutViewModel { About = about, HasCv = _site.Get().HasCv });
        }
    }

    public class ServiceList : ViewComponent
    {
        private readonly IServiceService _serviceService;
        private readonly ISiteContextProvider _site;

        public ServiceList(IServiceService serviceService, ISiteContextProvider site)
        {
            _serviceService = serviceService;
            _site = site;
        }

        public IViewComponentResult Invoke()
        {
            var services = _serviceService.TGetList();
            if (services.Count == 0) return Content(string.Empty);
            return View(new ServiceSectionViewModel { Intro = _site.Get().Settings.ServicesIntro, Services = services });
        }
    }

    public class SkillList : ViewComponent
    {
        private readonly ISkillService _skillService;
        private readonly ISiteContextProvider _site;

        public SkillList(ISkillService skillService, ISiteContextProvider site)
        {
            _skillService = skillService;
            _site = site;
        }

        public IViewComponentResult Invoke()
        {
            var skills = _skillService.TGetList();
            if (skills.Count == 0) return Content(string.Empty);

            // Kategoriler ilk görüldükleri sırayla (DisplayOrder) listelenir.
            var groups = skills
                .GroupBy(s => string.IsNullOrWhiteSpace(s.SkillCategory) ? null : s.SkillCategory.Trim())
                .Select(g => new SkillGroupViewModel { Category = g.Key, Skills = g.ToList() })
                .ToList();

            return View(new SkillSectionViewModel { Intro = _site.Get().Settings.SkillsIntro, Groups = groups });
        }
    }

    public class PortfolioList : ViewComponent
    {
        private readonly IPortfolioService _portfolioService;

        public PortfolioList(IPortfolioService portfolioService) => _portfolioService = portfolioService;

        public IViewComponentResult Invoke()
        {
            var projects = _portfolioService.TGetVisibleWithImages();
            return projects.Count == 0 ? Content(string.Empty) : View(projects);
        }
    }

    public class ExperienceList : ViewComponent
    {
        private readonly IExperienceService _experienceService;

        public ExperienceList(IExperienceService experienceService) => _experienceService = experienceService;

        public IViewComponentResult Invoke()
        {
            var items = _experienceService.TGetList();
            return items.Count == 0 ? Content(string.Empty) : View(items);
        }
    }

    public class EducationList : ViewComponent
    {
        private readonly IEducationService _educationService;

        public EducationList(IEducationService educationService) => _educationService = educationService;

        public IViewComponentResult Invoke()
        {
            var items = _educationService.TGetList();
            return items.Count == 0 ? Content(string.Empty) : View(items);
        }
    }

    public class CertificateList : ViewComponent
    {
        private readonly ICertificateService _certificateService;

        public CertificateList(ICertificateService certificateService) => _certificateService = certificateService;

        public IViewComponentResult Invoke()
        {
            var items = _certificateService.TGetList();
            return items.Count == 0 ? Content(string.Empty) : View(items);
        }
    }

    public class TestimonialList : ViewComponent
    {
        private readonly ITestimonialService _testimonialService;

        public TestimonialList(ITestimonialService testimonialService) => _testimonialService = testimonialService;

        public IViewComponentResult Invoke()
        {
            var items = _testimonialService.TGetList();
            return items.Count == 0 ? Content(string.Empty) : View(items);
        }
    }

    public class ContactList : ViewComponent
    {
        private readonly IContactService _contactService;

        public ContactList(IContactService contactService) => _contactService = contactService;

        public IViewComponentResult Invoke() =>
            View(new ContactSectionViewModel { Info = _contactService.TGetFirst() });
    }
}
