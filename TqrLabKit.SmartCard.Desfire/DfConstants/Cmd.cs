namespace TqrLabKit.SmartCard.Desfire.DfConstants
{
    public static class Cmd
    {
        public const byte GetKeySettings = 0x45;
        public const byte SelectApplication = 0x5A;
        public const byte GetVersion = 0x60;
        public const byte GetApplicationIds = 0x6A;
        public const byte GetStorageSizeLeft = 0x6E;
        public const byte AdditionalFrame = 0xAF;
        public const byte ChangeKey = 0xC4;

        public const byte CreateApplication = 0xCA;
        public const byte DeleteApplication = 0xDA;

        public static class Auth
        {
            public const byte Native = 0x0A;
            public const byte Iso = 0x1A;
            public const byte Aes = 0xAA;
        }
    }
}