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
    }
}