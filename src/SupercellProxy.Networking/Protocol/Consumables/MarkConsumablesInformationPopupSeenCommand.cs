using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Consumables;

/// <summary>Records that the consumables information popup has been shown, so the supply shed does not show it again; native refuses it when the popup is already marked seen.</summary>
public sealed record MarkConsumablesInformationPopupSeenCommand : CodecCommand<MarkConsumablesInformationPopupSeenCommand>, ICommandCodecProvider<MarkConsumablesInformationPopupSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkConsumablesInformationPopupSeenCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new MarkConsumablesInformationPopupSeenCommand()), CommandLayout.MetadataFirst);
}
