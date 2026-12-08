using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Gifts;

/// <summary>Skips the time-limited catalogue slot's cooldown for diamonds, so its next gift is offered at once (native execute 0x1004ab3b8).</summary>
/// <param name="CatalogueSlotGlobalId">The catalogue slot row (catalogue_gifts.csv) whose cooldown is skipped.</param>
public sealed record BuyCatalogueGiftWithDiamondsCommand(int CatalogueSlotGlobalId) : CodecCommand<BuyCatalogueGiftWithDiamondsCommand>, ICommandCodecProvider<BuyCatalogueGiftWithDiamondsCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BuyCatalogueGiftWithDiamondsCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.CatalogueSlotGlobalId,
        static catalogueSlotGlobalId => new BuyCatalogueGiftWithDiamondsCommand(catalogueSlotGlobalId)));
}
