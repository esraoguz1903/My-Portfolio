using My_Portfolio.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace My_Portfolio.Controllers
{
    public class HomePortfolioController : Controller
    {
        // GET: HomePortfolio
        Context c = new Context();
        public ActionResult HomePage()
        {
            var degerler = c.Homes.ToList();
            return View(degerler);
        }
    }
}