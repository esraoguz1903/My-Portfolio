using My_Portfolio.Models.Classes;
using My_Portfolio.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;

namespace My_Portfolio.Controllers
{
    public class AdminController : Controller
    {
        private string SaveImage(HttpPostedFileBase file)
        {
            if (file != null && file.ContentLength > 0)
            {
                var directory = Server.MapPath("~/Content/Uploads/");
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var extension = Path.GetExtension(file.FileName);
                var fileName = Guid.NewGuid().ToString() + extension;
                var path = Path.Combine(directory, fileName);
                file.SaveAs(path);
                return "/Content/Uploads/" + fileName;
            }
            return null;
        }

        // GET: Admin
        Context c = new Context();
        public ActionResult Dashboard()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Hakkimda()
        {
            var degerler = c.Abouts.Find(1);
            return View(degerler);
        }
        [HttpPost]
        public ActionResult Hakkimda(About p, HttpPostedFileBase uploadImage) //About p parametresi viewden gelen değerleri tutuyor. c nesnesi de tablonun içindeki değerleri tutuyor.
        {
            var deger = c.Abouts.Find(p.Id); //deger değişkeni artık viewden gelen değerlerin id sini veritabanından buluyor ve vt de o değerlere ait id yi tutuyor.
            deger.FullName = p.FullName;
            deger.DateOfBirth = p.DateOfBirth;
            deger.Phone = p.Phone;
            deger.Email = p.Email;
            deger.Degree = p.Degree;
            deger.City = p.City;
            deger.Description = p.Description;
            
            var savedPath = SaveImage(uploadImage);
            if (!string.IsNullOrEmpty(savedPath))
            {
                deger.PhotoUrl = savedPath;
            }
            else if (!string.IsNullOrEmpty(p.PhotoUrl))
            {
                deger.PhotoUrl = p.PhotoUrl;
            }

            c.SaveChanges();
            return RedirectToAction("Hakkimda");

        }

        //--------------- ADMİN PANELDE EĞİTİM İŞLEMLERİ ------------------
        [HttpGet]
        public ActionResult Egitim()
        {
            var degerler = c.Educations.ToList();
            return View(degerler);
        }
        [HttpPost]
        public ActionResult EgitimEkle(Education p)
        {
            c.Educations.Add(p);
            c.SaveChanges();
            return RedirectToAction("Egitim");
        }
        
        [HttpPost]
        public ActionResult EgitimGuncelle(Education p)
        {
            var deger = c.Educations.Find(p.Id);
            deger.StartYear = p.StartYear;
            deger.EndYear = p.EndYear;
            deger.SchoolName = p.SchoolName;
            deger.Department = p.Department;
            deger.Gpa = p.Gpa;

            c.SaveChanges();
            return RedirectToAction("Egitim");
        }
        public ActionResult EgitimSil(int id)
        {
            var deger = c.Educations.Find(id);
            c.Educations.Remove(deger);
            c.SaveChanges();
            return RedirectToAction("Egitim");

        }

        //--------------- ADMİN PANELDE DENEYİM İŞLEMLERİ ------------------

        DeneyimRepository deneyimRepository = new DeneyimRepository();
        public ActionResult Deneyim()
        {
            var deneyimlerim = deneyimRepository.Listele();
            return View(deneyimlerim);
        }
        [HttpGet]
        public ActionResult DeneyimEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DeneyimEkle(Experience p)
        {
            deneyimRepository.TAdd(p);
            return RedirectToAction("Deneyim");
        }

        public ActionResult DeneyimSİl(int id)
        {
            Experience experience = deneyimRepository.Find(x => x.Id == id);
            deneyimRepository.TRemove(experience);
            return RedirectToAction("Deneyim");
        }

        [HttpPost]
        public ActionResult DeneyimGuncelle(Experience e)
        {
            Experience ex = deneyimRepository.Find(x =>x.Id == e.Id);
            ex.CompanyName = e.CompanyName;
            ex.Location = e.Location;
            ex.JobTitle = e.JobTitle;
            ex.StartYear = e.StartYear;
            ex.EndYear = e.EndYear;
            ex.Description = e.Description;
            deneyimRepository.TUpdate(ex);

            return RedirectToAction("Deneyim");
        }

        //--------------- ADMİN PANELDE YETENEK İŞLEMLERİ ------------------
        SkillRepository skillRepository = new SkillRepository();
        public ActionResult Yetenek()
        {
            var yeteneklerim = skillRepository.Listele();
            return View(yeteneklerim);
        }

