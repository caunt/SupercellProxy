using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Shop;

/// <summary>
/// Buys an item from a decoration-event shop with decoration-event currency (execute 0x1004c6f60, checks 0x1004c6d68): native gives the item's
/// normal deliverable, or its fallback when the normal one cannot be received, and counts the purchase against that tier's limit.
/// </summary>
/// <param name="ItemIndex">The item's position in the shop event's shopItems (native field +0x2c).</param>
/// <param name="EventId">The shop's live event id, a type-45 event (native field +0x24).</param>
/// <param name="DisplayValue">A value native passes only to the client's purchase listener and never checks (native field +0x28).</param>
public sealed record BuyDecorationEventShopItemCommand(int ItemIndex, int EventId, int DisplayValue)
    : CodecCommand<BuyDecorationEventShopItemCommand>, ICommandCodecProvider<BuyDecorationEventShopItemCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BuyDecorationEventShopItemCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.ItemIndex,
            Codecs.VarInt,
            static command => command.EventId,
            Codecs.VarInt,
            static command => command.DisplayValue,
            static (itemIndex, eventId, displayValue) => new BuyDecorationEventShopItemCommand(itemIndex, eventId, displayValue)),
        CommandLayout.MetadataFirst);
}
