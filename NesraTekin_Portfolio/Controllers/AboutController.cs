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
    public class AboutController : Controller
    {
        AboutManager AboutManager = new AboutManager(new EfAboutDal());
        public IActionResult Index()
        {
            var value = AboutManager.TGetList();
            return View(value);
        }

        [HttpGet]
        public IActionResult UpdateAbout(int id)
        {
            var values = AboutManager.TGetByID(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdateAbout(About about)
        {
            AboutManager.TUpdate(about);
            return RedirectToAction("Index");
        }

    }
}
