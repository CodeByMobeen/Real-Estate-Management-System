using System.Security.Cryptography;
using System.Text;

namespace RealEstateApp.BL;

public static class PasswordHelper
{
    public static string Hash(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
    }
}
