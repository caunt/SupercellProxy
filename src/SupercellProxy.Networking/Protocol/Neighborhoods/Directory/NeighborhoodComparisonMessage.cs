using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Directory;

/// <summary>Lists neighborhood comparison entries.</summary>
/// <param name="ComparisonType">Number sent before the entries; the client decodes it and has no handler for the message.</param>
/// <param name="Entries">The compared players with their numbers.</param>
public sealed record NeighborhoodComparisonMessage(int ComparisonType, ReadOnlyMemory<NeighborhoodComparisonEntry> Entries) : CodecMessage<NeighborhoodComparisonMessage>, ICodecProvider<NeighborhoodComparisonMessage>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodComparisonMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.ComparisonType,
        Codecs.Memory(NeighborhoodComparisonEntry.Codec),
        static message => message.Entries,
        static (@value, entries) => new NeighborhoodComparisonMessage(value, entries));
}
