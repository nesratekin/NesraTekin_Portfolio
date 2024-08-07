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
    public class ServiceController : Controller
    {
        ServiceManager ServiceConManager = new ServiceManager(new EfServiceDal());
        public IActionResult Index()
        {
            var value = ServiceConManager.TGetList();
            return View(value);
        }
        [HttpGet]
        public IActionResult AddService()
        {

            return View();
        }
        [HttpPost]
        public IActionResult AddService(Service service)
        {
            ServiceConManager.TAdd(service);
            return RedirectToAction("Index");
        }

        public IActionResult DeleteService(int id)
        {
            var value = ServiceConManager.TGetByID(id);
            ServiceConManager.TDelete(value);
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult UpdateService(int id)
        {
            var values = ServiceConManager.TGetByID(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdateService(Service service)
        {
            ServiceConManager.TUpdate(service);
            return RedirectToAction("Index");
        }

    }
}
