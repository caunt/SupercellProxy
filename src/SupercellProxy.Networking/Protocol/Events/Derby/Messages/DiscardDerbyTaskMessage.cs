using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Messages;

/// <summary>Requests resolution of the player's selected task using its current board status.</summary>
/// <param name="TaskBoardIndex">The zero-based board slot of the task being resolved.</param>
/// <param name="TaskStatus">The state the sender currently sees for that slot, the same value as <see cref="DerbyTaskEntry.Status"/>: 1 open, 2 held by another member, 3 held by the player, 4 and 5 expired, 6 and 8 discarded and waiting for a new task, 7 completed.</param>
/// <param name="NeighborhoodId">The identifier of the neighborhood whose derby board holds the task.</param>
/// <param name="PlayerId">The account identifier of the player who holds the task.</param>
/// <param name="IsHeldTask"><see langword="true"/> when the trashed task is one the player holds (status 3) or one that expired (status 5); the client sends <see langword="false"/> for a task in any other state.</param>
public sealed record DiscardDerbyTaskMessage(int TaskBoardIndex, int TaskStatus, LongId NeighborhoodId, LongId PlayerId, bool IsHeldTask) : CodecMessage<DiscardDerbyTaskMessage>, ICodecProvider<DiscardDerbyTaskMessage>
{
    /// <inheritdoc />
    public static ICodec<DiscardDerbyTaskMessage> Codec { get; } = Codecs.Complete(Codecs.Composite(Codecs.VarInt,
            static message => message.TaskBoardIndex,
            Codecs.VarInt,
            static message => message.TaskStatus,
            Codecs.LongId,
            static message => message.NeighborhoodId,
            Codecs.LongId,
            static message => message.PlayerId,
            Codecs.Boolean,
            static message => message.IsHeldTask,
            static (taskBoardIndex, taskStatus, neighborhoodId, playerId, isHeldTask) => new DiscardDerbyTaskMessage(taskBoardIndex,
                taskStatus,
                neighborhoodId,
                playerId,
                isHeldTask)),
        trailingDataMessage: "The derby message has trailing data.");

    /// <summary>Omits identifiers from diagnostic text.</summary>
    /// <returns>The type name <c>DiscardDerbyTaskMessage</c> alone, so the neighborhood and player identifiers never reach logs.</returns>
    public override string ToString()
    {
        return nameof(DiscardDerbyTaskMessage);
    }
}