        [HttpPost]
        public ActionResult YetenekEkle(Skill p)
        {
            skillRepository.TAdd(p);
            return RedirectToAction("Yetenek");
        }

        public ActionResult YetenekSil(int id)
        {
            Skill s = skillRepository.Find(x => x.Id == id);
            skillRepository.TRemove(s);
            return RedirectToAction("Yetenek");
        }

        [HttpPost]
        public ActionResult YetenekGuncelle(Skill p)
        {
            Skill s = skillRepository.Find(x => x.Id == p.Id);
            s.SkillName = p.SkillName;
            s.iconClass = p.iconClass;
            skillRepository.TUpdate(s);
            return RedirectToAction("Yetenek");
        }

        //--------------- ADMİN PANELDE SERTİFİKA İŞLEMLERİ ------------------
        CertificateRepository certificateRepository = new CertificateRepository();
        public ActionResult Sertifika()
        {
            var sertifikalar = certificateRepository.Listele();
            return View(sertifikalar);
        }

        [HttpPost]
        public ActionResult SertifikaEkle(Certificate p)
        {
            certificateRepository.TAdd(p);
            return RedirectToAction("Sertifika");
        }

        public ActionResult SertifikaSil(int id)
        {
            Certificate s = certificateRepository.Find(x => x.Id == id);
            certificateRepository.TRemove(s);
            return RedirectToAction("Sertifika");
        }

        [HttpPost]
        public ActionResult SertifikaGuncelle(Certificate p)
        {
            Certificate s = certificateRepository.Find(x => x.Id == p.Id);
            s.Name = p.Name;
            s.Url = p.Url;
            certificateRepository.TUpdate(s);
            return RedirectToAction("Sertifika");
        }

        //--------------- ADMİN PANELDE HİZMETLER İŞLEMLERİ ------------------
        ServiceRepository serviceRepository = new ServiceRepository();
        public ActionResult Hizmetler()
        {
            var hizmetler = serviceRepository.Listele();
            return View(hizmetler);
        }

        [HttpPost]
        public ActionResult HizmetEkle(Service p)
        {
            serviceRepository.TAdd(p);
            return RedirectToAction("Hizmetler");
        }

        public ActionResult HizmetSil(int id)
        {
            Service s = serviceRepository.Find(x => x.Id == id);
            serviceRepository.TRemove(s);
            return RedirectToAction("Hizmetler");
        }

        [HttpPost]
        public ActionResult HizmetGuncelle(Service p)
        {
            Service s = serviceRepository.Find(x => x.Id == p.Id);
            s.Title = p.Title;
            s.Description = p.Description;
            s.IconClass = p.IconClass;
            serviceRepository.TUpdate(s);
            return RedirectToAction("Hizmetler");
        }

        //--------------- ADMİN PANELDE PROJE İŞLEMLERİ ------------------
        ProjectRepository projectRepository = new ProjectRepository();
        public ActionResult Projeler()
        {
            var projeler = projectRepository.Listele();
            return View(projeler);
        }

        [HttpPost]
        public ActionResult ProjeEkle(Portfolio p, HttpPostedFileBase uploadImage)
        {
            var savedPath = SaveImage(uploadImage);
            if (!string.IsNullOrEmpty(savedPath))
            {
                p.ImageUrl = savedPath;
            }
            projectRepository.TAdd(p);
            return RedirectToAction("Projeler");
        }

        public ActionResult ProjeSil(int id)
        {
            Portfolio s = projectRepository.Find(x => x.Id == id);
            projectRepository.TRemove(s);
            return RedirectToAction("Projeler");
        }

        [HttpPost]
        public ActionResult ProjeGuncelle(Portfolio p, HttpPostedFileBase uploadImage)
        {
            Portfolio s = projectRepository.Find(x => x.Id == p.Id);
            s.ProjectName = p.ProjectName;
            s.ProjectTypeId = p.ProjectTypeId;
            s.ProgrammingLang = p.ProgrammingLang;
            
            var savedPath = SaveImage(uploadImage);
            if (!string.IsNullOrEmpty(savedPath))
            {
                s.ImageUrl = savedPath;
            }
            else if (!string.IsNullOrEmpty(p.ImageUrl))
            {
                s.ImageUrl = p.ImageUrl;
            }

            s.Description = p.Description;
            s.GithubUrl = p.GithubUrl;
            s.LiveUrl = p.LiveUrl;
            projectRepository.TUpdate(s);
            return RedirectToAction("Projeler");
        }

