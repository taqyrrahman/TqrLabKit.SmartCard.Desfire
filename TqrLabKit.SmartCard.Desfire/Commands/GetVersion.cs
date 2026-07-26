using System;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{

    public partial class DfCommands
    {
        public byte[] GetVersion()
        {
            return IsoReader.DfTransmitChunks(DfConstants.Cmd.GetVersion, Array.Empty<byte>());
        }
    }
}