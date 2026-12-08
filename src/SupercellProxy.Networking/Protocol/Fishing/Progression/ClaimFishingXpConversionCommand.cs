using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Fishing.Progression;

/// <summary>Claims the one-time conversion of earlier fishing progress into fishing experience and three goods; native allows it once, at the lake, while the fishing experience manager is waiting for the claim.</summary>
public sealed record ClaimFishingXpConversionCommand : CodecCommand<ClaimFishingXpConversionCommand>, ICommandCodecProvider<ClaimFishingXpConversionCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ClaimFishingXpConversionCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new ClaimFishingXpConversionCommand()), CommandLayout.MetadataFirst);
}
