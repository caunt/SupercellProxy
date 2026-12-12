using SupercellProxy.Networking.Protocol.Neighborhoods.Directory;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Race;

/// <summary>Preserves the native neighborhood ranking entry and badge.</summary>
/// <param name="Rank">The neighborhood's place in the rankings, written first.</param>
/// <param name="Score">The neighborhood's ranking score, written right after <paramref name="Rank"/>.</param>
/// <param name="PreviousRank">The neighborhood's place in the previous standings, or a negative number when there is none; the rankings list shows a rank up or down arrow from it.</param>
/// <param name="NeighborhoodId">The identifier of the ranked neighborhood.</param>
/// <param name="NeighborhoodName">The ranked neighborhood's display name, or <see langword="null"/> when native wrote the absent-string marker.</param>
/// <param name="Badge">The ranked neighborhood's emblem.</param>
/// <param name="Value">The var-int that ends the entry; native decodes it and the rankings screen never reads it.</param>
public sealed record DerbyRankingEntry(int Rank, int Score, int PreviousRank, LongId NeighborhoodId, string? NeighborhoodName, NeighborhoodBadge Badge, int Value) : ICodecProvider<DerbyRankingEntry>
{
    /// <inheritdoc />
    public static ICodec<DerbyRankingEntry> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.Rank,
        Codecs.VarInt,
        static value => value.Score,
        Codecs.VarInt,
        static value => value.PreviousRank,
        Codecs.LongId,
        static value => value.NeighborhoodId,
        Codecs.OptionalUtf8String,
        static value => value.NeighborhoodName,
        NeighborhoodBadge.Codec,
        static value => value.Badge,
        Codecs.VarInt,
        static value => value.Value,
        static (rank, score, previousRank, neighborhoodId, neighborhoodName, badge, @value) => new DerbyRankingEntry(rank,
            score,
            previousRank,
            neighborhoodId,
            neighborhoodName,
            badge,
            value));

    /// <summary>Omits neighborhood details from diagnostic text.</summary>
    /// <returns>The type name <c>DerbyRankingEntry</c> alone, so the neighborhood name and identifier never reach logs.</returns>
    public override string ToString()
    {
        return nameof(DerbyRankingEntry);
    }
}
