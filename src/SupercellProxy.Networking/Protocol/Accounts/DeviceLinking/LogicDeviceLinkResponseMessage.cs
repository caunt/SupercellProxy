using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.DeviceLinking;

/// <summary>Answers a device link request; error codes 1, 2, 5, 6 and 7 show a dialog and zero opens the link result.</summary>
/// <param name="ErrorCode">0 when the code matched a farm (the client then asks the player to confirm); 4 reopens the recovery window with an error; 1, 2, 5, 6 and 7 show an error dialog; other values are logged as unhandled.</param>
/// <param name="RecoveryCode">The recovery code the request was made with. On success the client sends it back in the recovery confirmation; with error code 4 it reopens the recover-farm window with the code in the input field and the TID_RECOVER_LOST_FARM_ERROR line.</param>
/// <param name="FarmName">Name of the farm the code recovers, shown in the recovery confirmation.</param>
/// <param name="ExperienceLevel">Experience level of the farm the code recovers, shown in the recovery confirmation.</param>
/// <param name="ConfirmationToken">Text the client never shows; it sends it back unchanged in the recovery confirmation (message 14213) next to the account id, the recovery code and the device name, so the server can match the confirmation to this answer.</param>
/// <param name="AccountId">Account the link concerns.</param>
public sealed record LogicDeviceLinkResponseMessage(int ErrorCode, string? RecoveryCode, string? FarmName, int ExperienceLevel, string? ConfirmationToken, LongId AccountId) : CodecMessage<LogicDeviceLinkResponseMessage>, ICodecProvider<LogicDeviceLinkResponseMessage>
{
    /// <inheritdoc />
    public static ICodec<LogicDeviceLinkResponseMessage> Codec { get; } = Codecs.Composite(Codecs.BigEndianInt32,
        static message => message.ErrorCode,
        Codecs.OptionalUtf8String,
        static message => message.RecoveryCode,
        Codecs.OptionalUtf8String,
        static message => message.FarmName,
        Codecs.BigEndianInt32,
        static message => message.ExperienceLevel,
        Codecs.OptionalUtf8String,
        static message => message.ConfirmationToken,
        Codecs.LongId,
        static message => message.AccountId,
        static (errorCode, text, farmName, @value, confirmationToken, accountId) => new LogicDeviceLinkResponseMessage(errorCode,
            text,
            farmName,
            value,
            confirmationToken,
            accountId));
}
