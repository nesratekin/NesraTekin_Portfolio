using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace NesraTekin_Portfolio.ViewComponents.Portfolio
{
    public class PortfolioList : ViewComponent
    {
        PortfolioManager PortfolioManager = new PortfolioManager(new EfPortfolioDal());
        public IViewComponentResult Invoke() 
        {
            var value = PortfolioManager.TGetList();
            return View(value); 
        }
    }
}
