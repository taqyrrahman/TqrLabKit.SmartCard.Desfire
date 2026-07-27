using System;
using System.Collections.Generic;
using System.Linq;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        public Response SelectApplication(byte[] appId)
        {
            return IsoReader.DfTransmit(DfConstants.Cmd.SelectApplication, appId);
        }

        public Response CreateApplication(byte[] appId, byte[] keySetting)
        {
            Array.Reverse(appId);
            var payload = appId.Concat(keySetting).ToArray(); // Default key settings and number of keys
            return IsoReader.DfTransmit(DfConstants.Cmd.CreateApplication, payload);
        }

        public List<byte[]> GetApplicationIds()
        {
            var listAppIds = IsoReader.DfTransmitChunks(DfConstants.Cmd.GetApplicationIds, new byte[] { });
            return listAppIds;
        }

        public Response DeleteApplication(byte[] appId)
        {
            Array.Reverse(appId);
            return IsoReader.DfTransmit(DfConstants.Cmd.DeleteApplication, appId);
        }
    }
}