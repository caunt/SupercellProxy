using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Seen;

/// <summary>Shows the Farm Pass reminder on the Farm Pass building when it is due (native execute 0x10048dba8).</summary>
public sealed record ShowFarmPassReminderCommand : CodecCommand<ShowFarmPassReminderCommand>, ICommandCodecProvider<ShowFarmPassReminderCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ShowFarmPassReminderCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new ShowFarmPassReminderCommand()));
}
