using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Tasks;

/// <summary>Unlocks an extra weekly Farm Pass goal with diamonds (native execute 0x10048e10c); the goal then counts progress like any other.</summary>
/// <param name="WeeklyTaskIndex">Index of the locked goal in the weekly task list.</param>
public sealed record UnlockFarmPassDiamondGoalCommand(int WeeklyTaskIndex) : CodecCommand<UnlockFarmPassDiamondGoalCommand>, ICommandCodecProvider<UnlockFarmPassDiamondGoalCommand>
{
    /// <inheritdoc />
    public static CommandCodec<UnlockFarmPassDiamondGoalCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.WeeklyTaskIndex,
        static weeklyTaskIndex => new UnlockFarmPassDiamondGoalCommand(weeklyTaskIndex)));
}
