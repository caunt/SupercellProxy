using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmLayouts.Editing;

/// <summary>Removes an object from the edited layout.</summary>
/// <param name="ObjectGlobalId">Game object id of the object taken off the layout.</param>
/// <param name="PositionX">Horizontal tile the object stands on; native refuses the command when it differs.</param>
/// <param name="PositionY">Vertical tile the object stands on; native refuses the command when it differs.</param>
/// <param name="DataGlobalId">Global id of the object's type; native refuses the command when it differs.</param>
public sealed record RemoveLayoutObjectCommand(int ObjectGlobalId, int PositionX, int PositionY, int DataGlobalId) : CodecCommand<RemoveLayoutObjectCommand>, ICommandCodecProvider<RemoveLayoutObjectCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RemoveLayoutObjectCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.ObjectGlobalId,
        Codecs.VarInt,
        static command => command.PositionX,
        Codecs.VarInt,
        static command => command.PositionY,
        Codecs.VarInt,
        static command => command.DataGlobalId,
        static (objectGlobalId, positionX, positionY, dataGlobalId) => new RemoveLayoutObjectCommand(objectGlobalId,
            positionX,
            positionY,
            dataGlobalId)));
}
