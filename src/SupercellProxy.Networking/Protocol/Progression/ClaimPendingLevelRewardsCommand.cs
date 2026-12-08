using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Progression;

/// <summary>
/// Claims the rewards of every level the player reached but has not claimed yet (native execute 0x10046b374): each level's rewards are granted,
/// in reverse order within the level, and the pending range is cleared. The server refuses it when nothing is pending.
/// </summary>
public sealed record ClaimPendingLevelRewardsCommand : CodecCommand<ClaimPendingLevelRewardsCommand>, ICommandCodecProvider<ClaimPendingLevelRewardsCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ClaimPendingLevelRewardsCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new ClaimPendingLevelRewardsCommand()));
}
