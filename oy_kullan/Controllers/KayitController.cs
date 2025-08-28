using oy_kullan.Data;
using oy_kullan.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using oy_kullan.Helpers;
using Microsoft.Extensions.Configuration.UserSecrets;
using oy_kullan;

namespace oy_kullan.Controllers
{
    public class KayitController : Controller
    {
        private readonly AppDbContext _context;

        public KayitController(AppDbContext context)
        {
            _context = context;
        }
           
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string AdSoyad, string Eposta, string Parola)
        {
            // Eğer e-posta daha önce kullanılmışsa hata döner
            if (_context.Kullanicilar.Any(u => u.Eposta == Eposta))
            {
                ViewBag.Error = "Bu e-posta zaten kayıtlı.";
                return View("Index");
            }

            // Yeni kullanıcı oluşturma
            var kullanicilar = new Kullanicilar
            {
                AdSoyad = AdSoyad,
                Eposta = Eposta,
                Parola = HashHelper.ComputeHash(Parola),
      
            };

            _context.Kullanicilar.Add(kullanicilar);
            _context.SaveChanges();
            // Yeni eklenen kullanıcının ID'sini al
            var kullaniciId = kullanicilar.KullaniciId;

            // Kullanıcı için varsayılan rol (Örneğin "Kullanıcı") ekle
            var rol = new Roller
            {
                RolAdi = "Öğrenci", // Varsayılan rol
            
            };

            // Roller tablosuna rolü ekle
            _context.Roller.Add(rol);
            _context.SaveChanges();

            // Kayıt başarılı mesajını TempData'ya ekle
            TempData["SuccessMessage"] = "Kayıt başarıyla tamamlandı! A.T.E ÇİÇEKÇİLİK Ailesine Hoş Geldiniz!";

            return RedirectToAction("Index");
        }


    }
}
