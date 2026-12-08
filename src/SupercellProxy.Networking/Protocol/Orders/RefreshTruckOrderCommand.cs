using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Orders;

/// <summary>
/// Serverbound command, new in 1.73.81, that spends one truck order refresh energy to replace an order on the board with a newly generated one
/// in the same slot.
/// </summary>
/// <param name="OrderChecksum">Checksum of the order being replaced, as the client saw it; the server refuses the refresh when it differs.</param>
/// <param name="OrderIndex">Position of the replaced order on the board.</param>
public sealed record RefreshTruckOrderCommand(int OrderChecksum, int OrderIndex) : CodecCommand<RefreshTruckOrderCommand>, ICommandCodecProvider<RefreshTruckOrderCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RefreshTruckOrderCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.OrderChecksum,
            Codecs.VarInt,
            static command => command.OrderIndex,
            static (orderChecksum, orderIndex) => new RefreshTruckOrderCommand(orderChecksum, orderIndex)),
        CommandLayout.MetadataFirst);
}
