using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Gatherers;

/// <summary>Buys a gatherer for a nest, placing it at the given position.</summary>
/// <param name="GathererGlobalId">Global id of the gatherer type to buy.</param>
/// <param name="PositionX">The placement x coordinate, in absolute sub-tile units (512 per tile).</param>
/// <param name="PositionY">The placement y coordinate, in absolute sub-tile units (512 per tile).</param>
/// <param name="NestObjectGlobalId">Game object id of the nest the gatherer will live in.</param>
/// <param name="Mirrored">Whether the new gatherer faces the other way.</param>
public sealed record BuyGathererCommand(int GathererGlobalId, int PositionX, int PositionY, int NestObjectGlobalId, bool Mirrored) : CodecCommand<BuyGathererCommand>, ICommandCodecProvider<BuyGathererCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BuyGathererCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.GathererGlobalId,
        Codecs.VarInt,
        static command => command.PositionX,
        Codecs.VarInt,
        static command => command.PositionY,
        Codecs.VarInt,
        static command => command.NestObjectGlobalId,
        Codecs.Boolean,
        static command => command.Mirrored,
        static (gathererGlobalId, positionX, positionY, nestObjectGlobalId, mirrored) => new BuyGathererCommand(gathererGlobalId,
            positionX,
            positionY,
            nestObjectGlobalId,
            mirrored)));
}
