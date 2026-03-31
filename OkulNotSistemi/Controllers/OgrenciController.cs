using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OkulNotSistemi.Models.EntityFramework;
namespace OkulNotSistemi.Controllers
{
    public class OgrenciController : Controller
    {
        // GET: Ogrenci
        DbMvcOkulEntities db = new DbMvcOkulEntities();
        public ActionResult Index()
        {
            var ogrenciler = db.TBLOGRENCI.ToList();
            return View(ogrenciler);
        }

        [HttpGet]
        public ActionResult YeniOgrenci()
        {
            List<SelectListItem> degerler = new List<SelectListItem>(from i in db.TBLKULUPLER.ToList()
                                                                     select new SelectListItem
                                                                     {
                                                                         Text = i.KULUPAD,
                                                                         Value = i.KULUPID.ToString()
                                                                     }
                                                                     ).ToList();
            ViewBag.dgr = degerler;

            //yukarıdaki kısım, veri tabanından veri çekmek için kullanılır. veri tabanındaki değerleri dropdownlisteye gönderir


            return View();
        }

        [HttpPost]
        public ActionResult YeniOgrenci(TBLOGRENCI p)
        {
            var klp = db.TBLKULUPLER.Where(m => m.KULUPID == p.TBLKULUPLER.KULUPID).FirstOrDefault();
            p.TBLKULUPLER = klp;
            db.TBLOGRENCI.Add(p);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Sil(int id)
        {
            var ogrenci = db.TBLOGRENCI.Find(id);
            if (ogrenci == null)
            {
                return HttpNotFound();
            }
            // Remove any grades/notes that reference this student to avoid FK constraint violation
            var notlar = db.TBLNOTLAR.Where(n => n.OGRID == id).ToList();
            foreach (var not in notlar)
            {
                db.TBLNOTLAR.Remove(not);
            }
            db.SaveChanges();

            db.TBLOGRENCI.Remove(ogrenci);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult OgrenciGetir(int? id)
        {
            if (!id.HasValue)
            {
                // Eğer id eksikse Index sayfasına yönlendir (kullanıcı doğrudan URL ile gelmiş olabilir)
                return RedirectToAction("Index");
            }

            var ogrenci = db.TBLOGRENCI.Find(id.Value);
            if (ogrenci == null)
            {
                return HttpNotFound();
            }
            return View("OgrenciGetir", ogrenci);
        }
    }
}