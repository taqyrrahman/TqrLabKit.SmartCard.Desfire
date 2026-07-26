using System;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Utils;

namespace TqrLabKit.SmartCard.Desfire.Commands.Auth
{
    public class AuthenticateNative : BaseDfAuth
    {
        public AuthenticateNative(IsoReader reader) : base(reader, 8, DfConstants.Cmd.Auth.Native)
        {
        }

        protected override byte[] Decrypt(byte[] key, byte[] iv, byte[] input) => DesCrypto.Decrypt(key, iv, input);

        protected override byte[] Encrypt(byte[] key, byte[] iv, byte[] input) => DesCrypto.Encrypt(key, iv, input);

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