namespace TqrLabKit.SmartCard.Desfire.DfConstants
{
    /// <summary>
    /// Contains DESFire APDU instruction codes for all supported commands.
    /// These are the byte values used as the instruction code (INS) field in ISO 7816-4 APDUs.
    /// </summary>
    public static class Cmd
    {
        /// <summary>
        /// Instruction code for the Get Key Settings command (0x45).
        /// Retrieves key configuration and access rights for the current application or card.
        /// </summary>
        public const byte GetKeySettings = 0x45;

        /// <summary>
        /// Instruction code for the Select Application command (0x5A).
        /// Selects an application on the card for subsequent operations.
        /// </summary>
        public const byte SelectApplication = 0x5A;

        /// <summary>
        /// Instruction code for the Get Version command (0x60).
        /// Retrieves hardware and software version information about the card.
        /// </summary>
        public const byte GetVersion = 0x60;

        /// <summary>
        /// Instruction code for the Get Application IDs command (0x6A).
        /// Retrieves a list of all application IDs stored on the card.
        /// </summary>
        public const byte GetApplicationIds = 0x6A;

        /// <summary>
        /// Instruction code for the Get Storage Size Left command (0x6E).
        /// Retrieves the amount of free storage space remaining on the card.
        /// </summary>
        public const byte GetStorageSizeLeft = 0x6E;

        /// <summary>
        /// Instruction code for the Additional Frame command (0xAF).
        /// Used to request additional frames when a response spans multiple frames.
        /// </summary>
        public const byte AdditionalFrame = 0xAF;

        /// <summary>
        /// Instruction code for the Change Key command (0xC4).
        /// Changes the master key or application key on the card (requires prior authentication).
        /// </summary>
        public const byte ChangeKey = 0xC4;

        /// <summary>
        /// Instruction code for the Create Application command (0xCA).
        /// Creates a new application on the card.
        /// </summary>
        public const byte CreateApplication = 0xCA;

        /// <summary>
        /// Instruction code for the Delete Application command (0xDA).
        /// Deletes an existing application from the card.
        /// </summary>
        public const byte DeleteApplication = 0xDA;

        /// <summary>
        /// Contains instruction codes for DESFire authentication commands.
        /// </summary>
        public static class Auth
        {
            /// <summary>
            /// Instruction code for Native DESFire authentication (0x0A).
            /// Uses the original DESFire authentication method with DES/3DES encryption.
            /// </summary>
            public const byte Native = 0x0A;

            /// <summary>
            /// Instruction code for ISO 7816 DESFire authentication (0x1A).
            /// Uses ISO 7816 authentication method with DES/3DES encryption.
            /// </summary>
            public const byte Iso = 0x1A;

            /// <summary>
            /// Instruction code for AES DESFire authentication (0xAA).
            /// Uses modern AES-128 encryption for authentication (DESFire EV1 and later).
            /// </summary>
            public const byte Aes = 0xAA;
        }
    }
}