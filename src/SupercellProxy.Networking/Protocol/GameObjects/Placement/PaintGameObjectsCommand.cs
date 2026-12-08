using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.GameObjects.Placement;

/// <summary>Buys one kind of object and places a copy on every listed tile at once, as the edit-mode paint tool does; native checks the total price, that the 1 to 1024 tiles are distinct, inside the map and free, then runs one construction per tile.</summary>
/// <param name="TileXs">Tile x coordinates of the copies, one per tile.</param>
/// <param name="TileYs">Tile y coordinates of the copies, in the same order as <paramref name="TileXs"/>; both lists must have the same length.</param>
/// <param name="DataGlobalId">Data id of the object kind that is bought and placed on every tile.</param>
public sealed record PaintGameObjectsCommand(ImmutableArray<int> TileXs, ImmutableArray<int> TileYs, int DataGlobalId) : CodecCommand<PaintGameObjectsCommand>, ICommandCodecProvider<PaintGameObjectsCommand>
{
    /// <inheritdoc />
    public static CommandCodec<PaintGameObjectsCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Array(Codecs.VarInt, CollectionCount.Bounded),
            static command => command.TileXs,
            Codecs.Array(Codecs.VarInt, CollectionCount.Bounded),
            static command => command.TileYs,
            Codecs.VarInt,
            static command => command.DataGlobalId,
            static (tileXs, tileYs, dataGlobalId) => new PaintGameObjectsCommand(tileXs, tileYs, dataGlobalId)),
        CommandLayout.MetadataFirst);
}
