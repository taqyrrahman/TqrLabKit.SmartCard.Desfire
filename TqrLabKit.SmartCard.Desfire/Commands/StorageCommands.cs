using System;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        public byte[] GetStorageSizeLeft()
        {
            var response = IsoReader.DfTransmit(DfConstants.Cmd.GetStorageSizeLeft, Array.Empty<byte>());
            return response.GetData();
        }
    }
}