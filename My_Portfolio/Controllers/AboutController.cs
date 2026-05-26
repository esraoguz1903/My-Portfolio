using My_Portfolio.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace My_Portfolio.Controllers
{
    public class AboutController : Controller
    {
        // GET: About
        Context c = new Context();
        public ActionResult AboutPage()
        {
            var degerler = c.Abouts.ToList();
            return View(degerler);
        }

        public PartialViewResult Comment()
        {
            var degerler = c.Comments.ToList();
            return PartialView(degerler);
        }
    }
}