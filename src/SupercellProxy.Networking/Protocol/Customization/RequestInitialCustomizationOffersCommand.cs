using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Customization;

/// <summary>Records that the player looked at the renovator's offers for one building group; it requests nothing from the server.</summary>
/// <param name="TagIndex">The building group: 0 house, 1 truck, 2 roadside shop.</param>
public sealed record RequestInitialCustomizationOffersCommand(int TagIndex) : CodecCommand<RequestInitialCustomizationOffersCommand>, ICommandCodecProvider<RequestInitialCustomizationOffersCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RequestInitialCustomizationOffersCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.TagIndex,
        static tagIndex => new RequestInitialCustomizationOffersCommand(tagIndex)));
}
