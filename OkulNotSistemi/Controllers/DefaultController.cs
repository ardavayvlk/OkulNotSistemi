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
    }
}