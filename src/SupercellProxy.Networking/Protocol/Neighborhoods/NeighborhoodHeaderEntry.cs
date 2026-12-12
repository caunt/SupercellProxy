using System.Collections.Immutable;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods;

/// <summary>
/// Profile of one neighbourhood as neighbourhood lists show it: name, tag, emblem, description, settings and statistics.
/// Meanings marked as likely come from comparing captured profiles.
/// </summary>
public sealed record NeighborhoodHeaderEntry : ICodecProvider<NeighborhoodHeaderEntry>
{
    private const int AdditionalValueCount = 4;
    private const int BadgeCount = 3;
    private const int HeaderCount = 3;
    private const int StatisticCount = 24;

    /// <inheritdoc />
    public static ICodec<NeighborhoodHeaderEntry> Codec { get; } = Codecs.Composite(Codecs.FixedArray(Codecs.VarInt, HeaderCount),
        static entry => entry.HeaderValues,
        Codecs.Boolean,
        static entry => entry.IsTaskLogShared,
        Codecs.Boolean,
        static entry => entry.IsFamilyFriendly,
        Codecs.OptionalUtf8String,
        static entry => entry.Name,
        Codecs.LongId,
        static entry => entry.Id,
        Codecs.FixedArray(Codecs.VarInt, BadgeCount),
        static entry => entry.BadgeValues,
        Codecs.OptionalUtf8String,
        static entry => entry.Description,
        Codecs.VarInt,
        static entry => entry.Language,
        Codecs.BigEndianUInt64,
        static entry => entry.TagMask,
        Codecs.OptionalLongId,
        static entry => entry.ReservedId,
        Codecs.FixedArray(Codecs.VarInt, StatisticCount),
        static entry => entry.Statistics,
        Codecs.OptionalLongId,
        static entry => entry.LeaderAvatarId,
        Codecs.VarInt,
        static entry => entry.ChampionLeagueType,
        Codecs.Optional(ChampionLeagueScoreList.Codec),
        static entry => entry.ChampionLeagueScores,
        TrailingBlock.Codec,
        static entry => new TrailingBlock(entry.CurrentDerbyValues,
            entry.AdditionalText,
            entry.RecommendationReason,
            entry.SecondRecommendationReason),
        static (headerValues,
            isTaskLogShared,
            isFamilyFriendly,
            name,
            id,
            badgeValues,
            description,
            value,
            tagMask,
            reservedId,
            statistics,
            leaderAvatarId,
            championLeagueType,
            championLeagueScores,
            trailingBlock) => new NeighborhoodHeaderEntry
            {
                HeaderValues = headerValues,
                IsTaskLogShared = isTaskLogShared,
                IsFamilyFriendly = isFamilyFriendly,
                Name = name,
                Id = id,
                BadgeValues = badgeValues,
                Description = description,
                Language = value,
                TagMask = tagMask,
                ReservedId = reservedId,
                Statistics = statistics,
                LeaderAvatarId = leaderAvatarId,
                ChampionLeagueType = championLeagueType,
                ChampionLeagueScores = championLeagueScores,
                CurrentDerbyValues = trailingBlock.CurrentDerbyValues,
                AdditionalText = trailingBlock.AdditionalText,
                RecommendationReason = trailingBlock.RecommendationReason,
                SecondRecommendationReason = trailingBlock.SecondRecommendationReason,
            });

    /// <summary>Gets or sets the neighbourhood's tag, such as #GJQ0JP9J.</summary>
    /// <value>An optional string read near the end of the profile, after <see cref="CurrentDerbyValues"/>; <see langword="null"/> when the server writes it as absent.</value>
    public string? AdditionalText { get; init; }

    /// <summary>
    /// Gets or sets three settings: the first is 0 or 1 and likely the join type, the second looks like the language index, and the third
    /// like the required level (10 to 70 in the captures).
    /// </summary>
    /// <value>Exactly three VarInts, the first fields of the profile; defaults to three zeros and must keep that length to encode.</value>
    public ImmutableArray<int> HeaderValues { get; init; } = ImmutableCollectionsMarshal.AsImmutableArray(new int[HeaderCount]);

    /// <summary>Gets or sets the global ids of the three parts of the neighbourhood's emblem.</summary>
    /// <value>Exactly three VarInts, read right after <see cref="Id"/>; defaults to three zeros and must keep that length to encode.</value>
    public ImmutableArray<int> BadgeValues { get; init; } = ImmutableCollectionsMarshal.AsImmutableArray(new int[BadgeCount]);

    /// <summary>Gets or sets the description the neighbourhood wrote about itself.</summary>
    /// <value>Free text chosen by the neighbourhood, or <see langword="null"/> when the server writes it as absent.</value>
    public string? Description { get; init; }

    /// <summary>Gets or sets whether the neighbourhood shares its derby task log.</summary>
    /// <value><see langword="true"/> if the server set the boolean read right after <see cref="HeaderValues"/>; otherwise, <see langword="false"/>.</value>
    public bool IsTaskLogShared { get; init; }

