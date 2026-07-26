using System;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Enums;
using TqrLabKit.SmartCard.Desfire.Extensions;
using TqrLabKit.SmartCard.Desfire.Utils;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        public Response ChangeMasterKey(DfAuthType authType, byte[] sessionKey, byte[] newKey,
            byte? newKeyVersion = null)
        {
            if (newKey.Length != 16 && newKey.Length != 24)
                throw new ArgumentException("New key must be 16 or 24 bytes.", nameof(newKey));

            if (newKeyVersion.HasValue && newKey.Length != 16)
                throw new ArgumentException("New AES key must be 16 bytes.", nameof(newKey));

            var newKeyType = (byte)(newKeyVersion.HasValue ? 0x80 : newKey.Length == 24 ? 0x40 : 0x00);
            var addByte = newKeyVersion.HasValue ? 1 : 0;
            byte[] crcData;
            byte[] plaintext;
            byte[] encryptedData;

            if (authType == DfAuthType.Aes)
            {
                crcData = new byte[2 + newKey.Length + addByte];
                crcData[0] = DfConstants.Cmd.ChangeKey;
                crcData[1] = newKeyType;
                Array.Copy(newKey, 0, crcData, 2, newKey.Length);
                if (newKeyVersion.HasValue) crcData[2 + newKey.Length] = newKeyVersion.Value;

                var crc32 = BitConverter.GetBytes(~BitConverter.ToUInt32(_crc32Factory.ComputeHash(crcData).Hash, 0));

                plaintext = new byte[32];
                Array.Copy(newKey, 0, plaintext, 0, newKey.Length);
                plaintext[newKey.Length] = newKeyVersion ?? 0x00;
                Array.Copy(crc32, 0, plaintext, newKey.Length + addByte, 4);

                encryptedData = AesCrypto.Encrypt(sessionKey, new byte[16], plaintext);
            }
            else if (authType == DfAuthType.Iso)
            {
                crcData = new byte[2 + newKey.Length + addByte];
                crcData[0] = DfConstants.Cmd.ChangeKey;
                crcData[1] = newKeyType;
                Array.Copy(newKey, 0, crcData, 2, newKey.Length);
                if (newKeyVersion.HasValue) crcData[2 + newKey.Length] = newKeyVersion.Value;
                var crc32 = BitConverter.GetBytes(~BitConverter.ToUInt32(_crc32Factory.ComputeHash(crcData).Hash, 0));
                plaintext = new byte[newKey.Length == 16 ? 24 : 32];

                Array.Copy(newKey, 0, plaintext, 0, newKey.Length);
                plaintext[newKey.Length] = newKeyVersion ?? 0x00;
                Array.Copy(crc32, 0, plaintext, newKey.Length + addByte, 4);
                encryptedData = DesCrypto.Encrypt(sessionKey, new byte[8], plaintext);
            }
            else
            {
                crcData = new byte[newKey.Length + addByte];
                Array.Copy(newKey, 0, crcData, 0, newKey.Length);
                if (newKeyVersion.HasValue) crcData[newKey.Length] = newKeyVersion.Value;
                var crc16 = _crc16Factory.ComputeHash(crcData).Hash;

                plaintext = new byte[newKey.Length == 16 ? 24 : 32];
                Array.Copy(newKey, 0, plaintext, 0, newKey.Length);
                plaintext[newKey.Length] = newKeyVersion ?? 0x00;
                Array.Copy(crc16, 0, plaintext, newKey.Length + addByte, 2);
                encryptedData = DesCrypto.EncryptCbcDecrypt(sessionKey, new byte[8], plaintext);
            }

            var payloadData = new byte[1 + encryptedData.Length];
            payloadData[0] = newKeyType;
            Array.Copy(encryptedData, 0, payloadData, 1, encryptedData.Length);
            var response = IsoReader.DfTransmit(DfConstants.Cmd.ChangeKey, payloadData);
            return response;
        }
    }
}