using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Settings;

/// <summary>Records that the Supercell ID reminder was shown: its count and time (native execute 0x1004a3c10).</summary>
public sealed record MarkScidReminderShownCommand : CodecCommand<MarkScidReminderShownCommand>, ICommandCodecProvider<MarkScidReminderShownCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkScidReminderShownCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new MarkScidReminderShownCommand()));
}
