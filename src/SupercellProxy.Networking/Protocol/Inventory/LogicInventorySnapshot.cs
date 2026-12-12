using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;
using SupercellProxy.Networking.Protocol.Inventory.Helpers;
using SupercellProxy.Networking.Protocol.Timing;

namespace SupercellProxy.Networking.Protocol.Inventory;

/// <summary>
/// The avatar inventory's own saved values (native save key <c>LogicInventory</c>, save 0x10042f620, load 0x10043025c): cancellation
/// counters and cooldowns, the pending level rewards, mussel opening progress and notification marks. Keys this record does not type are kept.
/// </summary>
public sealed record LogicInventorySnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets when the player last dismissed the inactive-neighbourhood notice, in seconds of level time.</summary>
    /// <value>A level time; native saves it only once set and treats a missing key as the moment the farm loads.</value>
    [JsonPropertyName("neighborhoodInactiveDismissedTimestamp")]
    public long? NeighborhoodInactiveDismissedTimestamp { get; init; }

    /// <summary>Gets or sets whether the edit-mode introduction has been shown.</summary>
    /// <value><see langword="true"/> if the player has seen the edit-mode introduction (saved as <c>eraseModeTutorialShown</c>, set by command 613); otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("eraseModeTutorialShown")]
    public bool EditModeIntroductionShown { get; init; }

    /// <summary>Gets or sets how many queued productions the player cancelled since the cancellation cooldown last ran out.</summary>
    /// <value>The count saved under <c>cancelQueuedProductionCount</c>; it picks the diamond price tier of the next cancellation.</value>
    [JsonPropertyName("cancelQueuedProductionCount")]
    public int QueuedProductionCancellationCount { get; init; }

    /// <summary>Gets or sets the countdown before the next queued-production cancellation returns to the first price tier.</summary>
    /// <value>The timer saved under <c>cancelQueuedProductionCostCooldown</c>; <see langword="null"/> when the save has none.</value>
    [JsonPropertyName("cancelQueuedProductionCostCooldown")]
    public TimerSnapshot? QueuedProductionCancellationCooldown { get; init; }

    /// <summary>Gets or sets the lowest level whose level-up rewards the player has not claimed yet.</summary>
    /// <value>The level saved under <c>minPendXpLvlRwd</c>; -1 or <see langword="null"/> when nothing is pending.</value>
    [JsonPropertyName("minPendXpLvlRwd")]
    public int? PendingLevelRewardFirstLevel { get; init; }

    /// <summary>Gets or sets the highest level whose level-up rewards the player has not claimed yet.</summary>
    /// <value>The level saved under <c>maxPendXpLvlRwd</c>; -1 or <see langword="null"/> when nothing is pending.</value>
    [JsonPropertyName("maxPendXpLvlRwd")]
    public int? PendingLevelRewardLastLevel { get; init; }

    /// <summary>Gets or sets the countdown before the next cancellation returns to the first price tier.</summary>
    /// <value>The timer saved under <c>lastCancelRssSellCostCooldown</c>; <see langword="null"/> when the save has no such timer.</value>
    [JsonPropertyName("lastCancelRssSellCostCooldown")]
    public TimerSnapshot? CancellationCooldown { get; init; }

    /// <summary>Gets or sets the listings cancelled during the current cooldown window.</summary>
    /// <value>The count saved under <c>cancelRssSellCount</c>; 0 when the key is missing.</value>
    [JsonPropertyName("cancelRssSellCount")]
    public int CancellationCount { get; init; }

    /// <summary>Gets or sets the inventory's mussel opening count.</summary>
    /// <value>The number of mussels opened so far, at most 2 in saves; 0 for a farm that has never opened one or a save without the field.</value>
    public int OpenedMusselCount { get; init; }

    /// <summary>Gets or sets whether the achievements popup was opened since the last achievement completed (release 1.74.99).</summary>
    /// <value>
    /// <see langword="true"/> if the save holds <c>achievementsNotificationSeen</c> set, which hides the house's achievements notification until
    /// the next achievement completes; otherwise, <see langword="false"/>.
    /// </value>
    [JsonPropertyName("achievementsNotificationSeen")]
    public bool AchievementsNotificationSeen { get; init; }

    /// <summary>Gets or sets the goods each hired helper keeps in its own storage.</summary>
    /// <value>One entry per helper inventory, keyed by its index, saved as <c>Helpers</c>; <see langword="null"/> when the save has none.</value>
    [JsonPropertyName("Helpers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<int, HelperInventorySnapshot>? Helpers { get; init; }

    /// <summary>Gets or sets the town hall's saved settings.</summary>
    /// <value>Each setting's name with its value, saved as <c>TownhallSettings</c>; empty when nothing has been set.</value>
    [JsonPropertyName("TownhallSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, int>? TownHallSettings { get; init; }

    /// <summary>Gets or sets the farm's score.</summary>
    /// <value>The score saved as <c>FarmScore</c>; <see langword="null"/> when the save has none.</value>
    [JsonPropertyName("FarmScore")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FarmScore { get; init; }

    /// <summary>Gets or sets all the coins the farm has ever received.</summary>
    /// <value>A running total saved as <c>TotalCashReceived</c>; <see langword="null"/> when the save has none.</value>
    [JsonPropertyName("TotalCashReceived")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TotalCashReceived { get; init; }

    /// <summary>Gets or sets all the experience the farm has ever received.</summary>
    /// <value>A running total saved as <c>TotalExpPointsReceived</c>; <see langword="null"/> when the save has none.</value>
    [JsonPropertyName("TotalExpPointsReceived")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TotalExperienceReceived { get; init; }

    /// <summary>Gets or sets all the daily task patches the farm has ever received.</summary>
    /// <value>A running total saved as <c>TotalDailyTasksPatchesReceived</c>; <see langword="null"/> when the save has none.</value>
    [JsonPropertyName("TotalDailyTasksPatchesReceived")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? TotalDailyTaskPatchesReceived { get; init; }

    /// <summary>Gets or sets the items a developer granted that wait for their release.</summary>
    /// <value>Item data ids, saved as <c>devPendingReleaseItems</c>; native drops repeats and ids that resolve to no item.</value>
    [JsonPropertyName("devPendingReleaseItems")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? DeveloperPendingReleaseItems { get; init; }

    /// <summary>Gets or sets the shop items the player has not looked at since they appeared.</summary>
    /// <value>Shop item data ids, saved as <c>newShopItems</c>; native keeps at most its configured number of them.</value>
    [JsonPropertyName("newShopItems")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? NewShopItems { get; init; }

    /// <summary>Gets or sets how many items the player has completed instantly.</summary>
    /// <value>A count saved as <c>instantCompletedItemCounter</c>; <see langword="null"/> when the save has none.</value>
    [JsonPropertyName("instantCompletedItemCounter")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? InstantCompletedItemCount { get; init; }
}
