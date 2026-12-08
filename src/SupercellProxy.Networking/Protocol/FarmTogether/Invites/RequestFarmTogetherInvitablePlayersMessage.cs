using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>Asks which of the listed friends can be invited to the Farm Together team; native sends it when the send-invite screen opens and <see cref="FarmTogetherInvitablePlayersMessage"/> answers it.</summary>
/// <param name="RequestId">Number that ties the answer to this request; native counts it up per request.</param>
/// <param name="PlayerIds">Account ids of the friends to check, at most 1000; <see langword="null"/> when the presence flag is clear.</param>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record RequestFarmTogetherInvitablePlayersMessage(int RequestId, ImmutableArray<LongId?>? PlayerIds, int EventId) : CodecMessage<RequestFarmTogetherInvitablePlayersMessage>, ICodecProvider<RequestFarmTogetherInvitablePlayersMessage>
{
    /// <inheritdoc />
    public static ICodec<RequestFarmTogetherInvitablePlayersMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.RequestId,
        Codecs.OptionalValue(Codecs.Array(Codecs.OptionalLongId, CollectionCount.Bounded.WithNegativeAsEmpty())),
        static message => message.PlayerIds,
        Codecs.VarInt,
        static message => message.EventId,
        static (requestId, playerIds, eventId) => new RequestFarmTogetherInvitablePlayersMessage(requestId, playerIds, eventId));
}
