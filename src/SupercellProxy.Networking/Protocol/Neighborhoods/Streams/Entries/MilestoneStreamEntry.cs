using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Streams.Entries;

/// <summary>Stream entry type 19: a member reached a milestone (a level up, an achievement, a feature unlock or a sticker-book collection); native hides it unless the game config enables that kind.</summary>
/// <param name="Header">The fields every stream entry shares.</param>
/// <param name="MilestoneKind">Which milestone: 1 level up, 2 achievement, 3 feature unlock, 4 sticker-book collection.</param>
/// <param name="MilestoneValue">The level reached for kind 1; otherwise the global id of the achievement, feature or sticker-book collection row.</param>
public sealed record MilestoneStreamEntry(StreamEntryHeader Header, int MilestoneKind, int MilestoneValue) : NeighborhoodStreamEntry(Header), ICodecProvider<MilestoneStreamEntry>
{
    internal const int Type = 19;

    /// <inheritdoc />
    public static new ICodec<MilestoneStreamEntry> Codec { get; } = Codecs.Composite(StreamEntryHeader.Codec,
        static entry => entry.Header,
        Codecs.VarInt,
        static entry => entry.MilestoneKind,
        Codecs.VarInt,
        static entry => entry.MilestoneValue,
        static (header, milestoneKind, milestoneValue) => new MilestoneStreamEntry(header, milestoneKind, milestoneValue));

    /// <inheritdoc/>
    public override int EntryType => Type;
}
