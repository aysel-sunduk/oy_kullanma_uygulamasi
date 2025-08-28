using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oy_kullan.Data;
using oy_kullan.Models;
using System.Linq;

namespace oy_kullan.Controllers
{
    public class OyEkraniController : Controller
    {
        private readonly AppDbContext _context;

        public OyEkraniController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Oy Verme Sayfası: Adayları Listeleme
        public IActionResult Index()
        {
            var adaylar = _context.Adaylar
                          .Include(a => a.Kullanici)
                          .Where(a => a.AdayId != 0) // Boş oy olarak kullanılan 0 ID'li adayı hariç tut
                          .ToList();
            return View(adaylar);
        }
        public IActionResult OyVer(int adayId)
        {
            var kullaniciId = HttpContext.Session.GetInt32("kullaniciID");

            if (kullaniciId == null)
            {
                return RedirectToAction("Index", "Giris");
            }

            var mevcutOy = _context.Oylar
                                   .FirstOrDefault(o => o.OyKullananId == kullaniciId);

            if (mevcutOy != null)
            {
                // Oy zaten var, güncelle
                mevcutOy.AdayId = adayId;
                TempData["SuccessMessage"] = "Oy başarıyla güncellendi!";
            }
            else
            {
                // Yeni oy kaydı oluştur
                var oy = new Oylar
                {
                    OyKullananId = kullaniciId.Value,
                    AdayId = adayId
                };
                _context.Oylar.Add(oy);
                TempData["SuccessMessage"] = "Oy Başarıyla Verildi";
            }

            _context.SaveChanges();

            var adaylar = _context.Adaylar
                          .Include(a => a.Kullanici)
                          .Where(a => a.AdayId != 0)
                          .ToList();

            return View("Index", adaylar);
        }


    }
}