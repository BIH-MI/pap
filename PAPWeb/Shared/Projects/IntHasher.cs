// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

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