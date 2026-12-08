using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Team;

/// <summary>Leaves the Farm Together team; native offers it only while the team has more than one member and the event has not ended.</summary>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record LeaveFarmTogetherTeamMessage(int EventId) : CodecMessage<LeaveFarmTogetherTeamMessage>, ICodecProvider<LeaveFarmTogetherTeamMessage>
{
    /// <inheritdoc />
    public static ICodec<LeaveFarmTogetherTeamMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.EventId,
        static eventId => new LeaveFarmTogetherTeamMessage(eventId));
}
