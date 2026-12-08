using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Surveys;

/// <summary>A survey's settings: the reward completing it pays.</summary>
public sealed record SurveyGameEvent
{
    /// <summary>Gets or sets the name of the data row the survey pays.</summary>
    /// <value>A reward row name read from <c>reward</c>; <see langword="null"/> when the survey pays nothing.</value>
    [JsonPropertyName("reward")]
    public string? Reward { get; init; }

    /// <summary>Gets or sets how much of the reward the survey pays.</summary>
    /// <value>An amount read from <c>rewardAmount</c>.</value>
    [JsonPropertyName("rewardAmount")]
    public int RewardAmount { get; init; }
}
