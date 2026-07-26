using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

namespace TqrLabKit.SmartCard.Desfire.Utils
{
    public static class DesCrypto
    {
        public static byte[] Encrypt(byte[] key, byte[] iv, byte[] input) => ProcessCipher(true, input, key, iv);
        public static byte[] Decrypt(byte[] key, byte[] iv, byte[] input) => ProcessCipher(false, input, key, iv);

        /// <summary>
        /// Performs block-by-block DES/3DES CBC encryption, but using raw block decryption (deciphering).
        /// This is the "CBC send mode with decryption" required by legacy DES/3DES DESFire commands (e.g. ChangeKey).
        /// </summary>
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