        ProjectDetailRepository projectDetailRepository = new ProjectDetailRepository();
        ProjectDetailImagesRepository projectDetailImagesRepository = new ProjectDetailImagesRepository();

        public ActionResult ProjeDetay(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Projeler");
            }
            
            ViewBag.PortfolioId = id;
            var detail = projectDetailRepository.Find(x => x.PortfolioId == id);
            if (detail == null)
            {
                detail = new PortfolioDetail { PortfolioId = id.Value };
            }
            
            var images = projectDetailImagesRepository.Listele(x => x.PortfolioId == id);
            ViewBag.Images = images;

            return View(detail);
        }

        [HttpPost]
        public ActionResult ProjeDetayGuncelle(PortfolioDetail p)
        {
            var detail = projectDetailRepository.Find(x => x.PortfolioId == p.PortfolioId);
            if (detail == null)
            {
                projectDetailRepository.TAdd(p);
            }
            else
            {
                detail.ClientName = p.ClientName;
                detail.ProjectDate = p.ProjectDate;
                detail.DetailedDescription = p.DetailedDescription;
                projectDetailRepository.TUpdate(detail);
            }
            return RedirectToAction("ProjeDetay", new { id = p.PortfolioId });
        }

        [HttpPost]
        public ActionResult ProjeResimEkle(PortfolioDetailImages p, HttpPostedFileBase uploadImage)
        {
            var savedPath = SaveImage(uploadImage);
            if (!string.IsNullOrEmpty(savedPath))
            {
                p.ImageUrl = savedPath;
            }
            projectDetailImagesRepository.TAdd(p);
            return RedirectToAction("ProjeDetay", new { id = p.PortfolioId });
        }

        [HttpPost]
        public ActionResult ProjeResimGuncelle(PortfolioDetailImages p, HttpPostedFileBase uploadImage)
        {
            var img = projectDetailImagesRepository.Find(x => x.Id == p.Id);
            
            var savedPath = SaveImage(uploadImage);
            if (!string.IsNullOrEmpty(savedPath))
            {
                img.ImageUrl = savedPath;
            }
            else if (!string.IsNullOrEmpty(p.ImageUrl))
            {
                img.ImageUrl = p.ImageUrl;
            }
            
            projectDetailImagesRepository.TUpdate(img);
            return RedirectToAction("ProjeDetay", new { id = p.PortfolioId });
        }

        public ActionResult ProjeResimSil(int id)
        {
            var img = projectDetailImagesRepository.Find(x => x.Id == id);
            int portfolioId = img.PortfolioId;
            projectDetailImagesRepository.TRemove(img);
            return RedirectToAction("ProjeDetay", new { id = portfolioId });
        }
        //--------------- ADMİN PANELDE İLETİŞİM İŞLEMLERİ ------------------
        ContactRepository contactRepository = new ContactRepository();
        public ActionResult Iletisim()
        {
            var messages = contactRepository.Listele();
            return View(messages);
        }

        public ActionResult MesajSil(int id)
        {
            var message = contactRepository.Find(x => x.Id == id);
            contactRepository.TRemove(message);
            return RedirectToAction("Iletisim");
        }

        //--------------- ADMİN PANELDE YORUM İŞLEMLERİ ------------------
        CommentRepository commentRepository = new CommentRepository();
        public ActionResult Yorumlar()
        {
            var yorumlar = commentRepository.Listele();
            return View(yorumlar);
        }

        public ActionResult YorumOnayla(int id)
        {
            var yorum = commentRepository.Find(x => x.Id == id);
            yorum.IsApproved = true;
            commentRepository.TUpdate(yorum);
            return RedirectToAction("Yorumlar");
        }

        public ActionResult YorumKaldir(int id)
        {
            var yorum = commentRepository.Find(x => x.Id == id);
            yorum.IsApproved = false;
            commentRepository.TUpdate(yorum);
            return RedirectToAction("Yorumlar");
        }

        public ActionResult YorumSil(int id)
        {
            var yorum = commentRepository.Find(x => x.Id == id);
            commentRepository.TRemove(yorum);
            return RedirectToAction("Yorumlar");
        }
    }
}
