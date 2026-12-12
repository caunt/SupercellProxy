using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.DeviceLinking;

/// <summary>Answers a device link request; error codes 1, 2, 5, 6 and 7 show a dialog and zero opens the link result.</summary>
/// <param name="ErrorCode">0 when the link went through; 1, 2, 5, 6 and 7 make the client show an error dialog.</param>
/// <param name="Text">Text the confirmation request sends back to the server unchanged; with error code 4 it is passed to the error window. Its meaning is not identified.</param>
/// <param name="FarmName">Name of the farm the code recovers, shown in the recovery confirmation.</param>
/// <param name="ExperienceLevel">Experience level of the farm the code recovers, shown in the recovery confirmation.</param>
/// <param name="ThirdText">Text the confirmation request sends back to the server unchanged; its meaning is not identified.</param>
/// <param name="AccountId">Account the link concerns.</param>
public sealed record LogicDeviceLinkResponseMessage(int ErrorCode, string? Text, string? FarmName, int ExperienceLevel, string? ThirdText, LongId AccountId) : CodecMessage<LogicDeviceLinkResponseMessage>, ICodecProvider<LogicDeviceLinkResponseMessage>
{
    /// <inheritdoc />
    public static ICodec<LogicDeviceLinkResponseMessage> Codec { get; } = Codecs.Composite(Codecs.BigEndianInt32,
        static message => message.ErrorCode,
        Codecs.OptionalUtf8String,
        static message => message.Text,
        Codecs.OptionalUtf8String,
        static message => message.FarmName,
        Codecs.BigEndianInt32,
        static message => message.ExperienceLevel,
        Codecs.OptionalUtf8String,
        static message => message.ThirdText,
        Codecs.LongId,
        static message => message.AccountId,
        static (errorCode, text, farmName, @value, thirdText, accountId) => new LogicDeviceLinkResponseMessage(errorCode,
            text,
            farmName,
            value,
            thirdText,
            accountId));
}
