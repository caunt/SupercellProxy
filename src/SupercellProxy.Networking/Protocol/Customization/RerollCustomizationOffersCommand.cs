using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Customization;

/// <summary>Buys one more renovator offer for a part category with diamonds; the new part is added to the stock.</summary>
/// <param name="Category">The part category, 0 to 8 (truck, house and roadside shop parts, three each).</param>
public sealed record RerollCustomizationOffersCommand(int Category) : CodecCommand<RerollCustomizationOffersCommand>, ICommandCodecProvider<RerollCustomizationOffersCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RerollCustomizationOffersCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.Category,
            static category => new RerollCustomizationOffersCommand(category)),
        CommandLayout.MetadataFirst);
}
