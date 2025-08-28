using oy_kullan.Data;
using oy_kullan.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using oy_kullan.Helpers;
using Microsoft.EntityFrameworkCore;

using oy_kullan.Helpers;

namespace oy_kullan.Controllers
{
    public class HesabimController : Controller
    {
        private readonly AppDbContext _context;

        public HesabimController(AppDbContext context)
        {
            _context = context;
        }
        private int? GetLoggedInUserId()
        {
            return HttpContext.Session.GetInt32("kullaniciID");
        }


        // Ana Sayfa (Hesap Ayarları)
        public IActionResult Index()
        {

            var userId = GetLoggedInUserId();
            if (userId == null)
            {
                return Redirect("Giris");
            }

            var kullanici = _context.Kullanicilar.FirstOrDefault(k => k.KullaniciId == userId); // Session'dan alınan ID ile veritabanında arama
            if (kullanici == null)
            {
                return RedirectToAction("Giris"); // Eğer kullanıcı bulunamazsa, giriş sayfasına yönlendir
            }

            return View(kullanici); // Kullanıcı bilgilerini View'a gönder

        }

        // Kullanıcı Bilgilerim
        public IActionResult UserInfo()
        {
            var userId = GetLoggedInUserId();
            if (userId == null)
            {
                return Redirect("Giris"); // Giriş yapmamışsa giriş sayfasına yönlendir
            }

            var kullanici = _context.Kullanicilar.FirstOrDefault(k => k.KullaniciId == userId); // Giriş yapan kullanıcının bilgilerini al
            if (kullanici == null)
            {
                return RedirectToAction("Giris"); // Kullanıcı bulunamazsa, giriş sayfasına yönlendir
            }

            return View(kullanici); // Kullanıcı bilgilerini View'a gönder
        }

        [HttpPost]
        public IActionResult UserInfo(Kullanicilar kullanici)
        {
            var userId = GetLoggedInUserId();
            if (userId == null)
            {
                return Redirect("Giris");
            }

            var dbKullanici = _context.Kullanicilar.Find(userId); // Session'dan alınan kullanıcı ID'si ile veritabanında arama yap
            if (dbKullanici != null)
            {
                dbKullanici.AdSoyad = kullanici.AdSoyad;
                dbKullanici.Eposta = kullanici.Eposta;
                dbKullanici.Parola = kullanici.Parola;  
               
                
                _context.SaveChanges(); // Veritabanında değişiklikleri kaydet
                TempData["SuccessMessage"] = "Kullanıcı bilgileri başarıyla güncellendi!";
            }
            else
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgileri güncellenirken bir hata oluştu.";
            }

            return RedirectToAction("Index"); // Güncelleme sonrası ana sayfaya yönlendir
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {

            // Kullanıcı oturumunu sonlandır
            HttpContext.Session.Clear(); // Oturum verilerini temizler

            // Oturumu sonlandırma işlemi (Auth için)
            await HttpContext.SignOutAsync(); // Oturumu kapat

            return RedirectToAction("Index", "Giris");
        }

    

    }
}
