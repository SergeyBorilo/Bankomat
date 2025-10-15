using System.Security.Cryptography;
using System.Text;

namespace Bankomat.Core.Security;

public static class PinHasher
{
    public static string Hash(string pin)
    {
        if (string.IsNullOrWhiteSpace(pin))
        {
            throw new ArgumentException("PIN cannot be null or empty.", nameof(pin));
        }

        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(pin);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    public static bool Verify(string pin, string hashedPin)
    {
        var hashOfInput = Hash(pin);
        return hashOfInput == hashedPin;
    }
}