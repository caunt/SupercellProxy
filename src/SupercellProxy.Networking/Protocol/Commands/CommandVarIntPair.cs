using System.Runtime.InteropServices;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Commands;

/// <summary>Two var-ints native writes back to back.</summary>
/// <param name="First">The first number of the pair, such as a data id or a timer's first field.</param>
/// <param name="Second">The second number of the pair, such as a count or a timer's second field.</param>
[StructLayout(LayoutKind.Auto)]
public readonly record struct CommandVarIntPair(int First, int Second) : ICodecProvider<CommandVarIntPair>
{
    /// <summary>Gets the count bound native applies to pair arrays: two encoded bytes per pair at least.</summary>
    /// <value>A VarInt count that rejects as corrupt any count above the unread byte count divided by two, before any pair is read; it sets no smaller cap of its own.</value>
    public static CollectionCount ArrayCount { get; } = CollectionCount.PerElement(minimumElementSize: 2);

    /// <inheritdoc />
    public static ICodec<CommandVarIntPair> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static pair => pair.First,
        Codecs.VarInt,
        static pair => pair.Second,
        static (first, second) => new CommandVarIntPair(first, second));
}
