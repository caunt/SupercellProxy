using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.DailyTasks;

/// <summary>The daily-task streak: this and last period's tasks, the streak count and its boxes.</summary>
public sealed record DailyTaskManagerSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets today's streak tasks.</summary>
    /// <value>Tasks saved as <c>StreakDailyTasks</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakDailyTasks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<DailyTaskStreakTaskSnapshot>? DailyTasks { get; init; }

    /// <summary>Gets or sets this week's streak tasks.</summary>
    /// <value>Tasks saved as <c>StreakWeeklyTasks</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakWeeklyTasks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<DailyTaskStreakTaskSnapshot>? WeeklyTasks { get; init; }

    /// <summary>Gets or sets yesterday's streak tasks.</summary>
    /// <value>Tasks saved as <c>StreakPastDailyTasks</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakPastDailyTasks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<DailyTaskStreakTaskSnapshot>? PastDailyTasks { get; init; }

    /// <summary>Gets or sets last week's streak tasks.</summary>
    /// <value>Tasks saved as <c>StreakPastWeeklyTasks</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakPastWeeklyTasks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<DailyTaskStreakTaskSnapshot>? PastWeeklyTasks { get; init; }

    /// <summary>Gets or sets the week the weekly tasks belong to.</summary>
    /// <value>A week number saved as <c>StreakLastWeekNumber</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakLastWeekNumber")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LastWeekNumber { get; init; }

    /// <summary>Gets or sets the length of the streak.</summary>
    /// <value>Days saved as <c>StreakCount</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? StreakCount { get; init; }

    /// <summary>Gets or sets how many days the streak has missed.</summary>
    /// <value>Days saved as <c>StreakDaysMissed</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakDaysMissed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DaysMissed { get; init; }

    /// <summary>Gets or sets how each day of the week went.</summary>
    /// <value>Seven entries saved as <c>StreakWeekDayInfo</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakWeekDayInfo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? WeekDays { get; init; }

    /// <summary>Gets or sets the hour the streak tasks expire.</summary>
    /// <value>An hour index saved as <c>StreakExpireHourIndex</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakExpireHourIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ExpireHourIndex { get; init; }

    /// <summary>Gets or sets a value indicating whether the player has seen the streak.</summary>
    /// <value><see langword="true"/> once seen, saved as <c>StreakSeen</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakSeen")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Seen { get; init; }

    /// <summary>Gets or sets a value indicating whether the player has ever seen the streak.</summary>
    /// <value><see langword="true"/> once seen, saved as <c>StreakHasEverSeen</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakHasEverSeen")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HasEverSeen { get; init; }

    /// <summary>Gets or sets the yarn points the player has already seen counted.</summary>
    /// <value>Points saved as <c>StreakYarnPointsSeen</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakYarnPointsSeen")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? YarnPointsSeen { get; init; }

    /// <summary>Gets or sets how many streak boxes the player has opened.</summary>
    /// <value>The count saved as <c>StreakBoxesOpened</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakBoxesOpened")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? BoxesOpened { get; init; }

    /// <summary>Gets or sets the badge count shown on the daily-task button.</summary>
    /// <value>The count saved as <c>StreakDailyNotifyBadge</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakDailyNotifyBadge")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DailyNotifyBadge { get; init; }

    /// <summary>Gets or sets the month the streak boxes belong to.</summary>
    /// <value>The month saved as <c>StreakLastMonth</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakLastMonth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LastMonth { get; init; }

    /// <summary>Gets or sets how many streak boxes wait to be opened.</summary>
    /// <value>The count saved as <c>StreakUnclaimedBoxes</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakUnclaimedBoxes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? UnclaimedBoxes { get; init; }

    /// <summary>Gets or sets how many big streak boxes wait to be opened.</summary>
    /// <value>The count saved as <c>StreakUnclaimedBigBoxes</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakUnclaimedBigBoxes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? UnclaimedBigBoxes { get; init; }

    /// <summary>Gets or sets the developer time shift of the streak.</summary>
    /// <value>Seconds saved as <c>StreakDebugSeconds</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakDebugSeconds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? DebugSeconds { get; init; }

    /// <summary>Gets or sets how many patches have mended the streak.</summary>
    /// <value>The count saved as <c>StreakPatchesUsed</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakPatchesUsed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PatchesUsed { get; init; }

    /// <summary>Gets or sets a value indicating whether the player has opened the patch wallet.</summary>
    /// <value><see langword="true"/> once opened, saved as <c>StreakPatchWalletOpened</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakPatchWalletOpened")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? PatchWalletOpened { get; init; }

    /// <summary>Gets or sets the day the streak last counted.</summary>
    /// <value>A day index saved as <c>StreakLastDayIndex</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakLastDayIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LastDayIndex { get; init; }

    /// <summary>Gets or sets a value indicating whether the player has seen the month change.</summary>
    /// <value><see langword="true"/> once seen, saved as <c>StreakSeenMonthChange</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StreakSeenMonthChange")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SeenMonthChange { get; init; }
}
