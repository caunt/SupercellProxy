using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>Asks for the Farm Together invites this player has sent; native sends it when the send-invite screen opens and after an invite is accepted, cancelled or the team is left, and <see cref="FarmTogetherInvitesMessage"/> answers it.</summary>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record RequestFarmTogetherSentInvitesMessage(int EventId) : CodecMessage<RequestFarmTogetherSentInvitesMessage>, ICodecProvider<RequestFarmTogetherSentInvitesMessage>
{
    /// <inheritdoc />
    public static ICodec<RequestFarmTogetherSentInvitesMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.EventId,
        static eventId => new RequestFarmTogetherSentInvitesMessage(eventId));
}
