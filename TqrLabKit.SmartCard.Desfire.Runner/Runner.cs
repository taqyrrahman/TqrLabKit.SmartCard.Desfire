using System.Diagnostics.CodeAnalysis;
using PCSC;
using PCSC.Iso7816;
using TqrLabKit.SmartCard.Desfire.Commands;
using TqrLabKit.SmartCard.Desfire.Enums;

namespace TqrLabKit.SmartCard.Desfire.Runner;

[ExcludeFromCodeCoverage]
public static class Runner
{
    public static void Run()
    {
        var contextFactory = ContextFactory.Instance;
        var context = contextFactory.Establish(SCardScope.System);

        var readers = context.GetReaders();
        if (readers is null || readers.Length == 0)
        {
            throw new Exception("No PC/SC reader found.");
        }

        var isoReader = new IsoReader(context, readers[0], SCardShareMode.Exclusive, SCardProtocol.Any);
        var dfCommands = new DfCommands(isoReader);
        dfCommands.IsoReader.Disconnect(SCardReaderDisposition.Reset);
        dfCommands.IsoReader.Dispose();
        dfCommands = new DfCommands();

        var getVersionResult = dfCommands.GetVersion();
        Console.WriteLine(
            $"Get Version Result: {BitConverter.ToString(getVersionResult.SelectMany(x => x).ToArray())}");

        var selectAppResult = dfCommands.SelectApplication([0, 0, 0]);
        Console.WriteLine(BitConverter.ToString([selectAppResult.SW1, selectAppResult.SW2]));

        var getKeySettingsResponse = dfCommands.GetKeySettings();
        var keySettingsData = getKeySettingsResponse.GetData() ?? [];
        var keyType = (DfKeyType)(keySettingsData[1] & 0xF0);


        var sessionKey = GetSessionKey(dfCommands, keyType, out var authType);
        Console.WriteLine($"Session Key: {BitConverter.ToString(sessionKey)}");
        ChangeKeyToAes(dfCommands, sessionKey, authType);

        sessionKey = GetSessionKey(dfCommands, DfKeyType.Aes, out authType);
        Console.WriteLine($"Session Key: {BitConverter.ToString(sessionKey)}");
        ChangeKeyToAes(dfCommands, sessionKey, authType);

        sessionKey = GetSessionKey(dfCommands, DfKeyType.Aes, out authType);
        Console.WriteLine($"Session Key: {BitConverter.ToString(sessionKey)}");
        ChangeKeyTo2K3Des(dfCommands, sessionKey, authType);
        dfCommands.AuthenticateIso(0, new byte[16]);

        sessionKey = GetSessionKey(dfCommands, DfKeyType.DesOrTwoDes, out authType);
        Console.WriteLine($"Session Key: {BitConverter.ToString(sessionKey)}");
        ChangeKeyTo2K3Des(dfCommands, sessionKey, authType);

        sessionKey = GetSessionKey(dfCommands, DfKeyType.DesOrTwoDes, out authType);
        Console.WriteLine($"Session Key: {BitConverter.ToString(sessionKey)}");
        ChangeKeyTo3K3Des(dfCommands, sessionKey, authType);

        sessionKey = GetSessionKey(dfCommands, DfKeyType.ThreeDes, out authType);
        Console.WriteLine($"Session Key: {BitConverter.ToString(sessionKey)}");
        ChangeKeyTo3K3Des(dfCommands, sessionKey, authType);

        sessionKey = GetSessionKey(dfCommands, DfKeyType.ThreeDes, out authType);
        Console.WriteLine($"Session Key: {BitConverter.ToString(sessionKey)}");
        ChangeKeyToAes(dfCommands, sessionKey, authType);

        sessionKey = GetSessionKey(dfCommands, DfKeyType.Aes, out authType);
        Console.WriteLine($"Session Key: {BitConverter.ToString(sessionKey)}");
        ChangeKeyTo3K3Des(dfCommands, sessionKey, authType);

        sessionKey = GetSessionKey(dfCommands, DfKeyType.ThreeDes, out authType);
        Console.WriteLine($"Session Key: {BitConverter.ToString(sessionKey)}");
        ChangeKeyTo2K3Des(dfCommands, sessionKey, authType);

        sessionKey = GetSessionKey(dfCommands, DfKeyType.DesOrTwoDes, out authType);
        Console.WriteLine($"Session Key: {BitConverter.ToString(sessionKey)}");
        ChangeKeyToAes(dfCommands, sessionKey, authType);

        TriggerError(dfCommands);

        dfCommands.AuthenticateAes(0, new byte[16]);
        dfCommands.CreateApplication(new byte[] { 0x00, 0x00, 0x01 }, new byte[] { 0x0F, 0x81 });
        dfCommands.GetApplicationIds();
        dfCommands.DeleteApplication(new byte[] { 0x00, 0x00, 0x01 });
        dfCommands.GetApplicationIds();

        dfCommands.GetStorageSizeLeft();
        
        dfCommands.SendCustomCommand(0x60, new byte[] {  });
    }

