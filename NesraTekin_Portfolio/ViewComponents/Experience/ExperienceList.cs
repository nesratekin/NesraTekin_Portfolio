using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace NesraTekin_Portfolio.ViewComponents.Experience
{
    public class ExperienceList : ViewComponent
    {
        ExperienceManager ExperienceManager = new ExperienceManager(new EfExperienceDal());
        public IViewComponentResult Invoke() 
        {
            var value = ExperienceManager.TGetList();
            return View(value); 
        }
    }
}
