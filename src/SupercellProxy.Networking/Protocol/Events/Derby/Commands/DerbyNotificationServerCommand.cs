using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Commands;

/// <summary>Reports a derby request result whose native effects are presentation callbacks.</summary>
/// <param name="NotificationType">The kind of notification: values below 1 are refused, 1 is a bingo completion that plays a sound, other values do nothing.</param>
/// <param name="NeighborhoodId">The neighbourhood the notification is about.</param>
/// <param name="InstanceId">The derby instance the notification is about, or <see langword="null"/> when the server sends none.</param>
/// <param name="TaskGlobalId">Bingo task the notification is about, sent before its card position. The client decodes it and never reads it.</param>
/// <param name="TaskIndex">Position of that tile on the 16-tile bingo card. Never read by the client.</param>
/// <param name="BingoCompletion">Which bingo completion to celebrate: 0 for a single tile, 1, 2 or 3 for the first, second or third bingo line.</param>
public sealed record DerbyNotificationServerCommand(int NotificationType, LongId NeighborhoodId, LongId? InstanceId, int TaskGlobalId, int TaskIndex, int BingoCompletion) : CodecServerCommand<DerbyNotificationServerCommand>, ICommandCodecProvider<DerbyNotificationServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<DerbyNotificationServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.NotificationType,
        Codecs.LongId,
        static command => command.NeighborhoodId,
        Codecs.OptionalLongId,
        static command => command.InstanceId,
        Codecs.VarInt,
        static command => command.TaskGlobalId,
        Codecs.VarInt,
        static command => command.TaskIndex,
        Codecs.VarInt,
        static command => command.BingoCompletion,
        static (notificationType, neighborhoodId, instanceId, taskGlobalId, taskIndex, bingoCompletion) => new DerbyNotificationServerCommand(notificationType,
            neighborhoodId,
            instanceId,
            taskGlobalId,
            taskIndex,
            bingoCompletion)));
}
