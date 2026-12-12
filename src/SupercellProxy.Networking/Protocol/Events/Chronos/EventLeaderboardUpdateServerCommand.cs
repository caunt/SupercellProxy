using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Chronos;

/// <summary>Updates the player's standing in a board event's leaderboard (native execute 0x100494344).</summary>
/// <param name="EventId">Board event the standing belongs to.</param>
/// <param name="Rank">The standing native compares with the previous one to set the event's leaderboard button.</param>
/// <param name="Score">The player's leaderboard score, sent between the rank and the completed flag. The client decodes it and never reads it.</param>
/// <param name="Completed">Whether the event's leaderboard is finished; native keeps the flag once set.</param>
/// <param name="LeaderboardId">The leaderboard the event's ranking belongs to; native saves it on the event as <c>leaderboardId</c> and uses it to request the board.</param>
/// <param name="LeaderboardMinimumLevel">The lowest experience level the event leaderboard groups the player with; native saves it on the event as <c>leaderboardLvlMin</c>.</param>
public sealed record EventLeaderboardUpdateServerCommand(int EventId, int Rank, int Score, bool Completed, long LeaderboardId, int LeaderboardMinimumLevel)
    : CodecServerCommand<EventLeaderboardUpdateServerCommand>, ICommandCodecProvider<EventLeaderboardUpdateServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<EventLeaderboardUpdateServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.EventId,
        Codecs.VarInt,
        static command => command.Rank,
        Codecs.VarInt,
        static command => command.Score,
        Codecs.Boolean,
        static command => command.Completed,
        Codecs.VarLong,
        static command => command.LeaderboardId,
        Codecs.VarInt,
        static command => command.LeaderboardMinimumLevel,
        static (eventId, rank, score, completed, leaderboardId, leaderboardMinimumLevel) => new EventLeaderboardUpdateServerCommand(eventId,
            rank,
            score,
            completed,
            leaderboardId,
            leaderboardMinimumLevel)));
}
