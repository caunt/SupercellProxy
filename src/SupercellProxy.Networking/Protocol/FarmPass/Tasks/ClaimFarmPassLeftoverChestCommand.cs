using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Tasks;

/// <summary>Claims the chest of rewards left unclaimed when a Farm Pass season ended (native execute 0x10048e654).</summary>
/// <param name="ChronosEventId">The event id of the season the chest belongs to.</param>
public sealed record ClaimFarmPassLeftoverChestCommand(int ChronosEventId) : CodecCommand<ClaimFarmPassLeftoverChestCommand>, ICommandCodecProvider<ClaimFarmPassLeftoverChestCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ClaimFarmPassLeftoverChestCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.ChronosEventId,
        static chronosEventId => new ClaimFarmPassLeftoverChestCommand(chronosEventId)));
}
