using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>Answers <see cref="RequestFarmTogetherInvitablePlayersMessage"/> with the requested friends that can be invited; the client lists only those of its request.</summary>
/// <param name="ResultCode">0 or 5 when the list is valid; any other value makes the client show that invites are unavailable.</param>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
/// <param name="PlayerIds">Account ids of the friends that can be invited.</param>
/// <param name="RequestId">The <see cref="RequestFarmTogetherInvitablePlayersMessage.RequestId"/> being answered; the client ignores other answers.</param>
public sealed record FarmTogetherInvitablePlayersMessage(int ResultCode, int EventId, ImmutableArray<LongId?>? PlayerIds, int RequestId) : CodecMessage<FarmTogetherInvitablePlayersMessage>, ICodecProvider<FarmTogetherInvitablePlayersMessage>
{
    /// <inheritdoc />
    public static ICodec<FarmTogetherInvitablePlayersMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.ResultCode,
        Codecs.VarInt,
        static message => message.EventId,
        Codecs.OptionalValue(Codecs.Array(Codecs.OptionalLongId, CollectionCount.Bounded.WithNegativeAsEmpty())),
        static message => message.PlayerIds,
        Codecs.VarInt,
        static message => message.RequestId,
        static (resultCode, eventId, playerIds, requestId) => new FarmTogetherInvitablePlayersMessage(resultCode,
            eventId,
            playerIds,
            requestId));
}
