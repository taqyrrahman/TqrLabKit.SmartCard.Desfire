using System;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        public Response GetKeySettings()
        {
            var response = IsoReader.DfTransmit(DfConstants.Cmd.GetKeySettings, Array.Empty<byte>());
            return response;
        }
    }
}