using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Quests;

/// <summary>Collects one of the player's pawn notifications into the Valley notification list (native execute 0x1004cb89c).</summary>
/// <param name="NotificationGlobalId">The mapgame_notifications row of the pawn's pending notification.</param>
public sealed record CollectMapGamePawnNotificationCommand(int NotificationGlobalId) : CodecCommand<CollectMapGamePawnNotificationCommand>, ICommandCodecProvider<CollectMapGamePawnNotificationCommand>
{
    /// <inheritdoc />
    public static CommandCodec<CollectMapGamePawnNotificationCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.NotificationGlobalId,
        static notificationGlobalId => new CollectMapGamePawnNotificationCommand(notificationGlobalId)));
}
