using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>Accepts a received Farm Together invite and joins the inviter's team; native remembers the pending join until <see cref="Team.FarmTogetherRequestResultMessage"/> confirms it, then refreshes all Farm Together state.</summary>
/// <param name="InviterId">Account id of the player whose invite is accepted.</param>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record AcceptFarmTogetherInviteMessage(LongId? InviterId, int EventId) : CodecMessage<AcceptFarmTogetherInviteMessage>, ICodecProvider<AcceptFarmTogetherInviteMessage>
{
    /// <inheritdoc />
    public static ICodec<AcceptFarmTogetherInviteMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalLongId,
        static message => message.InviterId,
        Codecs.VarInt,
        static message => message.EventId,
        static (inviterId, eventId) => new AcceptFarmTogetherInviteMessage(inviterId, eventId));
}
