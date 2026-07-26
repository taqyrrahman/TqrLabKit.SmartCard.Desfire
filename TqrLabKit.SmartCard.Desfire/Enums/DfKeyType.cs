namespace TqrLabKit.SmartCard.Desfire.Enums
{
    public enum DfKeyType
    {
        DesOrTwoDes = 0x00, // Single-DES (8-byte key) / 2-key 3DES (16-byte key) — same encoding for the master key
        ThreeDes = 0x40, // 3-key 3DES (24-byte key)
        Aes = 0x80, // AES-128 (16-byte key)
    }
}