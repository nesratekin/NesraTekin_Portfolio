using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NesraTekin_Portfolio.Controllers
{
    public class ContactController : Controller
    {
        ContactManager contactManager = new ContactManager(new EfContactDal());
        public IActionResult Index()
        {
            var value = contactManager.TGetList();
            return View(value);
        }

        [HttpGet]
        public IActionResult UpdateContact(int id)
        {
            var values = contactManager.TGetByID(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdateContact(Contact contact)
        {
            contactManager.TUpdate(contact);
            return RedirectToAction("Index");
        }

    }
}
