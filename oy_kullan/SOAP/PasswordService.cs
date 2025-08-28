using System.Security.Cryptography;
using System.Text;

namespace oy_kullan.SOAP
{
    public class PasswordService : IPasswordService
    {
        // Rastgele Geçici şifre oluşturma 
        public string GenerateRandomPassword(int length)
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()";
            using var rng = RandomNumberGenerator.Create();
            var byteBuffer = new byte[length];
            rng.GetBytes(byteBuffer);

            var password = new StringBuilder();
            foreach (var b in byteBuffer)
            {
                password.Append(validChars[b % validChars.Length]);
            }
            return password.ToString();
        }
     
    }

}
