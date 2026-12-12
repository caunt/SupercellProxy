using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Commands;

/// <summary>Reports a derby request result whose native effects are presentation callbacks.</summary>
/// <param name="NotificationType">The kind of notification: values below 1 are refused, 1 is a bingo completion that plays a sound, other values do nothing.</param>
/// <param name="NeighborhoodId">The neighbourhood the notification is about.</param>
/// <param name="InstanceId">The derby instance the notification is about, or <see langword="null"/> when the server sends none.</param>
/// <param name="Value0">A value after the instance id that native decodes and never reads.</param>
/// <param name="Value1">A second value native decodes and never reads.</param>
/// <param name="BingoCompletion">Which bingo completion to celebrate: 0 for a single tile, 1, 2 or 3 for the first, second or third bingo line.</param>
public sealed record DerbyNotificationServerCommand(int NotificationType, LongId NeighborhoodId, LongId? InstanceId, int Value0, int Value1, int BingoCompletion) : CodecServerCommand<DerbyNotificationServerCommand>, ICommandCodecProvider<DerbyNotificationServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<DerbyNotificationServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.NotificationType,
        Codecs.LongId,
        static command => command.NeighborhoodId,
        Codecs.OptionalLongId,
        static command => command.InstanceId,
        Codecs.VarInt,
        static command => command.Value0,
        Codecs.VarInt,
        static command => command.Value1,
        Codecs.VarInt,
        static command => command.BingoCompletion,
        static (notificationType, neighborhoodId, instanceId, value0, value1, bingoCompletion) => new DerbyNotificationServerCommand(notificationType,
            neighborhoodId,
            instanceId,
            value0,
            value1,
            bingoCompletion)));
}
