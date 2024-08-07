using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace NesraTekin_Portfolio.ViewComponents.Testimonial
{
    public class TestimonialList : ViewComponent
    {
        TestimonialManager TestimonialManager = new TestimonialManager(new EfTestimonialDal());
        public IViewComponentResult Invoke() 
        {
            var value = TestimonialManager.TGetList();
            return View(value); 
        }
    }
}
