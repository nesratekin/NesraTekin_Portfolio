using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace NesraTekin_Portfolio.ViewComponents.Skill
{
    public class SkillList : ViewComponent
    {
        SkillManager SkillManager = new SkillManager(new EfSkillDal());
        public IViewComponentResult Invoke() 
        {
            var value = SkillManager.TGetList();
            return View(value); 
        }
    }
}
