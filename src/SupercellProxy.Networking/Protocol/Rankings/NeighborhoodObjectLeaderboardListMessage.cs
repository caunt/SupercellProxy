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
            static message => message.EventId,
            Codecs.VarInt,
            static message => message.EventVariantId,
            RankingEntry.ListCodec,
            static message => message.Entries,
            static (leaderboardType, eventId, eventVariantId, entries) => new NeighborhoodObjectLeaderboardListMessage
            {
                LeaderboardType = leaderboardType,
                EventId = eventId,
                EventVariantId = eventVariantId,
                Entries = entries,
            }),
        trailingDataMessage: "The player-ranking page has trailing data.");

    /// <summary>
    /// Gets or sets the board's lines in rank order; <see langword="null"/> when the list is absent.
    /// </summary>
    /// <value>The entries that follow the three leading numbers, each with rank, score, account, farm name, level and farm; <see langword="null"/> when native wrote a count of -1, and empty when it wrote 0.</value>
    public ImmutableArray<RankingEntry>? Entries { get; init; }

    /// <summary>Gets or sets the live event the board belongs to.</summary>
    /// <value>Native applies the page only when it matches the id of the event that owns the neighbourhood object.</value>
    public int EventId { get; init; }

    /// <summary>Gets or sets the variant of the live event the board belongs to.</summary>
    /// <value>Native applies the page only when it matches the variant of the event that owns the neighbourhood object; 0 in every capture.</value>
    public int EventVariantId { get; init; }

    /// <summary>Gets or sets which of the two neighborhood object leaderboards the page is for (0 or 1); native drops a page whose type differs from the one it asked for.</summary>
    /// <value>The var-int at the very start of the payload.</value>
    public int LeaderboardType { get; init; }

    /// <summary>
    /// Returns only the type name, keeping player names out of logs.
    /// </summary>
    /// <returns>The constant text <c>NeighborhoodObjectLeaderboardListMessage</c>, whatever the page holds.</returns>
    public override string ToString()
    {
        return nameof(NeighborhoodObjectLeaderboardListMessage);
    }
}
