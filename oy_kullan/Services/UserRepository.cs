using oy_kullan.Data;
using oy_kullan.Models;
using Microsoft.EntityFrameworkCore;



// Kullanıcılarla ilgili veritabanı işlemlerini yönetir, Kullanıcıyı e-posta adresine göre arar ve günceller.

namespace oy_kullan.Services
{
    public class UserRepository : IUserRepository
    {

        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Kullanicilar> GetByEmailAsync(string eposta)
        {
            return await _context.Kullanicilar.FirstOrDefaultAsync(k => k.Eposta == eposta);
        }

        public async Task UpdateAsync(Kullanicilar kullanicilar)
        {
            _context.Kullanicilar.Update(kullanicilar);
            await _context.SaveChangesAsync();
        }
    }
}
