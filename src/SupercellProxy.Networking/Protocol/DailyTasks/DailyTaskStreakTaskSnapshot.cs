using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.DailyTasks;

/// <summary>One task of the daily-task streak and how far the player has got with it.</summary>
public sealed record DailyTaskStreakTaskSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets which daily task this entry tracks.</summary>
    /// <value>The data id of the task's row in the daily tasks table, saved as <c>TaskDataId</c>.</value>
    [JsonPropertyName("TaskDataId")]
    public int TaskGlobalId { get; init; }

    /// <summary>Gets or sets how far the player has got with the task.</summary>
    /// <value>The progress saved as <c>Progress</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Progress")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Progress { get; init; }

    /// <summary>Gets or sets a value indicating whether the task is complete.</summary>
    /// <value><see langword="true"/> once complete, saved as <c>Complete</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Complete")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Complete { get; init; }

    /// <summary>Gets or sets a value indicating whether the player has seen the task.</summary>
    /// <value><see langword="true"/> once seen, saved as <c>Seen</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Seen")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Seen { get; init; }
}
