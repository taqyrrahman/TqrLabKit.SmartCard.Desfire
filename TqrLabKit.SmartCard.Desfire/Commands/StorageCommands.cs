using System;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        /// <summary>
        /// Retrieves the amount of free storage space remaining on the card.
        /// </summary>
        /// <returns>A byte array containing the available storage size in bytes (typically 3 or 4 bytes representing a little-endian integer).</returns>
        public byte[] GetStorageSizeLeft()
        {
            var response = IsoReader.DfTransmit(DfConstants.Cmd.GetStorageSizeLeft, Array.Empty<byte>());
            return response.GetData();
        }
    }
}