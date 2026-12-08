using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>One County Fair day's rewards and ticket thresholds (native day entry, load 0x1005fdf60).</summary>
public sealed record CountyFairDaySnapshot
{
    /// <summary>Gets or sets the day's rewards, in ribbon threshold order.</summary>
    /// <value>The <c>rewards</c> list.</value>
    [JsonPropertyName("rewards")]
    public ImmutableArray<CountyFairDayRewardSnapshot> Rewards { get; init; } = [];

    /// <summary>Gets or sets the day's lucky bonus ticket thresholds.</summary>
    /// <value>The <c>luckyBonusTickets</c> list.</value>
    [JsonPropertyName("luckyBonusTickets")]
    public ImmutableArray<CountyFairTicketMarkerSnapshot> LuckyBonusTickets { get; init; } = [];

    /// <summary>Gets or sets how many lucky bonus tickets the day gave.</summary>
    /// <value>The <c>luckyBonusTicketsReceived</c> count.</value>
    [JsonPropertyName("luckyBonusTicketsReceived")]
    public int LuckyBonusTicketsReceived { get; init; }
}
