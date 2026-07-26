using System;
using System.Linq;
using PCSC.Iso7816;

namespace TqrLabKit.SmartCard.Desfire.Extensions
{
    public static class IsoReaderExtension
    {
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
            Console.WriteLine($"Req Instruction: {ins}, Req Data: {requestData}, SW: {sw}, Response: {(!string.IsNullOrEmpty(resData) ? resData : "<empty>")}");
            return response;
        }

        public static byte[] DfTransmitChunks(this IsoReader isoReader, byte instruction, byte[] data)
        {
            var fullResponse = Array.Empty<byte>();
            var response = isoReader.DfTransmit(instruction, data);
            fullResponse = fullResponse.Concat(response.GetData() ?? Array.Empty<byte>()).ToArray();

            while (response.SW2 == DfConstants.Sw.Sw2AdditionalFrame)
            {
                response = isoReader.DfTransmit(DfConstants.Cmd.AdditionalFrame, Array.Empty<byte>());
                fullResponse = fullResponse.Concat(response.GetData() ?? Array.Empty<byte>()).ToArray();
            }

            return fullResponse;
        }
    }
}