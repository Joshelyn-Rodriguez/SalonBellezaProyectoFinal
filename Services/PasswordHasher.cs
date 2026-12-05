using System.Security.Cryptography;

namespace SalonBelleza.Services
{
    public static class PasswordHasher
    {
        private const int TamanoSalt = 16;
        private const int TamanoHash = 32;
        private const int Iteraciones = 100000;

        public static (string Hash, string Salt)
            CrearHash(string password)
        {
            byte[] salt =
                RandomNumberGenerator.GetBytes(TamanoSalt);

            byte[] hash =
                Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iteraciones,
                    HashAlgorithmName.SHA256,
                    TamanoHash);

            return (
                Convert.ToBase64String(hash),
                Convert.ToBase64String(salt)
            );
        }

        public static bool Verificar(
            string password,
            string hashGuardado,
            string saltGuardado)
        {
            byte[] salt =
                Convert.FromBase64String(saltGuardado);

            byte[] hashEsperado =
                Convert.FromBase64String(hashGuardado);

            byte[] hashCalculado =
                Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iteraciones,
                    HashAlgorithmName.SHA256,
                    TamanoHash);

            return CryptographicOperations.FixedTimeEquals(
                hashCalculado,
                hashEsperado);
        }
    }
}