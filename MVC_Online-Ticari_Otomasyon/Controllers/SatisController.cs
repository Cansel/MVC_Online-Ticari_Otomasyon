using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Web.WebPages.Html;
using MVC_Online_Ticari_Otomasyon.Models.Siniflar;

namespace MVC_Online_Ticari_Otomasyon.Controllers
{
    public class SatisController : Controller
    {
        // GET: Satis
        Context c = new Context();
        public ActionResult Index()
        {
            var degerler = c.SatisHarekets.ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult YeniSatis()
        {
            List<System.Web.Mvc.SelectListItem> deger1= (from x in c.Uruns.ToList() select new System.Web.Mvc.SelectListItem { Text = x.UrunAd, Value = x.Urunid.ToString() }).ToList();
            

            List<System.Web.Mvc.SelectListItem> deger2 = (from x in c.Carilers.ToList() select new System.Web.Mvc.SelectListItem { Text = x.CariAd + " " + x.CariSoyad, Value = x.Cariid.ToString() }).ToList();
            

            List<System.Web.Mvc.SelectListItem> deger3 = (from x in c.Personels.ToList() select new System.Web.Mvc.SelectListItem { Text = x.PersonelAd +" " + x.PersonelSoyad, Value = x.Personelid.ToString() }).ToList();

            ViewBag.dgr1 = deger1;
            ViewBag.dgr2 = deger2;
            ViewBag.dgr3 = deger3;



            return View();
        }
        [HttpPost]
        public ActionResult YeniSatis(SatisHareket s)
        {
            s.Tarih = DateTime.Parse(DateTime.Now.ToShortDateString());
            c.SatisHarekets.Add(s);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult SatisGetir(int id)
        {
            List<System.Web.Mvc.SelectListItem> deger1 = (from x in c.Uruns.ToList() select new System.Web.Mvc.SelectListItem { Text = x.UrunAd, Value = x.Urunid.ToString() }).ToList();


            List<System.Web.Mvc.SelectListItem> deger2 = (from x in c.Carilers.ToList() select new System.Web.Mvc.SelectListItem { Text = x.CariAd + " " + x.CariSoyad, Value = x.Cariid.ToString() }).ToList();


            List<System.Web.Mvc.SelectListItem> deger3 = (from x in c.Personels.ToList() select new System.Web.Mvc.SelectListItem { Text = x.PersonelAd + " " + x.PersonelSoyad, Value = x.Personelid.ToString() }).ToList();

            ViewBag.dgr1 = deger1;
            ViewBag.dgr2 = deger2;
            ViewBag.dgr3 = deger3;

            var deger = c.SatisHarekets.Find(id);
            return View("SatisGetir", deger);
        }

        public ActionResult SatisGuncelle(SatisHareket p)
        {
            var deger= c.SatisHarekets.Find(p.Satisid);
            deger.Cariid= p.Cariid;
            deger.Adet = p.Adet;
            deger.Fiyat =p.Fiyat;
            deger.Personelid = p.Personelid;
            deger.Tarih = p.Tarih;
            deger.ToplamTutar = p.ToplamTutar;
            deger.Urunid = p.Urunid;
            c.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}