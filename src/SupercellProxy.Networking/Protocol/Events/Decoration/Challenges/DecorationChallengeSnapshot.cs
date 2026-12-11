using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Challenges;

/// <summary>A decoration event challenge, or one step of a challenge chain: the target to reach and the reward for reaching it.</summary>
public sealed record DecorationChallengeSnapshot
{
    /// <summary>Gets or sets what the challenge counts.</summary>
    /// <value>PlaceDecoration, RemoveObstacle, Submit, SendVote, ReceiveVote, PlaceFenceOrPath, PlaceNature or PlaceSanctuary, saved as
    /// <c>challengeType</c>; in a challenge table a row without it is the next step of the chain above.</value>
    [JsonPropertyName("challengeType")]
    public string? ChallengeType { get; init; }

    /// <summary>Gets or sets the one decoration the challenge counts.</summary>
    /// <value>A decoration, fence, ditch or modular decoration name, saved as <c>decoration</c>; <see langword="null"/> when any counts.</value>
    [JsonPropertyName("decoration")]
    public string? Decoration { get; init; }

    /// <summary>Gets or sets the decoration event currency the step pays.</summary>
    /// <value>The amount saved as <c>decoCurrencyReward</c>; 0 when omitted.</value>
    [JsonPropertyName("decoCurrencyReward")]
    public int DecoCurrencyReward { get; init; }

    /// <summary>Gets or sets the count that completes the challenge.</summary>
    /// <value>The target saved as <c>targetValue</c>.</value>
    [JsonPropertyName("targetValue")]
    public int TargetValue { get; init; }

    /// <summary>Gets or sets the experience the step pays, as a percentage of the experience scale fixed for the event.</summary>
    /// <value>A decimal number as text, such as "0.4", saved as <c>xpRewardPercentage</c>; <see langword="null"/> or empty for none.</value>
    [JsonPropertyName("xpRewardPercentage")]
    public string? XpRewardPercentage { get; init; }
}
