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
            var degerler = c.Comments.Where(x => x.IsApproved).ToList();
            return PartialView(degerler);
        }

        [HttpPost]
        public ActionResult MakeComment(Comment p)
        {
            p.IsApproved = false;
            c.Comments.Add(p);
            c.SaveChanges();
            TempData["CommentSuccess"] = "Yorumunuz başarıyla alındı. Yönetici onayından sonra yayınlanacaktır.";
            return RedirectToAction("AboutPage");
        }
    }
}