using System;
using System.Collections.Generic;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        public List<byte[]> GetVersion()
        {
            var listData = IsoReader.DfTransmitChunks(DfConstants.Cmd.GetVersion, Array.Empty<byte>());
            return listData;
        }
    }
}