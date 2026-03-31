using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OkulNotSistemi.Models.EntityFramework;
namespace OkulNotSistemi.Controllers
{
    public class KuluplerController : Controller
    {
        // GET: Kulupler
        DbMvcOkulEntities db = new DbMvcOkulEntities();
        public ActionResult Index()
        {
            var kulupler = db.TBLKULUPLER.ToList();
            return View(kulupler);
        }

        [HttpGet]
        public ActionResult YeniKulup()
        {
            return View();
        }

        [HttpPost]
        public ActionResult YeniKulup(TBLKULUPLER p)
        {
            db.TBLKULUPLER.Add(p);
            db.SaveChanges();
            return View();
        }

        public ActionResult Sil(int id)
        {
            var kulup = db.TBLKULUPLER.Find(id);
            if (kulup == null)
            {
                return HttpNotFound();
            }

            // Nullify or detach any students referencing this club to avoid FK constraint violation
            var ogrenciler = db.TBLOGRENCI.Where(o => o.OGRKULUP == (byte?)id).ToList();
            foreach (var ogr in ogrenciler)
            {
                ogr.OGRKULUP = null;
            }
            db.SaveChanges();

            db.TBLKULUPLER.Remove(kulup);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult KulupGetir(int id) 
        { 
            var kulup2 = db.TBLKULUPLER.Find(id);   
            return View("KulupGetir", kulup2);
        
        }
    }
}