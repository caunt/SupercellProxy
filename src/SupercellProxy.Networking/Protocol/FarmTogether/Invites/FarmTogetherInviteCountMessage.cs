using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>Tells the client how many Farm Together invites it has received; the server can push it at any time.</summary>
/// <param name="Count">Number of received invites.</param>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record FarmTogetherInviteCountMessage(int Count, int EventId) : CodecMessage<FarmTogetherInviteCountMessage>, ICodecProvider<FarmTogetherInviteCountMessage>
{
    /// <inheritdoc />
    public static ICodec<FarmTogetherInviteCountMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.Count,
        Codecs.VarInt,
        static message => message.EventId,
        static (count, eventId) => new FarmTogetherInviteCountMessage(count, eventId));
}
