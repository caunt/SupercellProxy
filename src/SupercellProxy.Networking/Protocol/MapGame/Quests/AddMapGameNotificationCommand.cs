using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Quests;

/// <summary>Adds a count to the Valley notification list for a daily-quest progression row (native execute 0x1004c9624), apparently a debug command.</summary>
/// <param name="DataGlobalId">A mapgame_daily_quests_progression row; native refuses any other.</param>
/// <param name="Count">The count added to the row's notification entry.</param>
public sealed record AddMapGameNotificationCommand(int DataGlobalId, int Count) : CodecCommand<AddMapGameNotificationCommand>, ICommandCodecProvider<AddMapGameNotificationCommand>
{
    /// <inheritdoc />
    public static CommandCodec<AddMapGameNotificationCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.DataGlobalId,
        Codecs.VarInt,
        static command => command.Count,
        static (dataGlobalId, count) => new AddMapGameNotificationCommand(dataGlobalId, count)));
}
