
using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Web.Services;

public static class PasswordResetTokenService
{
    // Güvenli ve rastgele token oluşturur
    public static string GenerateToken()
    {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(32);

        return Convert.ToBase64String(randomBytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    // Token'ın SHA-256 hash değerini hesaplar
    public static string HashToken(string token)
    {
        byte[] tokenBytes = Encoding.UTF8.GetBytes(token);

        byte[] hashBytes = SHA256.HashData(tokenBytes);

        return Convert.ToHexString(hashBytes);
    }
}
