using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Board;

/// <summary>Records the leaderboard standing the client fetched for a board event (native execute 0x10048cc50).</summary>
/// <param name="EventId">Task event the task belongs to.</param>
/// <param name="Rank">The player's rank.</param>
/// <param name="ResetPreviousRanks"><see langword="true"/> to copy the latest ranks to the previous ones.</param>
/// <param name="TopRanks">The account ids at the top of the leaderboard.</param>
/// <param name="LeaderboardId">The leaderboard bucket the standing belongs to; native stores it on the board entry.</param>
/// <param name="LeaderboardMinimumLevel">The lowest player level of the leaderboard's bucket.</param>
public sealed record UpdateEventLeaderboardStandingCommand(int EventId, int Rank, bool ResetPreviousRanks, ReadOnlyMemory<long> TopRanks, long LeaderboardId, int LeaderboardMinimumLevel) : CodecCommand<UpdateEventLeaderboardStandingCommand>, ICommandCodecProvider<UpdateEventLeaderboardStandingCommand>
{
    /// <inheritdoc />
    public static CommandCodec<UpdateEventLeaderboardStandingCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.EventId,
        Codecs.VarInt,
        static command => command.Rank,
        Codecs.Boolean,
        static command => command.ResetPreviousRanks,
        Codecs.Memory(Codecs.VarLong),
        static command => command.TopRanks,
        Codecs.VarLong,
        static command => command.LeaderboardId,
        Codecs.VarInt,
        static command => command.LeaderboardMinimumLevel,
        static (eventId, rank, resetPreviousRanks, topRanks, leaderboardId, leaderboardMinimumLevel) => new UpdateEventLeaderboardStandingCommand(eventId,
            rank,
            resetPreviousRanks,
            topRanks,
            leaderboardId,
            leaderboardMinimumLevel)));
}