    /// <summary>Gets or sets whether the neighbourhood is marked as suitable for all ages.</summary>
    /// <value><see langword="true"/> if the server set the boolean read after <see cref="IsTaskLogShared"/> and before <see cref="Name"/>; otherwise, <see langword="false"/>.</value>
    public bool IsFamilyFriendly { get; init; }

    /// <summary>Gets or sets the neighbourhood's trophy counters: slots 0 to 2 count derby trophies (one per trophy kind) and slots 3 to 20 count derby league trophies (one per league); native reads no getter for slots 21 to 23, and slot 22 is -1 in every capture.</summary>
    /// <value>Exactly 24 VarInts read after <see cref="ReservedId"/>; defaults to zeros and must keep that length to encode.</value>
    public ImmutableArray<int> Statistics { get; init; } = ImmutableCollectionsMarshal.AsImmutableArray(new int[StatisticCount]);

    /// <summary>Gets or sets the neighbourhood's past champion-league derby results; <see langword="null"/> when the profile carries none.</summary>
    /// <value>An optional block read after <see cref="ChampionLeagueType"/>, holding one record per past derby.</value>
    public ChampionLeagueScoreList? ChampionLeagueScores { get; init; }

    /// <summary>Gets or sets the id of the neighbourhood.</summary>
    /// <value>The neighbourhood's server id, the same id that membership commands and member-list requests name.</value>
    [JsonPropertyName("Id")]
    public LongId Id { get; init; }

    /// <summary>Gets or sets a small number (-1 to 4 in captures) sent just before ChampionLeagueScores, -1 when none; the client never reads it.</summary>
    /// <value>The VarInt read after <see cref="LeaderAvatarId"/> and before <see cref="ChampionLeagueScores"/>.</value>
    public int ChampionLeagueType { get; init; }

    /// <summary>Gets or sets the name of the neighbourhood.</summary>
    /// <value>The display name players chose, or <see langword="null"/> when the server writes it as absent.</value>
    public string? Name { get; init; }

    /// <summary>Gets or sets an optional id that is absent in every capture; the client never reads it.</summary>
    /// <value>An optional long id read after <see cref="TagMask"/>; <see langword="null"/> when absent.</value>
    [JsonPropertyName("OptionalId0")]
    public LongId? ReservedId { get; init; }

    /// <summary>Gets or sets an optional account id, likely the leader; the client never reads it.</summary>
    /// <value>An optional long id read after <see cref="Statistics"/>; <see langword="null"/> when the profile carries none.</value>
    [JsonPropertyName("OptionalId1")]
    public LongId? LeaderAvatarId { get; init; }

    /// <summary>Gets or sets the neighbourhood's play-style tags as a bit mask.</summary>
    /// <value>Bit n set means tag n of the neighbourhood tag table; native sends it as two 32-bit words, high word first, after <see cref="Language"/>.</value>
    [JsonPropertyName("TagMask")]
    public ulong TagMask { get; init; }

    /// <summary>Gets or sets four numbers the client never reads: the third looks like derby points, the fourth is 0 or a Unix time in seconds.</summary>
    /// <value>Exactly four VarInts read after <see cref="ChampionLeagueScores"/>; defaults to zeros and must keep that length to encode.</value>
    public ImmutableArray<int> CurrentDerbyValues { get; init; } = ImmutableCollectionsMarshal.AsImmutableArray(new int[AdditionalValueCount]);

    /// <summary>Gets or sets the main reason the neighbourhood is recommended: 1 same language, 2 matching level, 3 same region, 4 friends are members; 0 or -1 none.</summary>
    /// <value>The VarInt read after <see cref="AdditionalText"/>.</value>
    public int RecommendationReason { get; init; }

    /// <summary>Gets or sets the second reason the neighbourhood is recommended, with the same values as the main reason; -1 none.</summary>
    /// <value>The last VarInt of the profile.</value>
    public int SecondRecommendationReason { get; init; }

    /// <summary>Gets or sets the language of the neighbourhood, as an index into the language list.</summary>
    /// <value>The VarInt read after <see cref="Description"/>.</value>
    public int Language { get; init; }

    /// <summary>Returns only the type name, without the profile's fields.</summary>
    /// <returns>Always <c>NeighborhoodHeaderEntry</c>, so logs never show names, tags or ids.</returns>
    public override string ToString()
    {
        return nameof(NeighborhoodHeaderEntry);
    }

    // The values native reads after the champion-league results, as one group to keep the field list within a composite.
    private readonly record struct TrailingBlock(ImmutableArray<int> CurrentDerbyValues, string? AdditionalText, int RecommendationReason, int SecondRecommendationReason)
    {
        public static ICodec<TrailingBlock> Codec { get; } = Codecs.Composite(Codecs.FixedArray(Codecs.VarInt, AdditionalValueCount),
            static segment => segment.CurrentDerbyValues,
            Codecs.OptionalUtf8String,
            static segment => segment.AdditionalText,
            Codecs.VarInt,
            static segment => segment.RecommendationReason,
            Codecs.VarInt,
            static segment => segment.SecondRecommendationReason,
            static (currentDerbyValues, additionalText, recommendationReason, secondRecommendationReason) => new TrailingBlock(currentDerbyValues,
                additionalText,
                recommendationReason,
                secondRecommendationReason));
    }
}
