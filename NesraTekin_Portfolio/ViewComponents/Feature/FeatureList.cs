using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace NesraTekin_Portfolio.ViewComponents.Feature
{
    public class FeatureList : ViewComponent
    {
        FeatureManager FeatureManager = new FeatureManager(new EfFeatureDal());
        public IViewComponentResult Invoke()
        {
            var value = FeatureManager.TGetList();
            return View(value);
        }
    }
}
