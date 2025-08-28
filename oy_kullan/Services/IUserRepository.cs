using oy_kullan.Models;
using oy_kullan.Services;


// UserRepository sınıfında uygulanacak metotların imzasını tanımlar.
namespace oy_kullan.Services
{
    public interface IUserRepository
    {

        Task<Kullanicilar> GetByEmailAsync(string eposta);
        Task UpdateAsync(Kullanicilar kullanicilar);
    }
}