    private static void ChangeKeyToAes(DfCommands dfCommands, byte[] sessionKey, DfAuthType authType)
    {
        var changeKey = dfCommands.ChangeMasterKey(authType, sessionKey, new byte[16], 0x00);
        Console.WriteLine(BitConverter.ToString([changeKey.SW1, changeKey.SW2]));
    }

    private static void ChangeKeyTo2K3Des(DfCommands dfCommands, byte[] sessionKey, DfAuthType authType)
    {
        var changeKey = dfCommands.ChangeMasterKey(authType, sessionKey, new byte[16]);
        Console.WriteLine(BitConverter.ToString([changeKey.SW1, changeKey.SW2]));
    }

    private static void ChangeKeyTo3K3Des(DfCommands dfCommands, byte[] sessionKey, DfAuthType authType)
    {
        var changeKey = dfCommands.ChangeMasterKey(authType, sessionKey, new byte[24]);
        Console.WriteLine(BitConverter.ToString([changeKey.SW1, changeKey.SW2]));
    }

    private static byte[] GetSessionKey(DfCommands dfCommands, DfKeyType keyType, out DfAuthType authType)
    {
        byte[] sessionKey;
        switch (keyType)
        {
            case DfKeyType.DesOrTwoDes:
                Console.WriteLine("Detected key type: DES/2K3DES");
                sessionKey = dfCommands.AuthenticateNative(0, new byte[16]);
                authType = DfAuthType.Native;
                break;
            case DfKeyType.ThreeDes:
                Console.WriteLine("Detected key type: 3K3DES");
                sessionKey = dfCommands.AuthenticateIso(0, new byte[24]);
                authType = DfAuthType.Iso;
                break;
            case DfKeyType.Aes:
                Console.WriteLine("Detected key type: AES");
                sessionKey = dfCommands.AuthenticateAes(0, new byte[16]);
                authType = DfAuthType.Aes;
                break;
            default:
                throw new Exception("Unknown key type.");
        }

        return sessionKey;
    }

    private static void TriggerError(DfCommands dfCommands)
    {
        // dfCommands.AuthenticateAes(0, new byte[24]);
        try
        {
            dfCommands.ChangeMasterKey(DfAuthType.Aes, new byte[16], new byte[32]);
        }
        catch (Exception)
        {
            // ignored
        }

        try
        {
            dfCommands.ChangeMasterKey(DfAuthType.Aes, new byte[16], new byte[24], 0x00);
        }
        catch (Exception)
        {
            // ignored
        }

        try
        {
            var key = new byte[16];
            key[0] = 0x01;
            dfCommands.AuthenticateAes(0, key);
        }
        catch (Exception)
        {
            // ignored
        }

        try
        {
            dfCommands.AuthenticateNative(0, new byte[16]);
        }
        catch (Exception)
        {
            // ignored
        }

        try
        {
            dfCommands.AuthenticateNative(0, new byte[24]);
        }
        catch (Exception)
        {
            // ignored
        }
    }
}