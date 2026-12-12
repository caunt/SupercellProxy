using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.Board;

namespace SupercellProxy.Networking.Protocol.Events.Chronos;

/// <summary>Contains the participation gates and leaderboard settings shared by Chronos event definitions.</summary>
public sealed record ChronosEventDefinition
{
    /// <summary>Gets or sets the configured player-level requirement.</summary>
    /// <value>The minimum experience level needed to take part, or <see langword="null"/> when the definition sets no requirement.</value>
    [JsonPropertyName("requirements")]
    public EventLevelRequirements? Requirements { get; init; }

    /// <summary>Gets or sets the event's leaderboard settings.</summary>
    /// <value>The <c>Leaderboard</c> object; <see langword="null"/> when the event has no leaderboard.</value>
    [JsonPropertyName("Leaderboard")]
    public EventLeaderboardSettings? Leaderboard { get; init; }

    /// <summary>Gets or sets how the event presents itself on the event board, its poster and its notifications.</summary>
    /// <value>The <c>UI</c> object; <see langword="null"/> when the event has no presentation of its own.</value>
    [JsonPropertyName("UI")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventUserInterfaceDefinition? Interface { get; init; }
}
