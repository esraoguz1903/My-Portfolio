using My_Portfolio.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace My_Portfolio.Controllers
{
    public class ResumeController : Controller
    {
        // GET: Resume
        Context c = new Context();
        public ActionResult ResumePage()
        {
            return View();
        }

        public PartialViewResult Experience()
        {
            var deneyimlerim = c.Experiences.ToList();
            return PartialView(deneyimlerim);
        }
        public PartialViewResult Education()
        {
            var egitimlerim = c.Educations.ToList();
            return PartialView(egitimlerim);
        }
        public PartialViewResult Skill()
        {
            var yeteneklerim = c.Skills.ToList();
            return PartialView(yeteneklerim);
        }
        public PartialViewResult Certificate()
        {
            var sertifikalarim = c.Certificates.ToList();
            return PartialView(sertifikalarim);
        }
    }
}