using System;
using TqrLabKit.SmartCard.Desfire.Commands.Auth;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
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

        public byte[] AuthenticateIso(byte keyNo, byte[] key)
        {
            var rndSize = key.Length == 24 ? 16 : 8;
            var auth = new AuthenticateIso(IsoReader, rndSize);
            return auth.Authenticate(keyNo, key);
        }

        public byte[] AuthenticateAes(byte keyNo, byte[] key)
        {
            var auth = new AuthenticateAes(IsoReader);
            return auth.Authenticate(keyNo, key);
        }
    }
}