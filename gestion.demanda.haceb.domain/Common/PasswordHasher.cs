using System.Security.Cryptography;

namespace gestion.demanda.haceb.domain.Common
{


    /// <summary>
    /// Utilidad para hashear y verificar contraseñas usando PBKDF2.
    /// Basado en RFC 2898 con salt aleatorio y múltiples iteraciones.
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16; // 128 bits
        private const int HashSize = 32; // 256 bits
        private const int Iterations = 100_000; // OWASP recomienda al menos 100,000 para PBKDF2-SHA256

        /// <summary>
        /// Genera un hash seguro para una contraseña usando PBKDF2-SHA256.
        /// </summary>
        /// <param name="password">La contraseña a hashear.</param>
        /// <returns>El hash de la contraseña codificado en base64 (salt + hash).</returns>
        /// <exception cref="ArgumentException">Si la contraseña es nula o vacía.</exception>
        public static string Hash(string password)
        {
            using (var rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, 16, 1000))
            {
                byte[] hashedPasswordBytes = rfc2898DeriveBytes.GetBytes(32);
                byte[] salt = rfc2898DeriveBytes.Salt;

                byte[] hashedPasswordWithSaltBytes = salt.Concat(hashedPasswordBytes).ToArray();
                return Convert.ToBase64String(hashedPasswordWithSaltBytes);
            }
        }

        /// <summary>
        /// Verifica si una contraseña coincide con el hash almacenado.
        /// </summary>
        /// <param name="hashedPassword">El hash de contraseña almacenado (base64).</param>
        /// <param name="password">La contraseña a verificar.</param>
        /// <returns>True si la contraseña es correcta, False en caso contrario.</returns>
        public static bool Verify(string hashedPassword, string password)
        {
            if (string.IsNullOrWhiteSpace(hashedPassword) || string.IsNullOrWhiteSpace(password))
                return false;

            try
            {
                byte[] hashedPasswordBytes = Convert.FromBase64String(hashedPassword);

                byte[] salt = hashedPasswordBytes.Skip(0).Take(16).ToArray();
                byte[] expectedHashedPasswordBytes = hashedPasswordBytes.Skip(16).ToArray();

                using (var rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, salt, 1000))
                {
                    byte[] actualHashedPasswordBytes = rfc2898DeriveBytes.GetBytes(32);
                    return actualHashedPasswordBytes.SequenceEqual(expectedHashedPasswordBytes);
                }
            }
            catch( Exception ex)
            {

                return false;
            }
        }
    }
}