using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Boosters.FreshBeats;

/// <summary>How often the player has replayed the fresh beat of one kind.</summary>
public sealed record BeatReplaySnapshot
{
    /// <summary>Gets or sets the last beat played.</summary>
    /// <value>The beat saved as <c>LastBeat</c>.</value>
    [JsonPropertyName("LastBeat")]
    public int LastBeat { get; init; }

    /// <summary>Gets or sets when the last beat played.</summary>
    /// <value>Seconds saved as <c>LastTime</c>.</value>
    [JsonPropertyName("LastTime")]
    public int LastTime { get; init; }

    /// <summary>Gets or sets how many times the beat was replayed.</summary>
    /// <value>The count saved as <c>ReplayCount</c>.</value>
    [JsonPropertyName("ReplayCount")]
    public int ReplayCount { get; init; }

    /// <summary>Gets or sets a value indicating whether the player has seen the replay.</summary>
    /// <value><see langword="true"/> once seen, saved as <c>Seen</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Seen")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Seen { get; init; }
}
