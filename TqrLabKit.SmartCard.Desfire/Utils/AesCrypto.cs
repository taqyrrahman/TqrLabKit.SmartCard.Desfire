using System.Security.Cryptography;

namespace TqrLabKit.SmartCard.Desfire.Utils
{
    public static class AesCrypto
    {
        public static byte[] Encrypt(byte[] key, byte[] iv, byte[] input)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.None;
                using (var encryptor = aes.CreateEncryptor())
                {
                    return encryptor.TransformFinalBlock(input, 0, input.Length);
                }
            }
        }

        public static byte[] Decrypt(byte[] key, byte[] iv, byte[] input)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.None;
                using (var decryptor = aes.CreateDecryptor())
                {
                    return decryptor.TransformFinalBlock(input, 0, input.Length);
                }
            }
        }
    }
}