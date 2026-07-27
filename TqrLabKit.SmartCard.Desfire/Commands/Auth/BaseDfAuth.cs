using System;
using System.Linq;
using System.Security.Cryptography;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands.Auth
{
    /// <summary>
    /// Base class for DESFire authentication implementations.
    /// Provides the three-phase authentication protocol used by all DESFire authentication methods (Native, ISO, AES).
    /// Subclasses implement specific encryption algorithms (DES/3DES or AES) by overriding the encryption/decryption methods.
    /// </summary>
    public abstract class BaseDfAuth
    {
        private readonly byte _authInstruction;
        private static int _rndSize;
        private IsoReader IsoReader { get; }

        internal byte[] RndA;
        internal byte[] RndB;
        private byte[] _encRndB;

        internal BaseDfAuth(IsoReader isoReader, int rndSize, byte authInstruction)
        {
            _authInstruction = authInstruction;
            _rndSize = rndSize;

            IsoReader = isoReader ?? throw new ArgumentNullException(nameof(isoReader));
        }

        /// <summary>
        /// Performs the complete three-phase DESFire authentication protocol with the card.
        /// </summary>
        /// <param name="keyNo">The key number (0-14) to authenticate with (typically 0 for the master key).</param>
        /// <param name="key">The authentication key bytes (size depends on the authentication type: 16 or 24 bytes).</param>
        /// <returns>A session key derived from the mutual authentication exchange, used for encrypting subsequent commands.</returns>
        /// <exception cref="Exception">Thrown when authentication fails or when communication errors occur.</exception>
        public byte[] Authenticate(byte keyNo, byte[] key)
        {
            Phase1(keyNo, key);
            Phase2();
            Phase3(key);
            return GetSessionKey(key);
        }

        /// <summary>
        /// Decrypts data using the authentication method's encryption algorithm.
        /// </summary>
        /// <param name="key">The encryption key.</param>
        /// <param name="iv">The initialization vector.</param>
        /// <param name="input">The encrypted data to decrypt.</param>
        /// <returns>The decrypted plaintext data.</returns>
        protected abstract byte[] Decrypt(byte[] key, byte[] iv, byte[] input);

        /// <summary>
        /// Encrypts data using the authentication method's encryption algorithm.
        /// </summary>
        /// <param name="key">The encryption key.</param>
        /// <param name="iv">The initialization vector.</param>
        /// <param name="input">The plaintext data to encrypt.</param>
        /// <returns>The encrypted ciphertext data.</returns>
        protected abstract byte[] Encrypt(byte[] key, byte[] iv, byte[] input);

        /// <summary>
        /// Derives the session key from the authentication random numbers (RndA and RndB).
        /// Different authentication methods use different derivation algorithms.
        /// </summary>
        /// <param name="key">The authentication key (used in some derivations).</param>
        /// <returns>The derived session key for use in subsequent encrypted commands.</returns>
        protected abstract byte[] GetSessionKey(byte[] key);

        private void Phase1(byte keyNo, byte[] key)
        {
            var phase1 = IsoReader.DfTransmit(_authInstruction, new[] { keyNo });

            _encRndB = phase1.GetData() ?? Array.Empty<byte>();
            if (_encRndB.Length != _rndSize)
                throw new Exception($"Expected {_rndSize}-byte encrypted RndB, got {_encRndB.Length} bytes.");

            RndB = Decrypt(key, new byte[_authInstruction == DfConstants.Cmd.Auth.Aes ? 16 : 8], _encRndB);
        }

        private void Phase2()
        {
            var randomBytes = new byte[_rndSize];
            using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(randomBytes);
            RndA = randomBytes;
        }

        private void Phase3(byte[] key)
        {
            var plainPhase3Payload = RndA.Concat(RotateLeft(RndB)).ToArray();
            var encryptPhase3Iv = new byte[_rndSize];
            switch (_authInstruction)
            {
                case DfConstants.Cmd.Auth.Aes:
                    encryptPhase3Iv = _encRndB;
                    break;
                case DfConstants.Cmd.Auth.Iso:
                    encryptPhase3Iv = new ArraySegment<byte>(_encRndB, _encRndB.Length - 8, 8).ToArray();
                    break;
            }

            var encryptedPhase3Payload = Encrypt(key, encryptPhase3Iv, plainPhase3Payload);
            var phase3 = IsoReader.DfTransmit(DfConstants.Cmd.AdditionalFrame, encryptedPhase3Payload);
            var encLeftRotatedRndA = phase3.GetData() ?? Array.Empty<byte>();
            var decryptPhase3Iv = new byte[_rndSize];
            switch (_authInstruction)
            {
                case DfConstants.Cmd.Auth.Aes:
                    decryptPhase3Iv = new ArraySegment<byte>(encryptedPhase3Payload, 16, 16).ToArray();
                    break;
                case DfConstants.Cmd.Auth.Iso:
                    decryptPhase3Iv = new ArraySegment<byte>(encryptedPhase3Payload, encryptedPhase3Payload.Length - 8, 8).ToArray();
                    break;
            }

            var leftRotatedRndA = Decrypt(key, decryptPhase3Iv, encLeftRotatedRndA);
            if (!leftRotatedRndA.SequenceEqual(RotateLeft(RndA)))
                throw new Exception("Authentication failed: card cryptogram invalid.");
        }

        private static byte[] RotateLeft(byte[] input)
        {
            var rotated = new byte[input.Length];
            Array.Copy(input, 1, rotated, 0, input.Length - 1);
            rotated[input.Length - 1] = input[0];
            return rotated;
        }
    }
}