using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Team;

/// <summary>Asks for the Farm Together team state; native paces it by FarmTogetherStateRefreshSeconds and <see cref="FarmTogetherStateMessage"/> answers it.</summary>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record RequestFarmTogetherStateMessage(int EventId) : CodecMessage<RequestFarmTogetherStateMessage>, ICodecProvider<RequestFarmTogetherStateMessage>
{
    /// <inheritdoc />
    public static ICodec<RequestFarmTogetherStateMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.EventId,
        static eventId => new RequestFarmTogetherStateMessage(eventId));
}
