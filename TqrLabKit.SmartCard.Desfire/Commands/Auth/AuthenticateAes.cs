using System;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Utils;

namespace TqrLabKit.SmartCard.Desfire.Commands.Auth
{
    /// <summary>
    /// Implements AES (Advanced Encryption Standard) authentication for DESFire cards.
    /// AES authentication provides modern cryptographic security using AES-128.
    /// Available on MIFARE DESFire EV1 and later card versions.
    /// </summary>
    public class AuthenticateAes : BaseDfAuth
    {
        /// <summary>
        /// Initializes a new instance of <see cref="AuthenticateAes"/>.
        /// </summary>
        /// <param name="isoReader">An <see cref="IsoReader"/> instance configured for smart card communication.</param>
        public AuthenticateAes(IsoReader isoReader) : base(isoReader, 16, DfConstants.Cmd.Auth.Aes)
        {
        }

        /// <summary>
        /// Decrypts data using AES-128 in CBC mode.
        /// </summary>
        protected override byte[] Decrypt(byte[] key, byte[] iv, byte[] input) => AesCrypto.Decrypt(key, iv, input);

        /// <summary>
        /// Encrypts data using AES-128 in CBC mode.
        /// </summary>
        protected override byte[] Encrypt(byte[] key, byte[] iv, byte[] input) => AesCrypto.Encrypt(key, iv, input);

        /// <summary>
        /// Derives the AES authentication session key from RndA and RndB.
        /// The session key is constructed from bytes 0-3 and 12-15 of both random numbers.
        /// </summary>
        protected override byte[] GetSessionKey(byte[] key)
        {
            var sessionKey = new byte[16];
            Array.Copy(RndA, 0, sessionKey, 0, 4);
            Array.Copy(RndB, 0, sessionKey, 4, 4);
            Array.Copy(RndA, 12, sessionKey, 8, 4);
            Array.Copy(RndB, 12, sessionKey, 12, 4);

            return sessionKey;
        }
    }
}