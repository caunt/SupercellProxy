using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Messages;

/// <summary>Preserves one board group and its associated player identifiers.</summary>
/// <param name="TaskGlobalId">First number of the group; the client never reads it.</param>
/// <param name="TaskIndex">Second number; never read.</param>
/// <param name="CompletedAmount">Third number; never read.</param>
/// <param name="RequiredAmount">Fourth number; never read.</param>
/// <param name="Points">Fifth number; never read.</param>
/// <param name="StartTime">Sixth number; never read.</param>
/// <param name="EndTime">Seventh number, written just before the members; never read.</param>
/// <param name="PlayerIds">The account identifiers listed for the group, in wire order; an empty array when the group names nobody, and at most 65536 entries.</param>
public sealed record DerbyBoardGroupEntry(int TaskGlobalId,
    int TaskIndex,
    int CompletedAmount,
    int RequiredAmount,
    int Points,
    int StartTime,
    int EndTime,
    ImmutableArray<LongId> PlayerIds) : ICodecProvider<DerbyBoardGroupEntry>
{
    /// <inheritdoc />
    public static ICodec<DerbyBoardGroupEntry> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.TaskGlobalId,
        Codecs.VarInt,
        static value => value.TaskIndex,
        Codecs.VarInt,
        static value => value.CompletedAmount,
        Codecs.VarInt,
        static value => value.RequiredAmount,
        Codecs.VarInt,
        static value => value.Points,
        Codecs.VarInt,
        static value => value.StartTime,
        Codecs.VarInt,
        static value => value.EndTime,
        Codecs.Array(Codecs.LongId, CollectionCount.Bounded),
        static value => value.PlayerIds,
        static (taskGlobalId, taskIndex, completedAmount, requiredAmount, points, startTime, endTime, playerIds) => new DerbyBoardGroupEntry(taskGlobalId,
            taskIndex,
            completedAmount,
            requiredAmount,
            points,
            startTime,
            endTime,
            playerIds));

    /// <summary>Omits identifiers from diagnostic text.</summary>
    /// <returns>The type name <c>DerbyBoardGroupEntry</c> alone, without any field values, so player identifiers never reach logs.</returns>
    public override string ToString()
    {
        return nameof(DerbyBoardGroupEntry);
    }
}
