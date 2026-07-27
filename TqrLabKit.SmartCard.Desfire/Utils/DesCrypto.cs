using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

namespace TqrLabKit.SmartCard.Desfire.Utils
{
    /// <summary>
    /// Provides DES and 3DES encryption/decryption utilities for MIFARE DESFire card cryptographic operations.
    /// Supports both standard CBC mode and the legacy "CBC send mode with decryption" used by DESFire commands.
    /// Keys can be 16 bytes (2-key 3DES) or 24 bytes (3-key 3DES); 16-byte keys are automatically expanded.
    /// </summary>
    public static class DesCrypto
    {
        /// <summary>
        /// Encrypts data using DES/3DES in CBC mode.
        /// </summary>
        /// <param name="key">The encryption key (16 bytes for 2K3DES or 24 bytes for 3K3DES; 16-byte keys are expanded to 24 bytes).</param>
        /// <param name="iv">The initialization vector (8 bytes for DES/3DES).</param>
        /// <param name="input">The plaintext data to encrypt (should be a multiple of 8 bytes).</param>
        /// <returns>The encrypted ciphertext data.</returns>
        public static byte[] Encrypt(byte[] key, byte[] iv, byte[] input) => ProcessCipher(true, input, key, iv);

        /// <summary>
        /// Decrypts data using DES/3DES in CBC mode.
        /// </summary>
        /// <param name="key">The decryption key (16 bytes for 2K3DES or 24 bytes for 3K3DES; 16-byte keys are expanded to 24 bytes).</param>
        /// <param name="iv">The initialization vector (8 bytes for DES/3DES).</param>
        /// <param name="input">The ciphertext data to decrypt (should be a multiple of 8 bytes).</param>
        /// <returns>The decrypted plaintext data.</returns>
        public static byte[] Decrypt(byte[] key, byte[] iv, byte[] input) => ProcessCipher(false, input, key, iv);

        /// <summary>
        /// Performs block-by-block DES/3DES CBC encryption using raw block decryption (deciphering).
        /// This implements the special "CBC send mode with decryption" required by legacy DESFire commands such as ChangeKey.
        /// This mode is used for secure key transmission and other sensitive operations on DESFire cards.
        /// </summary>
        /// <param name="key">The encryption key (16 bytes for 2K3DES or 24 bytes for 3K3DES; 16-byte keys are expanded to 24 bytes).</param>
        /// <param name="iv">The initialization vector (8 bytes for DES/3DES).</param>
        /// <param name="plaintext">The plaintext data to encrypt (should be a multiple of 8 bytes).</param>
        /// <returns>The encrypted ciphertext data using the CBC send mode with decryption.</returns>
        public static byte[] EncryptCbcDecrypt(byte[] key, byte[] iv, byte[] plaintext)
        {
            var engine = new DesEdeEngine();
            engine.Init(false, new KeyParameter(NormalizeKey(key)));

            var ciphertext = new byte[plaintext.Length];
            var previousBlock = (byte[])iv.Clone();
            var block = new byte[8];

            for (var i = 0; i < plaintext.Length; i += 8)
            {
                for (var j = 0; j < 8; j++)
                {
                    block[j] = (byte)(plaintext[i + j] ^ previousBlock[j]);
                }

                engine.ProcessBlock(block, 0, ciphertext, i);
                Array.Copy(ciphertext, i, previousBlock, 0, 8);
            }

            return ciphertext;
        }

        private static byte[] ProcessCipher(bool isEncrypt, byte[] input, byte[] key, byte[] iv)
        {
            var cipher = new BufferedBlockCipher(new CbcBlockCipher(new DesEdeEngine()));
            cipher.Init(isEncrypt, new ParametersWithIV(new KeyParameter(NormalizeKey(key)), iv));
            var output = new byte[cipher.GetOutputSize(input.Length)];
            var offset = cipher.ProcessBytes(input, 0, input.Length, output, 0);
            cipher.DoFinal(output, offset);
            return output;
        }

        private static byte[] NormalizeKey(byte[] key)
        {
            if (key.Length == 24) return key;
            var normalized = new byte[24];
            Buffer.BlockCopy(key, 0, normalized, 0, 16);
            Buffer.BlockCopy(key, 0, normalized, 16, 8);
            return normalized;
        }
    }
}