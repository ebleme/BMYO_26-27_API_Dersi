using System.Security.Cryptography;

namespace ECommerce.Helpers
{
    public interface IPasswordHasher
    {
        byte[] GenerateSalt();
        string Hash(string password, byte[] salt);
        bool Verify(string password, string storedPassword, string salt);
    }

    public class PasswordHasher : IPasswordHasher
    {
        private const int SaltSize = 16; // 128 bit
        private const int HashSize = 32; // 256 bit
        private const int Iterations = 100_000;
        private static readonly HashAlgorithmName
            hashAlgorithm = HashAlgorithmName.SHA256;

        public byte[] GenerateSalt()
        {
            return RandomNumberGenerator.
                GetBytes(SaltSize);
        }

        public string Hash(string password, byte[] salt)
        {
            byte[] hash =
                Rfc2898DeriveBytes.Pbkdf2(password,
                salt,
                Iterations,
                hashAlgorithm, HashSize);

            return Convert.ToBase64String(hash);
        }

        // Şifreyi çözmez
        // Loginde girilen şifreyi tekrar hashler ve hasli ifadeleri kontrol eder
        public bool Verify(string password, string storedPassword, string salt)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);
            byte[] storedPasswordBytes = Convert.FromBase64String(storedPassword);

            // girilen açık parıolayı tekrar salt layıp hash'liyoruz
            string hash = Hash(password, saltBytes);
            byte[] hashBytes = Convert.FromBase64String(hash);


            //if (storedPassword == hash)
            //    return true;
            //else
            //    return false;

            // Timin ataklarına karşı önlem
            return CryptographicOperations.FixedTimeEquals(storedPasswordBytes, hashBytes);
        }

    }
}
