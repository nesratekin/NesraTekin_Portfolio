using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;
namespace NesraTekin_Portfolio.ViewComponents.About
{
	public class AboutList : ViewComponent
	{
		AboutManager AboutManager = new AboutManager(new EfAboutDal());

		public IViewComponentResult Invoke() 
		{
			var values = AboutManager.TGetList();
			return View(values); 
		}	
	}
}
