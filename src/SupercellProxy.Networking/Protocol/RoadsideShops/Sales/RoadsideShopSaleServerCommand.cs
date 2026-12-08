using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.RoadsideShops.Sales;

/// <summary>Cancels a sale on a roadside shop stand: the stand that matches every field is no longer sold.</summary>
/// <param name="BuyerHomeId">Home of the player who bought the stand.</param>
/// <param name="OwnerHomeId">Home of the seller.</param>
/// <param name="ItemGlobalId">Global id of the sold goods.</param>
/// <param name="StandIndex">Position of the sold stand in the seller's shop.</param>
/// <param name="Amount">How many goods were on the stand.</param>
/// <param name="Price">Coin price of the stand.</param>
public sealed record RoadsideShopSaleServerCommand(LongId BuyerHomeId, LongId OwnerHomeId, int ItemGlobalId, int StandIndex, int Amount, int Price) : CodecServerCommand<RoadsideShopSaleServerCommand>, ICommandCodecProvider<RoadsideShopSaleServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RoadsideShopSaleServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.LongId,
        static command => command.BuyerHomeId,
        Codecs.LongId,
        static command => command.OwnerHomeId,
        Codecs.BigEndianInt32,
        static command => command.ItemGlobalId,
        Codecs.BigEndianInt32,
        static command => command.StandIndex,
        Codecs.BigEndianInt32,
        static command => command.Amount,
        Codecs.BigEndianInt32,
        static command => command.Price,
        static (buyerHomeId, ownerHomeId, itemGlobalId, standIndex, amount, price) => new RoadsideShopSaleServerCommand(buyerHomeId,
            ownerHomeId,
            itemGlobalId,
            standIndex,
            amount,
            price)));
}
