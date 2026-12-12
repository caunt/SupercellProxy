using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Messages;

/// <summary>One tile of the bingo derby card.</summary>
/// <param name="TaskGlobalId">The task definition shown on this bingo tile.</param>
/// <param name="TaskIndex">The tile's position on the bingo card, 0 to 15.</param>
/// <param name="State">The tile's state; 0 while it is open.</param>
/// <param name="CompletedAmount">How many times the tile's task has been done.</param>
/// <param name="RequiredAmount">How many times the task must be done to complete the tile.</param>
public sealed record DerbyBingoTile(int TaskGlobalId, int TaskIndex, int State, int CompletedAmount, int RequiredAmount) : ICodecProvider<DerbyBingoTile>
{
    /// <inheritdoc />
    public static ICodec<DerbyBingoTile> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.TaskGlobalId,
        Codecs.VarInt,
        static value => value.TaskIndex,
        Codecs.VarInt,
        static value => value.State,
        Codecs.VarInt,
        static value => value.CompletedAmount,
        Codecs.VarInt,
        static value => value.RequiredAmount,
        static (taskGlobalId, taskIndex, state, completedAmount, requiredAmount) => new DerbyBingoTile(taskGlobalId,
            taskIndex,
            state,
            completedAmount,
            requiredAmount));
}
