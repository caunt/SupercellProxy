using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Fishing.Fishes;

/// <summary>Marks the "new" tag of a fish as seen in one view of the fish book; native needs the new fish book at the lake and keeps one seen bit per view.</summary>
/// <param name="SeenFlag">The view the tag was seen in: 0x10000 for the fish book list and 0x20000 for the fish's own page; native refuses other values.</param>
/// <param name="FishGlobalId">Data id of the fish (fishes.csv).</param>
public sealed record MarkFishNewTagSeenCommand(int SeenFlag, int FishGlobalId) : CodecCommand<MarkFishNewTagSeenCommand>, ICommandCodecProvider<MarkFishNewTagSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkFishNewTagSeenCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.SeenFlag,
            Codecs.VarInt,
            static command => command.FishGlobalId,
            static (seenFlag, fishGlobalId) => new MarkFishNewTagSeenCommand(seenFlag, fishGlobalId)),
        CommandLayout.MetadataFirst);
}
