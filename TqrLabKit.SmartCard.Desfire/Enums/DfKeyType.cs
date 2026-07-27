namespace TqrLabKit.SmartCard.Desfire.Enums
{
    /// <summary>
    /// Specifies the type of encryption key used for authentication and key management on a MIFARE DESFire card.
    /// Different key types support different key sizes and encryption algorithms.
    /// </summary>
    public enum DfKeyType
    {
        /// <summary>
        /// Single-DES (8-byte key) or 2-key 3DES (16-byte key).
        /// This is the original key type for MIFARE DESFire cards.
        /// Note: Single-DES keys are encoded the same way as 2-key 3DES in the master key configuration.
        /// </summary>
        DesOrTwoDes = 0x00,

        /// <summary>
        /// 3-key 3DES (24-byte key).
        /// Provides stronger encryption than 2-key 3DES with three independent key parts.
        /// </summary>
        ThreeDes = 0x40,

        /// <summary>
        /// AES-128 (16-byte key).
        /// Modern symmetric encryption algorithm providing stronger cryptographic security.
        /// Available on MIFARE DESFire EV1 and later cards.
        /// </summary>
        Aes = 0x80,
    }
}