using System;
using System.Data.HashFunction.CRC;
using PCSC;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Extensions;

namespace TqrLabKit.SmartCard.Desfire.Commands
{
    /// <summary>
    /// Provides commands to interact with MIFARE DESFire cards using ISO/IEC 7816-4 APDU communication.
    /// Supports operations such as authentication, application management, key management, and data storage queries.
    /// </summary>
    public partial class DfCommands
    {
        /// <summary>
        /// Gets the ISO 7816-4 reader instance used for communicating with the smart card.
        /// </summary>
        public IsoReader IsoReader { get; }

        private readonly ICRC _crc16Factory = CRCFactory.Instance.Create(new CRCConfig
        {
            HashSizeInBits = 16, Polynomial = 0x1021, InitialValue = 0xC6C6, ReflectIn = true, ReflectOut = true
        });

        private readonly ICRC _crc32Factory = CRCFactory.Instance.Create();

        /// <summary>
        /// Initializes a new instance of <see cref="DfCommands"/> with an existing ISO reader.
        /// </summary>
        /// <param name="isoReader">An <see cref="IsoReader"/> instance configured for smart card communication.</param>
        public DfCommands(IsoReader isoReader)
        {
            IsoReader = isoReader;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="DfCommands"/> by establishing a new PC/SC context and reader connection.
        /// Automatically connects to the first available card reader, or a specific one by index.
        /// </summary>
        /// <param name="readerIndex">The index of the PC/SC card reader to use (default: 0 for the first reader).</param>
        /// <exception cref="Exception">Thrown when no PC/SC reader is found in the system.</exception>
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

        /// <summary>
        /// Sends a custom DESFire command to the card with the specified instruction and data.
        /// </summary>
        /// <param name="command">The DESFire instruction code (command byte).</param>
        /// <param name="data">The command data payload (can be empty for commands with no parameters).</param>
        /// <returns>A <see cref="Response"/> containing the card's status words (SW1, SW2) and response data.</returns>
        public Response SendCustomCommand(byte command, byte[] data)
        {
            var response = IsoReader.DfTransmit(command, data);
            return response;
        }
    }
}