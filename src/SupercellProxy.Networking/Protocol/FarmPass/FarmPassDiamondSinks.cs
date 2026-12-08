using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass;

/// <summary>Diamond options of a Farm Pass season: extra weekly goals the player can unlock with diamonds, and skipping a daily task's cooldown.</summary>
public sealed record FarmPassDiamondSinks
{
    /// <summary>Gets or sets how long a thrown-away daily task waits before it is replaced, in minutes; 0 when tasks cannot be thrown away.</summary>
    /// <value>A minute count read from <c>dailyTaskTrashCooldownMinutes</c>.</value>
    [JsonPropertyName("dailyTaskTrashCooldownMinutes")]
    public int DailyTaskTrashCooldownMinutes { get; init; }

    /// <summary>Gets or sets the diamonds needed to unlock a level; 0 when the season offers no unlock.</summary>
    /// <value>A diamond price read from <c>levelUnlockDiamondCost</c>.</value>
    [JsonPropertyName("levelUnlockDiamondCost")]
    public int LevelUnlockCost { get; init; }

    /// <summary>Gets or sets the diamonds needed to skip a thrown-away daily task's cooldown; 0 when the season offers no skip.</summary>
    /// <value>A diamond price read from <c>dailyTaskCooldownDiamondCost</c>.</value>
    [JsonPropertyName("dailyTaskCooldownDiamondCost")]
    public int DailyTaskCooldownCost { get; init; }

    /// <summary>Gets or sets the diamonds needed to unlock the extra weekly goals; 0 when the season offers none.</summary>
    /// <value>A diamond price read from <c>seasonGoalUnlockDiamondCost</c>.</value>
    [JsonPropertyName("seasonGoalUnlockDiamondCost")]
    public int GoalUnlockCost { get; init; }

    /// <summary>Gets or sets how many extra weekly tasks the season adds when the unlock costs diamonds.</summary>
    /// <value>A task count per weekly group, read from <c>seasonWeeklyDiamondGoalCount</c>.</value>
    [JsonPropertyName("seasonWeeklyDiamondGoalCount")]
    public int WeeklyGoalCount { get; init; }
}
