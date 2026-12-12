using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using NesraTekin_Portfolio.Areas.Admin.Models;
using NesraTekin_Portfolio.Infrastructure;

namespace NesraTekin_Portfolio.Areas.Admin.Controllers
{
    /// <summary>Admin ana sayfası: içerik özetleri ve son mesajlar. /Admin</summary>
    public class DashboardController : AdminControllerBase
    {
        private readonly IMessageService _messages;
        private readonly IPortfolioService _portfolio;
        private readonly ISkillService _skills;
        private readonly IExperienceService _experience;
        private readonly IEducationService _education;
        private readonly ICertificateService _certificates;
        private readonly ISiteContextProvider _site;

        public DashboardController(IMessageService messages, IPortfolioService portfolio, ISkillService skills,
            IExperienceService experience, IEducationService education, ICertificateService certificates,
            ISiteContextProvider site)
        {
            _messages = messages;
            _portfolio = portfolio;
            _skills = skills;
            _experience = experience;
            _education = education;
            _certificates = certificates;
            _site = site;
        }

        [HttpGet]
        public IActionResult Index() => View(new DashboardViewModel
        {
            TotalMessages = _messages.TCount(),
            UnreadMessages = _messages.TGetUnreadCount(),
            ProjectCount = _portfolio.TCount(),
            SkillCount = _skills.TCount(),
            ExperienceCount = _experience.TCount(),
            EducationCount = _education.TCount(),
            CertificateCount = _certificates.TCount(),
            HasCv = _site.Get().HasCv,
            SiteUrlConfigured = !string.IsNullOrWhiteSpace(_site.Get().Settings.SiteUrl),
            LatestMessages = _messages.TGetNewestFirst(5)
        });
    }
}
