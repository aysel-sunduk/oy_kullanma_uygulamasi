namespace oy_kullan.Models
{
    public class Roller
    {
        public int RolId { get; set; }
        public string RolAdi { get; set; } = null!;
        public ICollection<Kullanicilar> Kullanicilar { get; set; } = new List<Kullanicilar>();
    }
}
