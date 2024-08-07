using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace NesraTekin_Portfolio.ViewComponents.SocialMedia
{
    public class SocialMediaList : ViewComponent
    {
        SocialMediaManager SocialMediaManager = new SocialMediaManager(new EfSocialMediaDal());
        public IViewComponentResult Invoke() 
        {
            var value = SocialMediaManager.TGetList();
            return View(value); 
        }
    }
}
