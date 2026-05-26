using My_Portfolio.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace My_Portfolio.Controllers
{
    public class PortfolioController : Controller
    {
        // GET: Portfolio
        Context c = new Context();
        public ActionResult PortfolioPage()
        {
            var projeler = c.Portfolios.ToList();
            return View(projeler);
        }

        public ActionResult PortfolioDetails(int id)
        {
            var projedetay = c.PortfolioDetails.Include("Portfolio.ProjectType").Where(x => x.PortfolioId == id).ToList();
            return View(projedetay);
        }

        public PartialViewResult PortflioImage(int id)
        {
            var resimler = c.PortfolioDetailImages.Where(x => x.PortfolioId == id).ToList();
            return PartialView(resimler);
        }
    }
}