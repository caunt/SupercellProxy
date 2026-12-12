using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Joining;

/// <summary>Answers a neighborhood join with a result code and, on success, the joined neighborhood.</summary>
/// <param name="Neighborhood">The joined neighbourhood with its profile and members; <see langword="null"/> when the join failed.</param>
/// <param name="Result">Result of the join: 1 neighbourhood full, 2 not open, 3 already in a neighbourhood, 4 level too low, 5 banned, 6 not allowed to join yet, 7 joined (the full entry follows), 9 already in another neighbourhood.</param>
/// <param name="WaitSeconds">Seconds left before the player may join; used with results 5 (banned) and 6 (not allowed to join yet).</param>
public sealed record JoinNeighborhoodResponseMessage(NeighborhoodFullEntry? Neighborhood, int Result, int WaitSeconds) : CodecMessage<JoinNeighborhoodResponseMessage>, ICodecProvider<JoinNeighborhoodResponseMessage>
{
    /// <inheritdoc />
    public static ICodec<JoinNeighborhoodResponseMessage> Codec { get; } = Codecs.Composite(Codecs.Optional(NeighborhoodFullEntry.Codec),
        static message => message.Neighborhood,
        Codecs.VarInt,
        static message => message.Result,
        Codecs.VarInt,
        static message => message.WaitSeconds,
        static (neighborhood, result, @value) => new JoinNeighborhoodResponseMessage(neighborhood, result, value));
}
