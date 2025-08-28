using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oy_kullan;
using oy_kullan.Data;
using oy_kullan.Models;

public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }
    // AdminController.cs
    public IActionResult Index()
    {
        return View();
    }

    // 1. Aday Listele
    public IActionResult AdayListele()
    {
        var adaylar = _context.Adaylar.Include(a => a.Kullanici)
            .Where(a => a.AdayId != 0)
            .ToList();
        return View(adaylar);
    }

    // 2. Aday Ekle (GET)
    [HttpGet]
    public IActionResult AdayEkle()
    {
        // Kullanıcı tablosundaki ID'leri al
        var tumKullanicilar = _context.Kullanicilar.Where(a => a.RolId != 3).ToList();

        // Adayların KullaniciId'leri
        var adayKullanicilar = _context.Adaylar
            .Select(a => a.KullaniciId)
            .ToList();

        ViewBag.TumKullanicilar = tumKullanicilar;
        ViewBag.Adaylar = adayKullanicilar;

        return View();
    }





    [HttpPost]
    public async Task<IActionResult> AdayEkle(int KullaniciId, string Bildiri, IFormFile Foto)
    {
        // Sayfaya geri gönderilecek liste bilgileri
        ViewBag.TumKullanicilar = _context.Kullanicilar.ToList();
        ViewBag.Adaylar = _context.Adaylar.Select(a => a.KullaniciId).ToList();

        try
        {
            if (KullaniciId <= 0 || string.IsNullOrWhiteSpace(Bildiri))
            {
                ModelState.AddModelError("", "Tüm alanlar eksiksiz doldurulmalıdır.");
                return View();
            }

            string fotoUrl = "/images/default.jpg"; // varsayılan fotoğraf yolu

            if (Foto != null && Foto.Length > 0)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Foto.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Foto.CopyToAsync(stream);
                }

                fotoUrl = $"/images/{uniqueFileName}";
            }

            // Yeni aday nesnesi
            var aday = new Adaylar
            {
                KullaniciId = KullaniciId,
                Bildiri = Bildiri,
                FotoUrl = fotoUrl
            };

            _context.Adaylar.Add(aday);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Bir hata oluştu: " + ex.Message);
            return View();
        }
    }


    public IActionResult AdayÇıkar()
    {
        // Adaylar tablosundaki kullanıcı ID'lerini alıyoruz
        var adayIds = _context.Adaylar
            .Where(a => a.KullaniciId != 0)  // KullaniciId'si 0 olmayanları alıyoruz
            .Select(a => a.KullaniciId)
            .ToList();

        // Sadece Adaylar tablosundaki KullaniciId'lere göre Kullanicilar tablosundan kullanıcıları alıyoruz
        var adayKullanicilar = _context.Kullanicilar
            .Where(k => adayIds.Contains(k.KullaniciId)) // Adaylar tablosundaki KullaniciId'lere göre filtreleme
            .ToList();

        // Adaylar tablosundaki verileri alıyoruz, KullaniciId'si 0 olmayanları
        var adaylar = _context.Adaylar
            .Where(a => adayIds.Contains(a.KullaniciId)) // Adayların kullanıcılarını filtreliyoruz
            .ToList();

        // Adaylar ve Kullanıcılar birleşik verisi
        var adaylarListesi = adaylar.Select(a => new
        {
            AdayId = a.AdayId,
            Bildiri = a.Bildiri,
            FotoUrl = a.FotoUrl,
            Kullanici = adayKullanicilar.FirstOrDefault(k => k.KullaniciId == a.KullaniciId) // Kullanıcı bilgisi
        }).ToList();

        // ViewBag aracılığıyla adaylar verisini view'a gönderiyoruz
        ViewBag.Adaylar = adaylarListesi;

        return View();
    }


    public IActionResult Delete(int id)
    {
        // Adayı veritabanından buluyoruz
        var aday = _context.Adaylar.FirstOrDefault(a => a.AdayId == id);

        if (aday != null)
        {
            // Adayı veritabanından siliyoruz
            _context.Adaylar.Remove(aday);
            _context.SaveChanges();
        }

        // Silme işleminden sonra aynı listeyi yeniden görüntülemek için yönlendirme
        return RedirectToAction("AdayÇıkar");
    }

    // 3. Oy Sonuçları
    public IActionResult OySonuclari()
{
    var toplamOy = _context.Oylar.Count();

    // Öğrenci rolüne sahip (RolId != 3) ve Id != 0 olan kullanıcıları al
    var ogrenciIds = _context.Kullanicilar
        .Where(k => k.KullaniciId != 0 && k.RolId != 3)
        .Select(k => k.KullaniciId)
        .ToList();

    // Aday olan ve KullaniciId != 0 && RolId != 3 olan kullanıcıları al
    var adayIds = _context.Adaylar
        .Where(a => a.KullaniciId != 0 && a.Kullanici.RolId != 3)
        .Select(a => a.KullaniciId)
        .ToList();

    // Her iki gruptan da benzersiz kullanıcı ID'lerini al
    var toplamOgrenciIds = ogrenciIds
        .Union(adayIds)
        .Distinct()
        .ToList();

    var toplamOgrenci = toplamOgrenciIds.Count;

    var katilimOrani = toplamOgrenci > 0 ? (toplamOy * 100.0) / toplamOgrenci : 0;

    // Sadece KullaniciId != 0 ve Kullanici.RolId != 3 olan adayların oy bilgileri
    var oylar = _context.Adaylar
        .Include(a => a.Kullanici)
        .Include(a => a.Oylar)
        .Where(a => a.KullaniciId != 0 && a.Kullanici.RolId != 3)
        .Select(a => new
        {
            AdayAd = a.Kullanici.AdSoyad,
            OySayisi = a.Oylar.Count,
            Foto = a.FotoUrl
        })
        .ToList();

    ViewBag.ToplamOy = toplamOy;
    ViewBag.ToplamOgrenci = toplamOgrenci;
    ViewBag.KatilimOrani = katilimOrani;
    ViewBag.Oylar = oylar;

    return View();
}



    // 4. Kullanıcı Ekle (GET)
    public IActionResult KullaniciEkle()
    {
        var roller = _context.Roller.ToList(); // Rol listesini alıyoruz
        ViewBag.Roller = roller; // ViewBag ile roller bilgisini view'a gönderiyoruz
        return View();
    }

    [HttpPost]
    public IActionResult KullaniciEkle(string AdSoyad, string Eposta, string Parola)
    {
        // Aynı e-posta ile kayıtlı kullanıcı var mı kontrol et
        var mevcutKullanici = _context.Kullanicilar.FirstOrDefault(k => k.Eposta == Eposta);
        if (mevcutKullanici != null)
        {
            return RedirectToAction("KullaniciEkle");
        }

        // "Öğrenci" rolünün id'sini sabitliyoruz (örneğin: 1)
        int ogrenciRolId = 1;

        // Yeni kullanıcı oluştur
        var yeniKullanici = new Kullanicilar
        {
            AdSoyad = AdSoyad,
            Eposta = Eposta,
            Parola = Parola, // Parola hash'lenmeli, burası sadece örnek
            RolId = ogrenciRolId
        };

        // Veritabanına ekle
        _context.Kullanicilar.Add(yeniKullanici);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }


}