using System;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Utils;

namespace TqrLabKit.SmartCard.Desfire.Commands.Auth
{
    /// <summary>
    /// Implements ISO 7816 DESFire authentication using DES or 3-key 3DES encryption.
    /// ISO authentication supports both 16-byte (2-key 3DES) and 24-byte (3-key 3DES) keys,
    /// providing stronger cryptographic security than native authentication.
    /// </summary>
    public class AuthenticateIso : BaseDfAuth
    {
        /// <summary>
        /// Initializes a new instance of <see cref="AuthenticateIso"/>.
        /// </summary>
        /// <param name="reader">An <see cref="IsoReader"/> instance configured for smart card communication.</param>
        /// <param name="rndSize">The size of random numbers to use (typically 8 for 16-byte keys or 16 for 24-byte keys).</param>
        public AuthenticateIso(IsoReader reader, int rndSize) : base(reader, rndSize, DfConstants.Cmd.Auth.Iso)
        {
        }

        /// <summary>
        /// Decrypts data using DES/3DES in CBC mode.
        /// </summary>
        protected override byte[] Decrypt(byte[] key, byte[] iv, byte[] input) => DesCrypto.Decrypt(key, iv, input);

        /// <summary>
        /// Encrypts data using DES/3DES in CBC mode.
        /// </summary>
        protected override byte[] Encrypt(byte[] key, byte[] iv, byte[] input) => DesCrypto.Encrypt(key, iv, input);

        /// <summary>
        /// Derives the ISO authentication session key from RndA and RndB.
        /// For 24-byte keys with 16-byte random numbers, creates a 24-byte session key.
        /// Otherwise creates a 16-byte session key. Odd parity bits are cleared.
        /// </summary>
        protected override byte[] GetSessionKey(byte[] key)
        {
            byte[] sessionKey;
            if (key.Length == 24 && RndA.Length == 16)
            {
                sessionKey = new byte[24];
                Array.Copy(RndA, 0, sessionKey, 0, 4);
                Array.Copy(RndB, 0, sessionKey, 4, 4);
                Array.Copy(RndA, 6, sessionKey, 8, 4);
                Array.Copy(RndB, 6, sessionKey, 12, 4);
                Array.Copy(RndA, 12, sessionKey, 16, 4);
                Array.Copy(RndB, 12, sessionKey, 20, 4);
            }
            else
            {
                sessionKey = new byte[16];
                Array.Copy(RndA, 0, sessionKey, 0, 4);
                Array.Copy(RndB, 0, sessionKey, 4, 4);
                Array.Copy(RndA, 4, sessionKey, 8, 4);
                Array.Copy(RndB, 4, sessionKey, 12, 4);
            }

            for (var i = 0; i < sessionKey.Length; i++)
            {
                sessionKey[i] &= 0xFE;
            }

            return sessionKey;
        }
    }
}