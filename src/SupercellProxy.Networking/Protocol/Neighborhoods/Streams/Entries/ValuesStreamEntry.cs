using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Streams.Entries;

/// <summary>Stream entry type 19: two values the chat does not show.</summary>
/// <param name="Header">The fields every stream entry shares.</param>
/// <param name="MilestoneKind">The first value.</param>
/// <param name="MilestoneValue">"The level reached for kind 1; otherwise the global id of the achievement, feature or sticker-book collection row.".</param>
public sealed record ValuesStreamEntry(StreamEntryHeader Header, int MilestoneKind, int MilestoneValue) : NeighborhoodStreamEntry(Header), ICodecProvider<ValuesStreamEntry>
{
    internal const int Type = 19;

    /// <inheritdoc />
    public static new ICodec<ValuesStreamEntry> Codec { get; } = Codecs.Composite(StreamEntryHeader.Codec,
        static entry => entry.Header,
        Codecs.VarInt,
        static entry => entry.MilestoneKind,
        Codecs.VarInt,
        static entry => entry.MilestoneValue,
        static (header, milestoneKind, milestoneValue) => new ValuesStreamEntry(header, milestoneKind, milestoneValue));

    /// <inheritdoc/>
    public override int EntryType => Type;
}
