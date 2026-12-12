using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Directory;

/// <summary>One player in a neighbourhood comparison, with their neighbourhood and three compared numbers.</summary>
/// <param name="AvatarId">Account of the player.</param>
/// <param name="HomeId">Home of the player.</param>
/// <param name="NeighborhoodId">Neighbourhood the player belongs to.</param>
/// <param name="Name">Name shown for the entry.</param>
/// <param name="Badge">Emblem of the player's neighbourhood.</param>
/// <param name="EntryId">Server id of the entry; the client never reads it.</param>
/// <param name="Rank">First compared number (stored second); the client never reads it.</param>
/// <param name="PreviousRank">Second compared number; the client never reads it.</param>
/// <param name="Score">Third compared number, stored first in the entry like a ranking score; the client never reads it.</param>
public sealed record NeighborhoodComparisonEntry(LongId? AvatarId,
    LongId? HomeId,
    LongId? NeighborhoodId,
    string? Name,
    NeighborhoodBadge? Badge,
    LongId EntryId,
    int Rank,
    int PreviousRank,
    int Score) : ICodecProvider<NeighborhoodComparisonEntry>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodComparisonEntry> Codec { get; } = Codecs.Composite(Codecs.OptionalLongId,
        static value => value.AvatarId,
        Codecs.OptionalLongId,
        static value => value.HomeId,
        Codecs.OptionalLongId,
        static value => value.NeighborhoodId,
        Codecs.OptionalUtf8String,
        static value => value.Name,
        Codecs.Optional(NeighborhoodBadge.Codec),
        static value => value.Badge,
        Codecs.LongId,
        static value => value.EntryId,
        Codecs.VarInt,
        static value => value.Rank,
        Codecs.VarInt,
        static value => value.PreviousRank,
        Codecs.VarInt,
        static value => value.Score,
        static (avatarId, homeId, neighborhoodId, name, badge, entryId, rank, previousRank, score) => new NeighborhoodComparisonEntry(avatarId,
            homeId,
            neighborhoodId,
            name,
            badge,
            entryId,
            rank,
            previousRank,
            score));
}
