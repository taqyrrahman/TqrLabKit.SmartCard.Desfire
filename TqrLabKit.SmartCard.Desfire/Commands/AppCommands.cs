using System;
using System.Collections.Generic;
using System.Linq;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        /// <summary>
        /// Selects a DESFire application on the card for subsequent operations.
        /// </summary>
        /// <param name="appId">The 3-byte application ID to select (in little-endian format).</param>
        /// <returns>A <see cref="Response"/> containing the operation status (SW1, SW2).</returns>
        public Response SelectApplication(byte[] appId)
        {
            return IsoReader.DfTransmit(DfConstants.Cmd.SelectApplication, appId);
        }

        /// <summary>
        /// Creates a new application on the card with the specified ID and key settings.
        /// </summary>
        /// <param name="appId">The 3-byte application ID for the new application (in little-endian format).</param>
        /// <param name="keySetting">The 2-byte key settings defining the number of keys and access rights.</param>
        /// <returns>A <see cref="Response"/> containing the operation status (SW1, SW2).</returns>
        public Response CreateApplication(byte[] appId, byte[] keySetting)
        {
            Array.Reverse(appId);
            var payload = appId.Concat(keySetting).ToArray(); // Default key settings and number of keys
            return IsoReader.DfTransmit(DfConstants.Cmd.CreateApplication, payload);
        }

        /// <summary>
        /// Retrieves a list of all application IDs currently stored on the card.
        /// The response may span multiple frames if the card has many applications.
        /// </summary>
        /// <returns>A list of byte arrays, each containing a portion of the application IDs. 
        /// Concatenate the results to get the complete list of all application IDs.</returns>
        public List<byte[]> GetApplicationIds()
        {
            var listAppIds = IsoReader.DfTransmitChunks(DfConstants.Cmd.GetApplicationIds, new byte[] { });
            return listAppIds;
        }

        /// <summary>
        /// Deletes an existing application from the card.
        /// </summary>
        /// <param name="appId">The 3-byte application ID to delete (in little-endian format).</param>
        /// <returns>A <see cref="Response"/> containing the operation status (SW1, SW2).</returns>
        public Response DeleteApplication(byte[] appId)
        {
            Array.Reverse(appId);
            return IsoReader.DfTransmit(DfConstants.Cmd.DeleteApplication, appId);
        }
    }
}