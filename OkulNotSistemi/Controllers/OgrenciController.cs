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
    }
}