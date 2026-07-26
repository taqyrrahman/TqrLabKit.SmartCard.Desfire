using System;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Utils;

namespace TqrLabKit.SmartCard.Desfire.Commands.Auth
{
    public class AuthenticateIso : BaseDfAuth
    {
        public AuthenticateIso(IsoReader reader, int rndSize) : base(reader, rndSize, DfConstants.Cmd.Auth.Iso)
        {
        }

        protected override byte[] Decrypt(byte[] key, byte[] iv, byte[] input) => DesCrypto.Decrypt(key, iv, input);

        protected override byte[] Encrypt(byte[] key, byte[] iv, byte[] input) => DesCrypto.Encrypt(key, iv, input);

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