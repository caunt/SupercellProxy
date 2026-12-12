using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Avatars.Collections;

/// <summary>
/// One shop purchase: time, price in US cents, where it was bought, and the goods bought.
/// </summary>
/// <param name="Timestamp">The time of the purchase, written as an Int64; receipts in <see cref="PurchaseHistory.Receipts"/> are ordered by it.</param>
/// <param name="PriceUsdCents">Price paid in US cents, saved as USDCentsSpent and added to the player's total spending.</param>
/// <param name="PurchaseSource">Where the purchase was made, saved as PurchaseSource. 1 is the Supercell Store; its spending is also added to the store-only total. Other values are in-game store sources.</param>
/// <param name="Goods">The goods bought, as pairs of an Int32 global id and a VarInt amount; empty when the receipt lists no goods.</param>
public sealed record PurchaseReceipt(long Timestamp, int PriceUsdCents, int PurchaseSource, ImmutableArray<KeyValuePair<int, int>> Goods) : ICodecProvider<PurchaseReceipt>
{
    /// <inheritdoc />
    public static ICodec<PurchaseReceipt> Codec { get; } = Codecs.Composite(Codecs.BigEndianInt64,
        static receipt => receipt.Timestamp,
        Codecs.VarInt,
        static receipt => receipt.PriceUsdCents,
        Codecs.VarInt,
        static receipt => receipt.PurchaseSource,
        Codecs.Array(Codecs.Composite(Codecs.BigEndianInt32,
                static good => good.Key,
                Codecs.VarInt,
                static good => good.Value,
                static (key, value) => new KeyValuePair<int, int>(key, value)),
            CollectionCount.Bounded),
        static receipt => receipt.Goods,
        static (timestamp, priceUsdCents, purchaseSource, goods) => new PurchaseReceipt(timestamp,
            priceUsdCents,
            purchaseSource,
            goods));
}
