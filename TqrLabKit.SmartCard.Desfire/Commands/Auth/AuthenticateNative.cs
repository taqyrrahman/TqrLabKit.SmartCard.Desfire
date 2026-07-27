using System;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Utils;

namespace TqrLabKit.SmartCard.Desfire.Commands.Auth
{
    /// <summary>
    /// Implements native DESFire authentication using DES or 2-key 3DES encryption.
    /// Native authentication is the original authentication method for MIFARE DESFire cards,
    /// supporting 16-byte keys (single-DES with doubled halves or 2-key 3DES).
    /// </summary>
    public class AuthenticateNative : BaseDfAuth
    {
        /// <summary>
        /// Initializes a new instance of <see cref="AuthenticateNative"/>.
        /// </summary>
        /// <param name="reader">An <see cref="IsoReader"/> instance configured for smart card communication.</param>
        public AuthenticateNative(IsoReader reader) : base(reader, 8, DfConstants.Cmd.Auth.Native)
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
        /// Derives the native authentication session key from RndA and RndB.
        /// The session key is constructed by interleaving bytes from RndA and RndB with odd parity bits cleared.
        /// </summary>
        protected override byte[] GetSessionKey(byte[] key)
        {
            var sessionKey = new byte[16];
            Array.Copy(RndA, 0, sessionKey, 0, 4);
            Array.Copy(RndB, 0, sessionKey, 4, 4);
            Array.Copy(RndA, 0, sessionKey, 8, 4);
            Array.Copy(RndB, 0, sessionKey, 12, 4);

            for (var i = 0; i < 16; i++)
            {
                sessionKey[i] &= 0xFE;
            }

            return sessionKey;
        }
    }
}