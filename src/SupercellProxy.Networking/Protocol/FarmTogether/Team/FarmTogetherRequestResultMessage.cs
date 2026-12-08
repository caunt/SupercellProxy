using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Team;

/// <summary>Reports the outcome of a Farm Together request message.</summary>
/// <param name="PlayerId">The other player of the request, such as the inviter of an accepted invite; native compares it with the pending join.</param>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
/// <param name="RequestMessageType">Message id of the request being answered, such as 16835 for an invite or 13434 for an accept.</param>
/// <param name="ResultCode">0 when the request succeeded, otherwise a failure code of that request.</param>
public sealed record FarmTogetherRequestResultMessage(LongId? PlayerId, int EventId, int RequestMessageType, int ResultCode) : CodecMessage<FarmTogetherRequestResultMessage>, ICodecProvider<FarmTogetherRequestResultMessage>
{
    /// <inheritdoc />
    public static ICodec<FarmTogetherRequestResultMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalLongId,
        static message => message.PlayerId,
        Codecs.VarInt,
        static message => message.EventId,
        Codecs.VarInt,
        static message => message.RequestMessageType,
        Codecs.VarInt,
        static message => message.ResultCode,
        static (playerId, eventId, requestMessageType, resultCode) => new FarmTogetherRequestResultMessage(playerId,
            eventId,
            requestMessageType,
            resultCode));
}
