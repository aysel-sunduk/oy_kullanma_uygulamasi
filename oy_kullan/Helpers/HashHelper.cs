using System.Security.Cryptography;
using System.Text;

namespace oy_kullan.Helpers
{
    public static class HashHelper
    {
        // Şifre hashleme metodu
        public static string ComputeHash(string input)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
