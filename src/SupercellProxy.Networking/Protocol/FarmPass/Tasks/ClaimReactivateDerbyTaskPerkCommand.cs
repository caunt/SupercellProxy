using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Tasks;

/// <summary>Claims and activates the Farm Pass perk that reactivates a derby task (native execute 0x10048eafc).</summary>
public sealed record ClaimReactivateDerbyTaskPerkCommand : CodecCommand<ClaimReactivateDerbyTaskPerkCommand>, ICommandCodecProvider<ClaimReactivateDerbyTaskPerkCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ClaimReactivateDerbyTaskPerkCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new ClaimReactivateDerbyTaskPerkCommand()));
}
