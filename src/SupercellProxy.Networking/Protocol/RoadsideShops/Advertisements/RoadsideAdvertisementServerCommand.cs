using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.RoadsideShops.Advertisements;

/// <summary>Updates one advertised roadside stand; the client does not act on it.</summary>
/// <param name="HomeId">Home whose shop advertises the stand.</param>
/// <param name="StandIndex">Stand position in that shop.</param>
/// <param name="ItemGlobalId">Global id of the advertised goods.</param>
/// <param name="Sold">Whether the advertised goods were bought.</param>
/// <param name="Amount">How many goods the stand holds.</param>
/// <param name="Price">Coin price of the whole stand.</param>
public sealed record RoadsideAdvertisementServerCommand(LongId HomeId, int StandIndex, int ItemGlobalId, bool Sold, int Amount, int Price) : CodecServerCommand<RoadsideAdvertisementServerCommand>, ICommandCodecProvider<RoadsideAdvertisementServerCommand>
{
    /// <inheritdoc />
    /// <remarks>Release 1.74.99 decodes no fields of its own (its decode slot is the base server-command decode), so it carries none.</remarks>
    public static CommandCodec<RoadsideAdvertisementServerCommand> Codec { get; } = Codecs.Command(Codecs.Versioned(Codecs.Composite(Codecs.LongId,
            static command => command.HomeId,
            Codecs.BigEndianInt32,
            static command => command.StandIndex,
            Codecs.BigEndianInt32,
            static command => command.ItemGlobalId,
            Codecs.Boolean,
            static command => command.Sold,
            Codecs.BigEndianInt32,
            static command => command.Amount,
            Codecs.BigEndianInt32,
            static command => command.Price,
            static (homeId, standIndex, itemGlobalId, sold, amount, price) => new RoadsideAdvertisementServerCommand(homeId,
                standIndex,
                itemGlobalId,
                sold,
                amount,
                price)),
        new ReleaseLayout<RoadsideAdvertisementServerCommand>(Release17499.Version,
            Codecs.Unit(static () => new RoadsideAdvertisementServerCommand(new LongId(highInt32: 0, lowInt32: 0),
                StandIndex: 0,
                ItemGlobalId: 0,
                Sold: false,
                Amount: 0,
                Price: 0)))));
}
