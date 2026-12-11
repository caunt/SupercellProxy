using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmLayouts.Editing;

/// <summary>Places a stored object of the edit tray on the farm while a layout is edited.</summary>
/// <param name="DataGlobalId">Global id of the object's type, such as a decoration entry.</param>
/// <param name="VariantGlobalId">Global id of the look variant the object uses.</param>
/// <param name="PositionX">Horizontal position on the farm, in sub-tile units (512 per tile).</param>
/// <param name="PositionY">Vertical position on the farm, in sub-tile units (512 per tile).</param>
/// <param name="Mirrored">Whether the object is placed mirrored.</param>
/// <param name="SkipHudUpdate">Whether the placement leaves the edit tray's display as it is.</param>
/// <param name="ObjectGlobalId">A value native's execute and validator never read.</param>
/// <param name="Rotation">A second value native's execute and validator never read.</param>
/// <param name="TrayObjectGlobalId">Game object id of the tray object to place; -1 picks the first by data and variant.</param>
public sealed record PlaceLayoutObjectCommand(int DataGlobalId,
    int VariantGlobalId,
    int PositionX,
    int PositionY,
    bool Mirrored,
    bool SkipHudUpdate,
    int ObjectGlobalId,
    int Rotation,
    int TrayObjectGlobalId) : CodecCommand<PlaceLayoutObjectCommand>, ICommandCodecProvider<PlaceLayoutObjectCommand>
{
    /// <inheritdoc />
    public static CommandCodec<PlaceLayoutObjectCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.DataGlobalId,
        Codecs.VarInt,
        static command => command.VariantGlobalId,
        Codecs.VarInt,
        static command => command.PositionX,
        Codecs.VarInt,
        static command => command.PositionY,
        Codecs.Boolean,
        static command => command.Mirrored,
        Codecs.Boolean,
        static command => command.SkipHudUpdate,
        Codecs.VarInt,
        static command => command.ObjectGlobalId,
        Codecs.VarInt,
        static command => command.Rotation,
        Codecs.VarInt,
        static command => command.TrayObjectGlobalId,
        static (dataGlobalId, variantGlobalId, positionX, positionY, mirrored, skipHudUpdate, objectGlobalId, rotation, trayObjectGlobalId) => new PlaceLayoutObjectCommand(dataGlobalId,
            variantGlobalId,
            positionX,
            positionY,
            mirrored,
            skipHudUpdate,
            objectGlobalId,
            rotation,
            trayObjectGlobalId)));
}
