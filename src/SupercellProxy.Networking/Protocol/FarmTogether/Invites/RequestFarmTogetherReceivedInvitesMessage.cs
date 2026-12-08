using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>Asks for the Farm Together invites this player has received; native sends it while the player is still alone in the event, at most once per FarmTogetherInviteRefreshSeconds, and <see cref="FarmTogetherInvitesMessage"/> answers it.</summary>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record RequestFarmTogetherReceivedInvitesMessage(int EventId) : CodecMessage<RequestFarmTogetherReceivedInvitesMessage>, ICodecProvider<RequestFarmTogetherReceivedInvitesMessage>
{
    /// <inheritdoc />
    public static ICodec<RequestFarmTogetherReceivedInvitesMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.EventId,
        static eventId => new RequestFarmTogetherReceivedInvitesMessage(eventId));
}
