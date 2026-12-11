using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Customization;

/// <summary>Places an owned customization part into its style guide at the renovator stand (native piece state 1 to 2).</summary>
/// <param name="StyleGuideGlobalId">The style guide's data id (customization_styleguide).</param>
/// <param name="PartGlobalId">The customization part's data id (a truck, house or roadside shop part).</param>
public sealed record ApplyCustomizationCommand(int StyleGuideGlobalId, int PartGlobalId) : CodecCommand<ApplyCustomizationCommand>, ICommandCodecProvider<ApplyCustomizationCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ApplyCustomizationCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.StyleGuideGlobalId,
        Codecs.VarInt,
        static command => command.PartGlobalId,
        static (styleGuideGlobalId, partGlobalId) => new ApplyCustomizationCommand(styleGuideGlobalId, partGlobalId)));
}
