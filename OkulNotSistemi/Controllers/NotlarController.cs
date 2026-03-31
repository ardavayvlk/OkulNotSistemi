using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OkulNotSistemi.Models.EntityFramework;

namespace OkulNotSistemi.Controllers
{
    public class NotlarController : Controller
    {

        DbMvcOkulEntities db = new DbMvcOkulEntities();
        // GET: Notlar
        public ActionResult Index()
        {
            var notlar = db.TBLNOTLAR.ToList();
            return View(notlar);
        }

        [HttpGet]
        public ActionResult YeniSinav()
        {
            return View();
        }
        [HttpPost]
        public ActionResult YeniSinav(TBLNOTLAR p)
        {
            db.TBLNOTLAR.Add(p);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Guncelle(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("Index");
            }

            var not = db.TBLNOTLAR.Find(id.Value);
            if (not == null)
            {
                return HttpNotFound();
            }

            ViewBag.dersler = new SelectList(db.TBLDERSLER.ToList(), "DERSID", "DERSAD", not.DERSID);
            ViewBag.ogrenciler = new SelectList(db.TBLOGRENCI.ToList(), "OGRENCIID", "OGRAD", not.OGRID);
            return View(not);
        }

        [HttpPost]
        public ActionResult Guncelle(TBLNOTLAR p)
        {
            var not = db.TBLNOTLAR.Find(p.NOTID);
            if (not == null)
            {
                return HttpNotFound();
            }

            not.DERSID = p.DERSID;
            not.OGRID = p.OGRID;
            not.SINAV1 = p.SINAV1;
            not.SINAV2 = p.SINAV2;
            not.SINAV3 = p.SINAV3;
            not.PROJE = p.PROJE;

            // Hesaplama: mevcut sınav ve proje değerlerinin ortalamasını al
            decimal toplam = 0m;
            int adet = 0;
            if (not.SINAV1.HasValue) { toplam += not.SINAV1.Value; adet++; }
            if (not.SINAV2.HasValue) { toplam += not.SINAV2.Value; adet++; }
            if (not.SINAV3.HasValue) { toplam += not.SINAV3.Value; adet++; }
            if (not.PROJE.HasValue) { toplam += not.PROJE.Value; adet++; }
            if (adet > 0)
            {
                not.ORTALAMA = Math.Round(toplam / adet, 2);
                not.DURUM = not.ORTALAMA >= 50;
            }
            else
            {
                not.ORTALAMA = null;
                not.DURUM = false;
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}