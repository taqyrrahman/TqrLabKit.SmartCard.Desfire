namespace TqrLabKit.SmartCard.Desfire.Enums
{
    /// <summary>
    /// Specifies the authentication method used to authenticate with a MIFARE DESFire card.
    /// Different authentication types use different cryptographic protocols and are compatible with different key types.
    /// </summary>
    public enum DfAuthType
    {
        /// <summary>
        /// Native DESFire authentication method.
        /// The original authentication protocol for MIFARE DESFire cards, supporting DES and 2-key 3DES keys.
        /// </summary>
        Native = 0x00,

        /// <summary>
        /// ISO 7816 DESFire authentication method.
        /// Enhanced authentication method supporting DES, 2-key 3DES, and 3-key 3DES keys.
        /// </summary>
        Iso = 0x01,

        /// <summary>
        /// AES (Advanced Encryption Standard) authentication method.
        /// Modern authentication method supporting AES-128 keys.
        /// Available on MIFARE DESFire EV1 and later cards.
        /// </summary>
        Aes = 0x02,
    }
}