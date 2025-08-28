namespace oy_kullan.Models
{
    public class Oylar
    {
        public int OyId { get; set; }
        public int OyKullananId { get; set; }
        public int AdayId { get; set; }

        public Kullanicilar OyKullanan { get; set; } = null!;
        public Adaylar Adaylar { get; set; } 
    }
}
