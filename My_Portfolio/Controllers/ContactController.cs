using My_Portfolio.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace My_Portfolio.Controllers
{
    public class ContactController : Controller
    {
        // GET: Contact
        Context c = new Context();
        [HttpGet]
        public ActionResult ContactPage()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ContactPage(Contact contact)
        {
            contact.SentDate = DateTime.Now; // Gönderim tarihini şu anki zaman olarak ayarla
            c.Contacts.Add(contact);
            c.SaveChanges();
            TempData["SuccessMessage"] = "Mesajınız başarıyla gönderildi. Teşekkür ederiz!";
            return RedirectToAction("ContactPage");
        }

        public PartialViewResult ContactInfo()
        {
            var degerler = c.ContactInfoes.ToList();
            return PartialView(degerler);
        }
    }
}