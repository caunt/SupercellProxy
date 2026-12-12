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
        static entry => entry.OptionalId0,
        Codecs.FixedArray(Codecs.VarInt, StatisticCount),
        static entry => entry.Statistics,
        Codecs.OptionalLongId,
        static entry => entry.OptionalId1,
        Codecs.VarInt,
        static entry => entry.Metadata,
        Codecs.Optional(NeighborhoodHistory.Codec),
        static entry => entry.History,
        TrailingBlock.Codec,
        static entry => new TrailingBlock(entry.AdditionalValues,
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
            optionalId0,
            statistics,
            optionalId1,
            metadata,
            history,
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
                OptionalId0 = optionalId0,
                Statistics = statistics,
                OptionalId1 = optionalId1,
                Metadata = metadata,
                History = history,
                AdditionalValues = trailingBlock.AdditionalValues,
                AdditionalText = trailingBlock.AdditionalText,
                RecommendationReason = trailingBlock.RecommendationReason,
                SecondRecommendationReason = trailingBlock.SecondRecommendationReason,
            });

    /// <summary>Gets or sets the neighbourhood's tag, such as #GJQ0JP9J.</summary>
    /// <value>An optional string read near the end of the profile, after <see cref="AdditionalValues"/>; <see langword="null"/> when the server writes it as absent.</value>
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
    /// <value>Exactly 24 VarInts read after <see cref="OptionalId0"/>; defaults to zeros and must keep that length to encode.</value>
    public ImmutableArray<int> Statistics { get; init; } = ImmutableCollectionsMarshal.AsImmutableArray(new int[StatisticCount]);

    /// <summary>Gets or sets the weekly history records of the neighbourhood; <see langword="null"/> when the profile carries none.</summary>
    /// <value>An optional block read after <see cref="Metadata"/>, holding one record per week.</value>
    public NeighborhoodHistory? History { get; init; }

    /// <summary>Gets or sets the id of the neighbourhood.</summary>
    /// <value>The neighbourhood's server id, the same id that membership commands and member-list requests name.</value>
    [JsonPropertyName("Id")]
    public LongId Id { get; init; }

    /// <summary>Gets or sets a small number from -1 to 4 in the captures; its meaning is not identified.</summary>
    /// <value>The VarInt read after <see cref="OptionalId1"/> and before <see cref="History"/>.</value>
    public int Metadata { get; init; }

    /// <summary>Gets or sets the name of the neighbourhood.</summary>
    /// <value>The display name players chose, or <see langword="null"/> when the server writes it as absent.</value>
    public string? Name { get; init; }

    /// <summary>Gets or sets an optional id that is absent in every capture; its meaning is not identified.</summary>
    /// <value>An optional long id read after <see cref="TagMask"/>; <see langword="null"/> when absent.</value>
    [JsonPropertyName("OptionalId0")]
    public LongId? OptionalId0 { get; init; }

    /// <summary>Gets or sets the account id sent with most profiles, likely the leader's; not confirmed.</summary>
    /// <value>An optional long id read after <see cref="Statistics"/>; <see langword="null"/> when the profile carries none.</value>
    [JsonPropertyName("OptionalId1")]
    public LongId? OptionalId1 { get; init; }

    /// <summary>Gets or sets the neighbourhood's play-style tags as a bit mask.</summary>
    /// <value>Bit n set means tag n of the neighbourhood tag table; native sends it as two 32-bit words, high word first, after <see cref="Language"/>.</value>
    [JsonPropertyName("TagMask")]
    public ulong TagMask { get; init; }

    /// <summary>
    /// Gets or sets four numbers: the third looks like points and the fourth is 0 or a Unix time in seconds; the first two are not identified.
    /// </summary>
    /// <value>Exactly four VarInts read after <see cref="History"/>; defaults to zeros and must keep that length to encode.</value>
    public ImmutableArray<int> AdditionalValues { get; init; } = ImmutableCollectionsMarshal.AsImmutableArray(new int[AdditionalValueCount]);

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

    // The values native reads after the history, as one group to keep the field list within a composite.
    private readonly record struct TrailingBlock(ImmutableArray<int> AdditionalValues, string? AdditionalText, int RecommendationReason, int SecondRecommendationReason)
    {
        public static ICodec<TrailingBlock> Codec { get; } = Codecs.Composite(Codecs.FixedArray(Codecs.VarInt, AdditionalValueCount),
            static segment => segment.AdditionalValues,
            Codecs.OptionalUtf8String,
            static segment => segment.AdditionalText,
            Codecs.VarInt,
            static segment => segment.RecommendationReason,
            Codecs.VarInt,
            static segment => segment.SecondRecommendationReason,
            static (additionalValues, additionalText, recommendationReason, secondRecommendationReason) => new TrailingBlock(additionalValues,
                additionalText,
                recommendationReason,
                secondRecommendationReason));
    }
}
