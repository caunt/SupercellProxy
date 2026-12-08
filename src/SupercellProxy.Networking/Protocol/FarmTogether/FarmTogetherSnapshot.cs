using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.FarmTogether;

/// <summary>
/// The player's state in a Farm Together event (live event type 52), saved under <c>farmTogether</c> in the event's own entry of the event
/// board (native save 0x1005c77ec, load 0x1005c7cc4).
/// </summary>
public sealed record FarmTogetherSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the personal points the team has already counted.</summary>
    /// <value>Points of <see cref="Points"/> that the last team update included in <see cref="PartyPoints"/>.</value>
    [JsonPropertyName("AcknowledgedPersonalPoints")]
    public int AcknowledgedPersonalPoints { get; init; }

    /// <summary>Gets or sets today's donation basket.</summary>
    /// <value>The id of a basket in the event definition; empty until the day's basket is picked.</value>
    [JsonPropertyName("BasketId")]
    public string? BasketId { get; init; }

    /// <summary>Gets or sets the team's basket seed.</summary>
    /// <value>The seed the team shares for picking each day's basket; a player without a team seeds the pick with the account id instead.</value>
    [JsonPropertyName("BasketSeed")]
    public long BasketSeed { get; init; }

    /// <summary>Gets or sets the milestone rewards the player has claimed.</summary>
    /// <value>One entry per milestone index, each the claimed reward's data and amount; an entry without an amount is unclaimed.</value>
    [JsonPropertyName("ClaimedRewards")]
    public ImmutableArray<JsonElement> ClaimedRewards { get; init; } = [];

    /// <summary>Gets or sets the game day the donation counters belong to.</summary>
    /// <value>The game-day start divided by 86400; -1 before the first day was rolled.</value>
    [JsonPropertyName("CurrentDayIndex")]
    public int CurrentDayIndex { get; init; } = -1;

    /// <summary>Gets or sets the products donated toward the current milestone.</summary>
    /// <value>Up to 9 product data global ids, cleared whenever a milestone is reached.</value>
    [JsonPropertyName("DonatedProducts")]
    public ImmutableArray<int> DonatedProducts { get; init; } = [];

    /// <summary>Gets or sets how many products the player donated today.</summary>
    /// <value>A count that resets with each new game day and raises the points a donation gives past each multiplier threshold.</value>
    [JsonPropertyName("DonatedToday")]
    public int DonatedToday { get; init; }

    /// <summary>Gets or sets the team's points as last reported by the server.</summary>
    /// <value>The party total, which counts toward milestones together with the player's own unacknowledged points.</value>
    [JsonPropertyName("PartyPoints")]
    public int PartyPoints { get; init; }

    /// <summary>Gets or sets the player's own points.</summary>
    /// <value>The points the player's donations earned.</value>
    [JsonPropertyName("Points")]
    public int Points { get; init; }

    /// <summary>Gets or sets the senders whose emotes the player has seen.</summary>
    /// <value>Account ids, parallel to <see cref="ShownEmoteTimestamps"/>.</value>
    [JsonPropertyName("ShownEmoteSenderIds")]
    public ImmutableArray<long> ShownEmoteSenderIds { get; init; } = [];

    /// <summary>Gets or sets when each sender's last seen emote was sent.</summary>
    /// <value>One timestamp per entry of <see cref="ShownEmoteSenderIds"/>; command 1088 keeps the newest per sender.</value>
    [JsonPropertyName("ShownEmoteTimestamps")]
    public ImmutableArray<long> ShownEmoteTimestamps { get; init; } = [];

    /// <summary>Gets or sets the player's team.</summary>
    /// <value>The team id; 0 while the player plays alone.</value>
    [JsonPropertyName("TeamId")]
    public long TeamId { get; init; }
}
