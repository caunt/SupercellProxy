using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Rankings;

/// <summary>
/// Clientbound leaderboard page for a neighbourhood object event.
/// </summary>
public sealed record NeighborhoodObjectLeaderboardListMessage : CodecMessage<NeighborhoodObjectLeaderboardListMessage>, ICodecProvider<NeighborhoodObjectLeaderboardListMessage>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodObjectLeaderboardListMessage> Codec { get; } = Codecs.Complete(Codecs.Composite(Codecs.VarInt,
            static message => message.LeaderboardType,
            Codecs.VarInt,
            static message => message.OwnerId,
            Codecs.VarInt,
            static message => message.Value2,
            RankingEntry.ListCodec,
            static message => message.Entries,
            static (leaderboardType, ownerId, value2, entries) => new NeighborhoodObjectLeaderboardListMessage
            {
                LeaderboardType = leaderboardType,
                OwnerId = ownerId,
                Value2 = value2,
                Entries = entries,
            }),
        trailingDataMessage: "The player-ranking page has trailing data.");

    /// <summary>
    /// Gets or sets the board's lines in rank order; <see langword="null"/> when the list is absent.
    /// </summary>
    /// <value>The entries that follow the three leading numbers, each with rank, score, account, farm name, level and farm; <see langword="null"/> when native wrote a count of -1, and empty when it wrote 0.</value>
    public ImmutableArray<RankingEntry>? Entries { get; init; }

    /// <summary>Gets or sets which of the two neighborhood object leaderboards the page is for (0 or 1); native drops a page whose type differs from the one it asked for.</summary>
    /// <value>The var-int at the very start of the payload.</value>
    public int LeaderboardType { get; init; }

    /// <summary>Gets or sets the neighborhood object the board belongs to; native applies the page only when it matches the open event's object.</summary>
    /// <value>The var-int that follows <see cref="LeaderboardType"/>.</value>
    public int OwnerId { get; init; }

    /// <summary>Gets or sets a second value native compares with the open event's object before applying the page; what it holds is not identified.</summary>
    /// <value>The var-int that follows <see cref="OwnerId"/> and comes right before the entry list.</value>
    public int Value2 { get; init; }

    /// <summary>
    /// Returns only the type name, keeping player names out of logs.
    /// </summary>
    /// <returns>The constant text <c>NeighborhoodObjectLeaderboardListMessage</c>, whatever the page holds.</returns>
    public override string ToString()
    {
        return nameof(NeighborhoodObjectLeaderboardListMessage);
    }
}
