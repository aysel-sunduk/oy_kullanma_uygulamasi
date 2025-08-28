
using oy_kullan.Data;
using oy_kullan.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using oy_kullan.SOAP;
using oy_kullan;

namespace oy_kullan.Controllers
{
    public class GirisController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IResetPasswordService _resetPasswordService;


        public GirisController(AppDbContext context, IResetPasswordService resetPasswordService)
        {
            _context = context;
            _resetPasswordService = resetPasswordService;
        }

        public IActionResult Index()
        {
            return View();
        }




        [HttpPost]
        public async Task<IActionResult> Login(string Eposta, string Parola)
        {
            // Kullanıcıyı email'e göre bul
            var user = _context.Kullanicilar.FirstOrDefault(u => u.Eposta == Eposta);
            if (user == null)
            {
                // Kullanıcı bulunamadıysa kayıt yapmaları için mesaj göster
                ViewBag.Error = "Henüz kayıt yapmamışsınız. Giriş yapabilmek için lütfen kayıt olun.";
                return View("Index");
            }

            if (user.Parola !=Parola)
            {
                // Şifre eşleşmiyorsa hata mesajı göster
                ViewBag.Error = "E-posta veya şifre hatalı.";
                return View("Index");
            }

            // Kullanıcı bilgilerini oturuma kaydet
            HttpContext.Session.SetInt32("kullaniciID", user.KullaniciId);
            HttpContext.Session.SetInt32("rolID", user.RolId); // RolId'yi de oturuma kaydet
            ViewBag.UserID = user.RolId;


            // Rol bazlı yönlendirme
            if (user.RolId == 1 || user.RolId == 2)
            {
                return RedirectToAction("Index", "OyEkrani"); // OyController > Index
            }
            else if (user.RolId == 3)
            {
                return RedirectToAction("Index", "Admin"); // AdminController > Index
            }
            else
            {
                ViewBag.Error = "Tanımsız rol. Lütfen sistem yöneticisine başvurun.";
                return View("Index","Home");
            }
        }

      
        [HttpGet]
        public IActionResult SifremiUnuttum()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SifremiUnuttum(string eposta)
        {
            if (string.IsNullOrWhiteSpace(eposta))
            {
                ModelState.AddModelError("", "Lütfen geçerli bir e-posta adresi giriniz.");
                return View();
            }

            try

            {

                var sonuc = await _resetPasswordService.SendResetEmail(eposta);

                if (sonuc)
                {
                    TempData["SuccessMessage"] = "Yeni şifreniz mail adresinize gönderildi.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Kullanıcı bulunamadı. Lütfen e-posta adresinizi kontrol edin.";
                }
            }
            catch (Exception ex)
            {
                // Hata mesajını loglamak
                Console.WriteLine($"Hata Oluştu: {ex.Message}");
                TempData["ErrorMessage"] = "Bir hata oluştu: " + ex.Message;
            }

            return RedirectToAction("SifremiUnuttum");
        }
    }
}

