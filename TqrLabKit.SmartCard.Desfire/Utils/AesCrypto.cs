using System.Security.Cryptography;

namespace TqrLabKit.SmartCard.Desfire.Utils
{
    /// <summary>
    /// Provides AES (Advanced Encryption Standard) encryption/decryption utilities for MIFARE DESFire card cryptographic operations.
    /// Supports AES-128 in CBC mode with no padding, which is required for DESFire authentication and key management.
    /// </summary>
    public static class AesCrypto
    {
        /// <summary>
        /// Encrypts data using AES-128 in CBC mode with no padding.
        /// </summary>
        /// <param name="key">The AES-128 encryption key (must be exactly 16 bytes).</param>
        /// <param name="iv">The initialization vector (16 bytes for AES).</param>
        /// <param name="input">The plaintext data to encrypt (should be a multiple of 16 bytes since no padding is applied).</param>
        /// <returns>The encrypted ciphertext data.</returns>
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

        /// <summary>
        /// Decrypts data using AES-128 in CBC mode with no padding.
        /// </summary>
        /// <param name="key">The AES-128 decryption key (must be exactly 16 bytes).</param>
        /// <param name="iv">The initialization vector (16 bytes for AES).</param>
        /// <param name="input">The ciphertext data to decrypt (should be a multiple of 16 bytes since no padding is applied).</param>
        /// <returns>The decrypted plaintext data.</returns>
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