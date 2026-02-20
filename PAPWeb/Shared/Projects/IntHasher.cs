using System.Security.Cryptography;
using System.Text;

namespace PAP.Web.Shared.Projects
{
    public class IntHasher
    {
        private readonly byte[] _salt;
        public IntHasher(IConfiguration configuration)
        {
            var saltString = configuration["Hashing:Salt"];
            if (string.IsNullOrEmpty(saltString))
            {
                throw new InvalidOperationException("Hashing Salt is not configured.");
            }

            _salt = Convert.FromBase64String(saltString);
        }


        /// <summary>
        /// Generates a SHA-256 hash for an int ID with a fixed salt
        /// </summary>
        public string HashInt(int id)
        {
            // Int32 → Bytearray
            byte[] idBytes = BitConverter.GetBytes(id);
            byte[] inputBytes = new byte[idBytes.Length + _salt.Length];

            Buffer.BlockCopy(idBytes, 0, inputBytes, 0, idBytes.Length);
            Buffer.BlockCopy(_salt, 0, inputBytes, idBytes.Length, _salt.Length);

            byte[] hashBytes = SHA256.HashData(inputBytes);

            // return hex string
            StringBuilder sb = new();
            foreach (byte b in hashBytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}