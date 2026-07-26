using System;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Utils;

namespace TqrLabKit.SmartCard.Desfire.Commands.Auth
{
    public class AuthenticateAes : BaseDfAuth
    {
        public AuthenticateAes(IsoReader isoReader) : base(isoReader, 16, DfConstants.Cmd.Auth.Aes)
        {
        }

        protected override byte[] Decrypt(byte[] key, byte[] iv, byte[] input) => AesCrypto.Decrypt(key, iv, input);

        protected override byte[] Encrypt(byte[] key, byte[] iv, byte[] input) => AesCrypto.Encrypt(key, iv, input);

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