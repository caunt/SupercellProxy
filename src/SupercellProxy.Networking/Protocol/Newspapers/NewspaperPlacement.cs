using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Newspapers;

/// <summary>
/// One roadside shop advertisement in a newspaper edition: the advertising farm and the items it advertises.
/// </summary>
/// <param name="PlayerLevel">Level of the farm whose shop is advertised, shown on the ad.</param>
/// <param name="HomeId">Farm whose roadside shop is advertised; visiting it shows the shop.</param>
/// <param name="Price">Coin price of the advertised stand.</param>
/// <param name="SlotIndex">Position of the advertised stand in the farm's roadside shop.</param>
/// <param name="Quantity">How many goods the advertised stand holds.</param>
/// <param name="ItemGlobalId">Global id of the advertised goods.</param>
/// <param name="Flag">Switch that closes the advertisement; its meaning is not identified.</param>
public sealed record NewspaperPlacement(int PlayerLevel,
    [property: JsonPropertyName("HomeId")] LongId HomeId,
    int Price,
    int SlotIndex,
    int Quantity,
    int ItemGlobalId,
    bool Flag) : ICodecProvider<NewspaperPlacement>
{
    /// <inheritdoc />
    public static ICodec<NewspaperPlacement> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.PlayerLevel,
        Codecs.LongId,
        static value => value.HomeId,
        Codecs.VarInt,
        static value => value.Price,
        Codecs.VarInt,
        static value => value.SlotIndex,
        Codecs.VarInt,
        static value => value.Quantity,
        Codecs.VarInt,
        static value => value.ItemGlobalId,
        Codecs.Boolean,
        static value => value.Flag,
        static (index, homeId, price, slotIndex, quantity, itemGlobalId, flag) => new NewspaperPlacement(index,
            homeId,
            price,
            slotIndex,
            quantity,
            itemGlobalId,
            flag));
}
