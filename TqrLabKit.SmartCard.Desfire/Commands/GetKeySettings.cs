using System;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        /// <summary>
        /// Retrieves the key settings and key version for the currently selected application or card.
        /// The key settings contain information about key configuration, change access rights, and the key type.
        /// </summary>
        /// <returns>A <see cref="Response"/> containing the status words (SW1, SW2) and response data with the key settings.</returns>
        public Response GetKeySettings()
        {
            var response = IsoReader.DfTransmit(DfConstants.Cmd.GetKeySettings, Array.Empty<byte>());
            return response;
        }
    }
}