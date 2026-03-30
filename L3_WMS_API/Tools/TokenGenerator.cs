using System.Security.Cryptography;
using System.Text;

namespace L3_WMS_API.Tools
{
    public class TokenGenerator
    {

        public static string GetStringToken()
        {
            byte[] UUID = GenerateUUID();
            string token = ComputeSha256Hash(UUID);
            return token;

        }

        private static byte[] GenerateUUID()
        {
            byte[] storageUUID = new byte[16];
            var generator = RandomNumberGenerator.Create();
            generator.GetBytes(storageUUID);
            return storageUUID;
        }

        private static string ComputeSha256Hash(byte[] rawData)
        {
            //Convert the input string to a byte array
            //byte[] inputBytes = Encoding.UTF8.GetBytes(rawData);

            // Compute the hash of the byte array
            byte[] hashBytes = SHA256.HashData(rawData);

            // Convert the hash byte array to a hexadecimal string
            return Convert.ToHexString(hashBytes);
        }

    }
}
