using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace NesraTekin_Portfolio.ViewComponents.Contact
{
    public class ContactList : ViewComponent
    {
        ContactManager ContactManager = new ContactManager(new EfContactDal());
        public IViewComponentResult Invoke() 
        {
            var value = ContactManager.TGetList();
            return View(value); 
        } 
    }
}
