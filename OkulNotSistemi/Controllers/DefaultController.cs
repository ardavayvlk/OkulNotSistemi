using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OkulNotSistemi.Models.EntityFramework;
namespace OkulNotSistemi.Controllers
{
    public class DefaultController : Controller
    {
        DbMvcOkulEntities db = new DbMvcOkulEntities();
        // GET: Default
        public ActionResult Index()
        {
            var dersler = db.TBLDERSLER.ToList(); //database'deki dersleri listele
            return View(dersler); //view ile dersleri döndür
        }

        [HttpGet] //burası sayfa ilk yüklendiğinde çalışacak kısım
        public ActionResult YeniDers()
        {
            return View();
        }

        [HttpPost] //burası veri tabanına değer gönderildiğinde çalışacak kısım
        public ActionResult YeniDers(TBLDERSLER p)
        {
            db.TBLDERSLER.Add(p); //p'den gelen verileri derslere ekle
            db.SaveChanges(); //değişiklikleri kaydet
            return View();
        }

        public ActionResult Sil(int id)
        {
            var ders = db.TBLDERSLER.Find((byte)id);
            if (ders == null)
            {
                return HttpNotFound();
            }

            // Ders ile ilişkili not kayıtlarını sil (FK kısıtlamasını önlemek için)
            var notlar = db.TBLNOTLAR.Where(n => n.DERSID == (byte?)id).ToList();
            foreach (var not in notlar)
            {
                db.TBLNOTLAR.Remove(not);
            }
            db.SaveChanges();

            db.TBLDERSLER.Remove(ders);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult DersGetir(int id)
        {
            var ders2 = db.TBLDERSLER.Find(id);   
            return View("DersGetir", ders2);
        }
    }
}