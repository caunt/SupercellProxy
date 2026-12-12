using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods;

/// <summary>The neighbourhood's past champion-league derby results, as sent with its profile.</summary>
public sealed record ChampionLeagueScoreList : ICodecProvider<ChampionLeagueScoreList>
{
    private const int MaximumEntryCount = 10_000;

    /// <inheritdoc />
    public static ICodec<ChampionLeagueScoreList> Codec { get; } = Codecs.Composite(Codecs.NullableArray(ChampionLeagueScoreEntry.Codec,
            CollectionCount.AtMost(MaximumEntryCount).WithStrictAbsence()),
        static list => list.Entries,
        static entries => new ChampionLeagueScoreList
        {
            Entries = entries,
        });

    /// <summary>Gets or sets the past results, oldest first; <see langword="null"/> when the list is absent.</summary>
    /// <value>At most 10,000 results; a longer list fails to decode.</value>
    public ImmutableArray<ChampionLeagueScoreEntry>? Entries { get; init; }
}
