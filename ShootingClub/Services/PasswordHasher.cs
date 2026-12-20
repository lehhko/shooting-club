using System.Security.Cryptography;

namespace ShootingClub.Services;

// Хеширование паролей алгоритмом PBKDF2
public static class PasswordHasher
{
    private const int Iterations = 100_000;
    private const int HashSize = 32;

    public static string CreateSalt() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));

    public static string Hash(string password, string salt)
    {
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password, Convert.FromBase64String(salt), Iterations, HashAlgorithmName.SHA256, HashSize);

        return Convert.ToBase64String(hash);
    }

    public static bool Verify(string password, string salt, string expectedHash) =>
        Hash(password, salt) == expectedHash;
}
