namespace oy_kullan.Models
{
    public class Adaylar
    {
        public int AdayId { get; set; }
        public int KullaniciId { get; set; }
        public string? Bildiri { get; set; }
        public string? FotoUrl { get; set; }

        public Kullanicilar Kullanici { get; set; } = null!;
        public ICollection<Oylar> Oylar { get; set; } = new List<Oylar>();
    }
}
