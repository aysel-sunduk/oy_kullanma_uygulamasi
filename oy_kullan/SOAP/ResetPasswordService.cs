using oy_kullan.Controllers;
using oy_kullan.Data;
using Microsoft.EntityFrameworkCore;
using oy_kullan;
using oy_kullan.Services;


namespace oy_kullan.SOAP
{
    public class ResetPasswordService : IResetPasswordService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly SmtpEmailService _smtpEmailService; // Yeni SMTP servisi
        private readonly AppDbContext _context;

        public ResetPasswordService(IUserRepository userRepository,
        IPasswordService passwordService, SmtpEmailService smtpEmailService, AppDbContext context)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _smtpEmailService = smtpEmailService;
            _context = context;
        }

        public async Task<bool> SendResetEmail(string email)
        {
            var kullanici = await _userRepository.GetByEmailAsync(email);
            if (kullanici == null || string.IsNullOrEmpty(kullanici.Eposta))
                return false;

            try
            {
                var randomPassword = _passwordService.GenerateRandomPassword(4);
                kullanici.Parola = randomPassword;
                await _userRepository.UpdateAsync(kullanici);
                await _context.SaveChangesAsync();
                var body = $"Merhaba {kullanici.AdSoyad},<br><br>"
                         + $"Şifrenizi sıfırlama talebiniz alınmıştır.<br>"
                         + $"Yeni geçici şifreniz: <strong>{randomPassword}</strong><br><br>"
                         + "Lütfen güvenliğiniz için bu şifreyle giriş yaptıktan sonra şifrenizi değiştirin.<br>"
                         + "<br>Teşekkürler,<br><strong>A.T.E.S.</strong>";

                await _smtpEmailService.SendEmailAsync(kullanici.Eposta, "Şifre Sıfırlama Talebi", body);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine($"Eşzamanlılık hatası: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                // Loglama veya hata yönetimi
                Console.WriteLine($"Hata oluştu: {ex.Message}");
                return false;
            }

            return true;
        }

    }
}
