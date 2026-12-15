using NcmToolManager.Library.DataAccess;
using NcmToolManager.Library.Models;
using System;
using System.Security.Cryptography;

namespace NcmToolManager.Library.Functions
{
    public class PasswordHandling
    {
        private const int SaltSize = 16;
        private const int HashSize = 16;
        private const int Iterations = 10000;

        public static PasswordModel EncryptPassword(string plainPassword)
        {
            byte[] salt = GenerateSalt();
            byte[] hash = ComputeHash(plainPassword, salt);

            return new PasswordModel(Convert.ToBase64String(hash), Convert.ToBase64String(salt)); ;
        }
        public static bool VerifyUser( string username )
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            return SqlServerAccess.ReadLoginFromDb(new LoginModel { UserName = username }) != null;
        }
        public static bool VerifyPassword( string username, string password )
        {
            if (string.IsNullOrWhiteSpace(username) || password == null)
                return false;

            LoginModel? fullUser = SqlServerAccess.ReadLoginFromDb(new LoginModel { UserName = username });
            if (fullUser == null)
                return false;

            byte[] salt = Convert.FromBase64String(fullUser.Salt);
            byte[] storedHash = Convert.FromBase64String(fullUser.Password);
            byte[] inputHash = ComputeHash(password, salt);

            return SlowEquals(storedHash, inputHash);
        }
        private static byte[] GenerateSalt()
        {
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                 byte[] salt = new byte[SaltSize];
                 rng.GetBytes(salt);
                return salt;
            }
        }

        private static byte[] ComputeHash(string password, byte[] salt)
        {
            // SHA1 is kept explicitly so hashes created before the .NET 8 upgrade still verify.
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA1, HashSize);

            byte[] result = new byte[SaltSize + HashSize];
            Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
            Buffer.BlockCopy(hash, 0, result, SaltSize, HashSize);

            return result;
        }
        private static bool SlowEquals(byte[] storedHash, byte[] inputHash)
        {
            int diff = storedHash.Length ^ inputHash.Length;

            for (int i = 0; i < storedHash.Length && i < inputHash.Length; i++)
            {
                diff |= storedHash[i] ^ inputHash[i];
            }

            return diff == 0;
        }
    }
}
