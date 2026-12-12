using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Rankings;

/// <summary>Delivers an event leaderboard to the event popup that requested it.</summary>
/// <param name="EventId">Event the leaderboard belongs to.</param>
/// <param name="Entries">The board's lines in rank order; <see langword="null"/> when the list is absent.</param>
/// <param name="LeaderboardId">The leaderboard this page belongs to; native stores it on the event as <c>leaderboardId</c>.</param>
/// <param name="LeaderboardMinimumLevel">The lowest experience level the leaderboard groups the player with; native stores it on the event as <c>leaderboardLvlMin</c>.</param>
public sealed record EventLeaderboardMessage(int EventId, ReadOnlyMemory<RankingEntry>? Entries, long LeaderboardId, int LeaderboardMinimumLevel) : CodecMessage<EventLeaderboardMessage>, ICodecProvider<EventLeaderboardMessage>
{
    /// <inheritdoc />
    public static ICodec<EventLeaderboardMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.EventId,
        Codecs.NullableMemory(RankingEntry.Codec),
        static message => message.Entries,
        Codecs.VarLong,
        static message => message.LeaderboardId,
        Codecs.VarInt,
        static message => message.LeaderboardMinimumLevel,
        static (eventId, entries, leaderboardId, leaderboardMinimumLevel) => new EventLeaderboardMessage(eventId,
            entries,
            leaderboardId,
            leaderboardMinimumLevel));
}
