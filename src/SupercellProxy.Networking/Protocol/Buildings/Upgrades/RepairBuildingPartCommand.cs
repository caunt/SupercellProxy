using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Buildings.Upgrades;

/// <summary>
/// Repairs one broken part of a building that starts broken, such as the house, the barn or the silo (native execute 0x100493a10), and grants
/// the repair experience.
/// </summary>
/// <param name="ObjectGlobalId">The building object id.</param>
/// <param name="PartIndex">The index of the broken part in the building's part order.</param>
public sealed record RepairBuildingPartCommand(int ObjectGlobalId, byte PartIndex) : CodecCommand<RepairBuildingPartCommand>, ICommandCodecProvider<RepairBuildingPartCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RepairBuildingPartCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.ObjectGlobalId,
        Codecs.Byte,
        static command => command.PartIndex,
        static (objectGlobalId, partIndex) => new RepairBuildingPartCommand(objectGlobalId, partIndex)));
}
