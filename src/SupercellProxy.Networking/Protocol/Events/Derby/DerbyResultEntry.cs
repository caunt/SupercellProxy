using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby;

/// <summary>Preserves the eight ordered values and final flag in an end-of-derby result entry.</summary>
/// <param name="Rank">The neighbourhood's final place that week. The client does not read it.</param>
/// <param name="LeagueIndex">The league the week was played in. The client does not read it.</param>
/// <param name="ParticipantCount">How many members took part; the per-player values are divided by it, and the week counts 0 when it is 0.</param>
/// <param name="Points">The neighbourhood's derby points that week; shown per player as PointsPerPlayer.</param>
/// <param name="TrashedTaskPoints">Points lost to trashed tasks that week; shown per player as TrashedTasks and subtracted from the week total.</param>
/// <param name="SizeBonus">Bonus for the neighbourhood's size, added to the week total.</param>
/// <param name="RankingBonus">Bonus for the week's ranking, added to the week total.</param>
/// <param name="NextLeagueIndex">Last number of the entry. The client does not read it.</param>
/// <param name="IsExcluded">Whether the week is left out of the score breakdown and of the weekly points list.</param>
public sealed record DerbyResultEntry(int Rank,
    int LeagueIndex,
    int ParticipantCount,
    int Points,
    int TrashedTaskPoints,
    int SizeBonus,
    int RankingBonus,
    int NextLeagueIndex,
    bool IsExcluded) : ICodecProvider<DerbyResultEntry>
{
    /// <inheritdoc />
    public static ICodec<DerbyResultEntry> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.Rank,
        Codecs.VarInt,
        static value => value.LeagueIndex,
        Codecs.VarInt,
        static value => value.ParticipantCount,
        Codecs.VarInt,
        static value => value.Points,
        Codecs.VarInt,
        static value => value.TrashedTaskPoints,
        Codecs.VarInt,
        static value => value.SizeBonus,
        Codecs.VarInt,
        static value => value.RankingBonus,
        Codecs.VarInt,
        static value => value.NextLeagueIndex,
        Codecs.Boolean,
        static value => value.IsExcluded,
        static (rank, leagueIndex, participantCount, points, trashedTaskPoints, sizeBonus, rankingBonus, nextLeagueIndex, flag) => new DerbyResultEntry(rank,
            leagueIndex,
            participantCount,
            points,
            trashedTaskPoints,
            sizeBonus,
            rankingBonus,
            nextLeagueIndex,
            flag));
}
