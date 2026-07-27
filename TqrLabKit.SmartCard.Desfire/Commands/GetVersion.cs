using System;
using System.Collections.Generic;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        /// <summary>
        /// Retrieves version and hardware information about the MIFARE DESFire card.
        /// The response contains details such as hardware version, software version, serial number, and batch number.
        /// The response may span multiple frames.
        /// </summary>
        /// <returns>A list of byte arrays containing the version information. 
        /// Concatenate the results to get the complete version data (typically 28 bytes total for DESFire EV1).</returns>
        public List<byte[]> GetVersion()
        {
            var listData = IsoReader.DfTransmitChunks(DfConstants.Cmd.GetVersion, Array.Empty<byte>());
            return listData;
        }
    }
}