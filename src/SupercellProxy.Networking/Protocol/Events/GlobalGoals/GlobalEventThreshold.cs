using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.GlobalGoals;

/// <summary>Contains one of a global event's point thresholds and the reward pool rolled for it.</summary>
public sealed record GlobalEventThreshold
{
    /// <summary>Gets or sets the points the player needs to reach the threshold.</summary>
    /// <value>The goal read from <c>goal</c>; 0 by default.</value>
    [JsonPropertyName("goal")]
    public int Goal { get; init; }

    /// <summary>Gets or sets whether the threshold is shown before it is reached.</summary>
    /// <value><see langword="true"/> if the document's <c>always_visible</c> shows the threshold and its reward before the player reaches it; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("always_visible")]
    public bool AlwaysVisible { get; init; }

    /// <summary>Gets or sets the threshold's reward pool.</summary>
    /// <value>The entries read from <c>custom_rewards</c> in document order; empty when the threshold names a reward set instead.</value>
    [JsonPropertyName("custom_rewards")]
    public ImmutableArray<GlobalEventRewardDefinition> CustomRewards { get; init; } = [];

    /// <summary>Gets or sets the calendar reward set the threshold draws from when it has no custom rewards.</summary>
    /// <value>The row name in <c>calendar_event_rewards.csv</c> read from <c>reward_set</c>; <see langword="null"/> when unset.</value>
    [JsonPropertyName("reward_set")]
    public string? RewardSet { get; init; }
}
