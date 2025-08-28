using oy_kullan.Data;
using oy_kullan.Models;
using oy_kullan;
using System;
using System.Linq;

public class KullaniciService
{
    private readonly AppDbContext _context;

    public KullaniciService(AppDbContext context)
    {
        _context = context;
    }

    public Kullanicilar? GetKullaniciByEmail(string eposta)
    {
        return _context.Kullanicilar.FirstOrDefault(k => k.Eposta == eposta);

    }

}
