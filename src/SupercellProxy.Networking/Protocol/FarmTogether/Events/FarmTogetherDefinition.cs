using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Events;

/// <summary>A Farm Together event's definition, from a live event of type 62 (native parser 0x1005c6cfc).</summary>
public sealed record FarmTogetherDefinition
{
    /// <summary>The live event type of a Farm Together event.</summary>
    public const int EventType = 62;

    /// <summary>
    /// The event board kind native turns a Farm Together event into (board entry +0x28, saved as the entry's <c>type</c>), which native's
    /// Farm Together commands check.
    /// </summary>
    public const int BoardKind = 52;

    /// <summary>Gets or sets the emotes players can send during the event.</summary>
    /// <value>The <c>availableEmotes</c> emote names; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("availableEmotes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<string>? AvailableEmotes { get; init; }

    /// <summary>Gets or sets the baskets a day's donations are picked from.</summary>
    /// <value>The <c>baskets</c>; empty by default.</value>
    [JsonPropertyName("baskets")]
    public ImmutableArray<FarmTogetherBasketDefinition> Baskets { get; init; } = [];

    /// <summary>Gets or sets the experience one donation gives.</summary>
    /// <value>The <c>donationXP</c> amounts, indexed by the milestone the player is working toward; empty by default.</value>
    [JsonPropertyName("donationXP")]
    public ImmutableArray<int> DonationExperience { get; init; } = [];

    /// <summary>Gets or sets the daily donation counts past which each donation gives one more point.</summary>
    /// <value>The <c>multiplierThresholds</c>; empty by default.</value>
    [JsonPropertyName("multiplierThresholds")]
    public ImmutableArray<int> MultiplierThresholds { get; init; } = [];

    /// <summary>Gets or sets the milestones.</summary>
    /// <value>The <c>rewards</c>, whose points add to the ones before them; empty by default.</value>
    [JsonPropertyName("rewards")]
    public ImmutableArray<FarmTogetherMilestoneDefinition> Rewards { get; init; } = [];
}
