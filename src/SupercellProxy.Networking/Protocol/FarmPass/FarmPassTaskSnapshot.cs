using System.Text.Json.Serialization;
namespace SupercellProxy.Networking.Protocol.FarmPass;

/// <summary>One daily or weekly Farm Pass task and the player's progress on it.</summary>
public sealed record FarmPassTaskSnapshot
{
    /// <summary>Gets or sets whether the progress reached the task's goal.</summary>
    /// <value><see langword="true"/> if <see cref="Progress"/> reached the task's <c>Amount</c>; otherwise, <see langword="false"/>.</value>
    public bool Complete { get; init; }

    /// <summary>Gets or sets the player level when the task was picked.</summary>
    /// <value>The player's experience level at the moment the task was drawn.</value>
    public int PlayerLevelAtTaskStart { get; init; }

    /// <summary>Gets or sets how much of the task's goal is done.</summary>
    /// <value>A count in the task's own unit (goods, actions and so on), starting at 0; it may pass the goal.</value>
    public int Progress { get; init; }

    /// <summary>Gets or sets whether the player has seen the task.</summary>
    /// <value><see langword="true"/> if the client has shown the task to the player; otherwise, <see langword="false"/>.</value>
    public bool Seen { get; init; }

    /// <summary>Gets or sets the global id of the task's table entry.</summary>
    /// <value>A Farm Pass task row whose <c>TaskType</c>, <c>Good</c>, <c>Amount</c> and <c>FarmPoints</c> columns define what counts, the goal and the reward.</value>
    [JsonPropertyName("TaskDataId")]
    public int TaskDataId { get; init; }

    /// <summary>
    /// Gets or sets the task's state: 0 an open task, 1 a thrown-away daily task waiting for its replacement, 2 an extra weekly goal still locked
    /// behind diamonds, 3 such a goal once unlocked.
    /// </summary>
    /// <value>The saved state code.</value>
    public int TaskState { get; init; }

    /// <summary>Gets or sets when a thrown-away daily task may be replaced, in Unix seconds; 0 once the wait was skipped.</summary>
    /// <value>A Unix time that only state 1 uses.</value>
    public int TaskTimestamp { get; init; }

    /// <summary>Gets or sets the Farm Points the task pays instead of its row's; native leaves it unset for ordinary tasks.</summary>
    /// <value>A Farm Point count, or 0 when the row's FarmPoints apply.</value>
    public int PointsOverride { get; init; }
}
