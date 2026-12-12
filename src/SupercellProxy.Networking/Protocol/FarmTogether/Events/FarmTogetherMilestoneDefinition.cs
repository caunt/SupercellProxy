using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.ChainOffers;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Events;

/// <summary>One Farm Together milestone: the points it adds to the previous milestone's threshold and the reward it gives.</summary>
public sealed record FarmTogetherMilestoneDefinition
{
    /// <summary>Gets or sets the points this milestone adds.</summary>
    /// <value>The <c>points</c>; the threshold of the milestone is the sum up to and including it.</value>
    [JsonPropertyName("points")]
    public int Points { get; init; }

    /// <summary>Gets or sets what the player gets when the team reaches the milestone.</summary>
    /// <value>The <c>reward</c> group, a primary reward with fallbacks; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("reward")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ChainOfferRewardGroup? Reward { get; init; }
}
