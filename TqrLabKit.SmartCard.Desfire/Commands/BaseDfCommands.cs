using System.Data.HashFunction.CRC;
using PCSC.Iso7816;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        private IsoReader IsoReader { get; }

        private readonly ICRC _crc16Factory = CRCFactory.Instance.Create(new CRCConfig
        {
            HashSizeInBits = 16, Polynomial = 0x1021, InitialValue = 0xC6C6, ReflectIn = true, ReflectOut = true
        });

        private readonly ICRC _crc32Factory = CRCFactory.Instance.Create();

        public DfCommands(IsoReader isoReader)
        {
            IsoReader = isoReader;
        }
    }
}