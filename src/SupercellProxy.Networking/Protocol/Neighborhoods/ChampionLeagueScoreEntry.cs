using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods;

/// <summary>One past champion-league derby result of the neighbourhood, with the parts the score breakdown shows.</summary>
/// <param name="SeasonId">Derby season, given as its start time in Unix seconds.</param>
/// <param name="TaskPoints">Points the neighbourhood earned from tasks.</param>
/// <param name="TrashCount">Tasks trashed in that derby.</param>
/// <param name="LeagueType">Derby league the neighbourhood played in.</param>
/// <param name="NeighborhoodSize">Neighbourhood size bracket used for the size bonus; 0 for a chill derby.</param>
/// <param name="SizeBonus">Bonus points for the neighbourhood's size.</param>
/// <param name="RankBonus">Bonus points for the final rank.</param>
/// <param name="MaximumTasksPerPlayer">Task limit per member in that derby.</param>
/// <param name="IsChillDerby">Whether that derby was a chill (relaxed) derby.</param>
public sealed record ChampionLeagueScoreEntry(int SeasonId,
    int TaskPoints,
    int TrashCount,
    int LeagueType,
    int NeighborhoodSize,
    int SizeBonus,
    int RankBonus,
    int MaximumTasksPerPlayer,
    bool IsChillDerby) : ICodecProvider<ChampionLeagueScoreEntry>
{
    /// <inheritdoc />
    public static ICodec<ChampionLeagueScoreEntry> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static entry => entry.SeasonId,
        Codecs.VarInt,
        static entry => entry.TaskPoints,
        Codecs.VarInt,
        static entry => entry.TrashCount,
        Codecs.VarInt,
        static entry => entry.LeagueType,
        Codecs.VarInt,
        static entry => entry.NeighborhoodSize,
        Codecs.VarInt,
        static entry => entry.SizeBonus,
        Codecs.VarInt,
        static entry => entry.RankBonus,
        Codecs.VarInt,
        static entry => entry.MaximumTasksPerPlayer,
        Codecs.Boolean,
        static entry => entry.IsChillDerby,
        static (seasonId, taskPoints, trashCount, leagueType, neighborhoodSize, sizeBonus, rankBonus, maximumTasksPerPlayer, isChillDerby) => new ChampionLeagueScoreEntry(seasonId,
            taskPoints,
            trashCount,
            leagueType,
            neighborhoodSize,
            sizeBonus,
            rankBonus,
            maximumTasksPerPlayer,
            isChillDerby));
}
