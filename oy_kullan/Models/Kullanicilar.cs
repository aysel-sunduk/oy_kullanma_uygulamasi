namespace oy_kullan.Models
{
    public class Kullanicilar
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; } = null!;
        public string Eposta { get; set; } = null!;
        public string Parola { get; set; } = null!;
        public int RolId { get; set; }

        public Roller Rol { get; set; } = null!;
        public Adaylar? AdayProfili { get; set; }
        public Oylar? Oy { get; set; }
    }
}
