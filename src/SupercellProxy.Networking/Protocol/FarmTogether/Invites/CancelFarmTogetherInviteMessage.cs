using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>Withdraws a Farm Together invite this player sent, as its result handling suggests: native only refreshes its sent invites afterwards, and no screen of release 1.74.99 builds it.</summary>
/// <param name="PlayerId">Account id of the invited player.</param>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record CancelFarmTogetherInviteMessage(LongId? PlayerId, int EventId) : CodecMessage<CancelFarmTogetherInviteMessage>, ICodecProvider<CancelFarmTogetherInviteMessage>
{
    /// <inheritdoc />
    public static ICodec<CancelFarmTogetherInviteMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalLongId,
        static message => message.PlayerId,
        Codecs.VarInt,
        static message => message.EventId,
        static (playerId, eventId) => new CancelFarmTogetherInviteMessage(playerId, eventId));
}
