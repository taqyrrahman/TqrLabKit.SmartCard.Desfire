namespace TqrLabKit.SmartCard.Desfire.DfConstants
{
    /// <summary>
    /// Contains DESFire status word (SW) values returned in ISO 7816-4 APDU responses.
    /// Status words consist of two bytes (SW1 and SW2) indicating command success or error conditions.
    /// </summary>
    public static class Sw
    {
        /// <summary>
        /// Status word SW1 value for DESFire proprietary responses (0x91).
        /// DESFire commands use this non-standard SW1 value instead of the ISO standard 0x61/0x62.
        /// </summary>
        public const byte Sw1Desfire = 0x91;

        /// <summary>
        /// Status word SW2 value indicating successful command execution (0x00).
        /// Combined with Sw1Desfire (0x91 0x00) indicates the command completed successfully.
        /// </summary>
        public const byte Sw2Ok = 0x00;

        /// <summary>
        /// Status word SW2 value indicating additional data frames are available (0xAF).
        /// Combined with Sw1Desfire (0x91 0xAF) indicates the response data spans multiple frames,
        /// and the Additional Frame command must be sent to retrieve the remaining data.
        /// </summary>
        public const byte Sw2AdditionalFrame = 0xAF;
    }
}