using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Forestry;

/// <summary>Tells a farm's visitors that someone revived one of its plants, without the helper rewards <see cref="TreeRevivalServerCommand"/> carries.</summary>
/// <param name="OwnerHomeId">Farm whose plant was revived; native ignores the command unless it is the farm on screen.</param>
/// <param name="HelperHomeId">Farm of the player who revived it; native requires it to differ from <paramref name="OwnerHomeId"/>.</param>
/// <param name="PlantHelpId">The revived plant's help id (not its global id).</param>
/// <remarks>The wire splits both ids into their two halves in an unusual order: owner low, helper high, helper low, plant help id, owner high.</remarks>
public sealed record VisitedTreeRevivalServerCommand(LongId OwnerHomeId, LongId HelperHomeId, int PlantHelpId) : CodecServerCommand<VisitedTreeRevivalServerCommand>, ICommandCodecProvider<VisitedTreeRevivalServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<VisitedTreeRevivalServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.OwnerHomeId.LowInt32,
            Codecs.VarInt,
            static command => command.HelperHomeId.HighInt32,
            Codecs.VarInt,
            static command => command.HelperHomeId.LowInt32,
            Codecs.VarInt,
            static command => command.PlantHelpId,
            Codecs.VarInt,
            static command => command.OwnerHomeId.HighInt32,
            static (ownerLow, helperHigh, helperLow, plantHelpId, ownerHigh) => new VisitedTreeRevivalServerCommand(new LongId(ownerHigh, ownerLow),
                new LongId(helperHigh, helperLow),
                plantHelpId)),
        CommandLayout.MetadataFirst);
}
