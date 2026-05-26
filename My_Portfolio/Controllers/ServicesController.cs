using My_Portfolio.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace My_Portfolio.Controllers
{
    public class ServicesController : Controller
    {
        // GET: Services
        Context c = new Context();
        public ActionResult ServicesPage()
        {
            var servisler = c.Services.ToList();
            return View(servisler);
        }

    }
}