using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace NesraTekin_Portfolio.ViewComponents.Service
{
    public class ServiceList : ViewComponent
    {
        ServiceManager ServiceManager = new ServiceManager(new EfServiceDal());
        public IViewComponentResult Invoke() 
        {
            var value = ServiceManager.TGetList();
            return View(value); 
        }
    }
}
