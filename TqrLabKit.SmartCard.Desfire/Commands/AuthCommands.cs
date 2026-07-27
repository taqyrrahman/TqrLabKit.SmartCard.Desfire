using System;
using TqrLabKit.SmartCard.Desfire.Commands.Auth;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        /// <summary>
        /// Performs native DESFire authentication using DES or 2-key 3DES encryption.
        /// Native authentication is the original authentication method for MIFARE DESFire cards.
        /// </summary>
        /// <param name="keyNo">The key number (0-14) to use for authentication (typically 0 for the master key).</param>
        /// <param name="key">The authentication key (must be exactly 16 bytes for DES/2K3DES). 
        /// For single-DES keys, the 8-byte key should be duplicated to fill 16 bytes.</param>
        /// <returns>A byte array containing the session key derived from the authentication process.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the key length exceeds 16 bytes. Use <see cref="AuthenticateIso"/> for 24-byte keys.</exception>
        public byte[] AuthenticateNative(byte keyNo, byte[] key)
        {
            if (key.Length > 16)
            {
                throw new InvalidOperationException(
                    "Native authentication only supports 16-byte keys. Use AuthenticateIso for 24-byte keys.");
            }

            var auth = new AuthenticateNative(IsoReader);
            return auth.Authenticate(keyNo, key);
        }

        /// <summary>
        /// Performs ISO DESFire authentication using DES or 3-key 3DES encryption.
        /// ISO authentication is an enhanced authentication method supporting larger keys.
        /// </summary>
        /// <param name="keyNo">The key number (0-14) to use for authentication (typically 0 for the master key).</param>
        /// <param name="key">The authentication key (must be 16 bytes for 2K3DES or 24 bytes for 3K3DES).</param>
        /// <returns>A byte array containing the session key derived from the authentication process.</returns>
        public byte[] AuthenticateIso(byte keyNo, byte[] key)
        {
            var rndSize = key.Length == 24 ? 16 : 8;
            var auth = new AuthenticateIso(IsoReader, rndSize);
            return auth.Authenticate(keyNo, key);
        }

        /// <summary>
        /// Performs AES (Advanced Encryption Standard) authentication.
        /// AES authentication provides modern cryptographic security for MIFARE DESFire EV1 and later cards.
        /// </summary>
        /// <param name="keyNo">The key number (0-14) to use for authentication (typically 0 for the master key).</param>
        /// <param name="key">The AES-128 authentication key (must be exactly 16 bytes).</param>
        /// <returns>A byte array containing the session key derived from the authentication process.</returns>
        public byte[] AuthenticateAes(byte keyNo, byte[] key)
        {
            var auth = new AuthenticateAes(IsoReader);
            return auth.Authenticate(keyNo, key);
        }
    }
}