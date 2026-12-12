using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Chronos.Leaderboards;

/// <summary>The rewards one leaderboard tier of a live event pays.</summary>
public sealed record EventLeaderboardTierRewardSnapshot
{
    /// <summary>Gets or sets the tier's rewards.</summary>
    /// <value>One entry per reward, saved as <c>rewards</c>; empty when the tier pays nothing.</value>
    [JsonPropertyName("rewards")]
    public ImmutableArray<EventRewardAmountSnapshot> Rewards { get; init; } = [];
}
