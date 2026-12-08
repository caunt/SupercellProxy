using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>Declines a received Farm Together invite; after the result the client asks again for its received invites.</summary>
/// <param name="InviterId">Account id of the player whose invite is declined.</param>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record DeclineFarmTogetherInviteMessage(LongId? InviterId, int EventId) : CodecMessage<DeclineFarmTogetherInviteMessage>, ICodecProvider<DeclineFarmTogetherInviteMessage>
{
    /// <inheritdoc />
    public static ICodec<DeclineFarmTogetherInviteMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalLongId,
        static message => message.InviterId,
        Codecs.VarInt,
        static message => message.EventId,
        static (inviterId, eventId) => new DeclineFarmTogetherInviteMessage(inviterId, eventId));
}
