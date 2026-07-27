using System;
using System.Data.HashFunction.CRC;
using PCSC;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    public partial class DfCommands
    {
        public IsoReader IsoReader { get; }

        private readonly ICRC _crc16Factory = CRCFactory.Instance.Create(new CRCConfig
        {
            HashSizeInBits = 16, Polynomial = 0x1021, InitialValue = 0xC6C6, ReflectIn = true, ReflectOut = true
        });

        private readonly ICRC _crc32Factory = CRCFactory.Instance.Create();

        public DfCommands(IsoReader isoReader)
        {
            IsoReader = isoReader;
        }

        public DfCommands(int readerIndex = 0)
        {
            var contextFactory = ContextFactory.Instance;
            var context = contextFactory.Establish(SCardScope.System);

            var readers = context.GetReaders();
            if (readers is null || readers.Length == 0)
            {
                throw new Exception("No PC/SC reader found.");
            }

            var isoReader = new IsoReader(context, readers[readerIndex], SCardShareMode.Exclusive, SCardProtocol.Any);
            IsoReader = isoReader;
        }

        public Response SendCustomCommand(byte command, byte[] data)
        {
            var response = IsoReader.DfTransmit(command, data);
            return response;
        }
    }
}