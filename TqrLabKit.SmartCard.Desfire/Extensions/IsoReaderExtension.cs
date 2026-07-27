using System;
using System.Collections.Generic;
using System.Linq;
using PCSC.Iso7816;

namespace TqrLabKit.SmartCard.Desfire.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="IsoReader"/> to support DESFire-specific APDU communication patterns.
    /// These methods handle DESFire command formatting and multi-frame response handling.
    /// </summary>
    public static class IsoReaderExtension
    {
        /// <summary>
        /// Sends a DESFire command to the smart card using ISO 7816-4 APDU format.
        /// The command uses CLA=0x90 (DESFire proprietary) and sends/receives data as specified.
        /// </summary>
        /// <param name="isoReader">The ISO 7816-4 reader instance.</param>
        /// <param name="instruction">The DESFire instruction code (command byte).</param>
        /// <param name="data">The command data payload (can be empty for commands with no parameters).</param>
        /// <returns>A <see cref="Response"/> containing the card's status words (SW1, SW2) and response data.</returns>
        public static Response DfTransmit(this IsoReader isoReader, byte instruction, byte[] data)
        {
            var hasData = data != null && data.Length > 0;
            var apdu = new CommandApdu(hasData ? IsoCase.Case4Short : IsoCase.Case2Short, isoReader.ActiveProtocol)
                { CLA = 0x90, Instruction = (InstructionCode)instruction, Le = 0x00 };

            if (hasData)
            {
                apdu.Data = data;
            }

            var response = isoReader.Transmit(apdu);
            var sw = BitConverter.ToString(new[] { response.SW1, response.SW2 });
            var resData = BitConverter.ToString(response.GetData() ?? Array.Empty<byte>());
            var ins = BitConverter.ToString(new[] { instruction });
            var requestData = hasData ? BitConverter.ToString(data) : string.Empty;
            Console.WriteLine(
                $"Req Instruction: {ins}, Req Data: {requestData}, SW: {sw}, Response: {(!string.IsNullOrEmpty(resData) ? resData : "<empty>")}");
            return response;
        }

        /// <summary>
        /// Sends a DESFire command that may span multiple frames and automatically handles chaining.
        /// If the card returns SW2=0xAF (more data available), this method automatically sends 
        /// additional frame requests to retrieve all data.
        /// </summary>
        /// <param name="isoReader">The ISO 7816-4 reader instance.</param>
        /// <param name="instruction">The DESFire instruction code (command byte).</param>
        /// <param name="data">The command data payload (can be empty for commands with no parameters).</param>
        /// <returns>A list of byte arrays, each containing a frame of response data. 
        /// Concatenate all frames to get the complete response.</returns>
        public static List<byte[]> DfTransmitChunks(this IsoReader isoReader, byte instruction, byte[] data)
        {
            var listResponse = new List<byte[]>();
            var response = isoReader.DfTransmit(instruction, data);
            listResponse.Add(response.GetData() ?? Array.Empty<byte>());
            while (response.SW2 == DfConstants.Sw.Sw2AdditionalFrame)
            {
                response = isoReader.DfTransmit(DfConstants.Cmd.AdditionalFrame, Array.Empty<byte>());
                listResponse.Add(response.GetData() ?? Array.Empty<byte>());
            }

            return listResponse;
        }
    }
}