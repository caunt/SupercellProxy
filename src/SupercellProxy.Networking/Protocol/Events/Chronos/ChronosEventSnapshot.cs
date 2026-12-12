using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.CountyFair;
using SupercellProxy.Networking.Protocol.FarmTogether;

using SupercellProxy.Networking.Protocol.Events.Tasks;

using SupercellProxy.Networking.Protocol.Events.Chronos.Leaderboards;

namespace SupercellProxy.Networking.Protocol.Events.Chronos;

/// <summary>
/// Represents decoded <c language="csharp">ChronosEventSnapshot</c> home data.
/// </summary>
public sealed record ChronosEventSnapshot
{
    /// <summary>
    /// Gets or sets the task progress when this is a birthday event; <see langword="null"/> for other event kinds.
    /// </summary>
    /// <value>The saved task list and per-task progress of the event's task board.</value>
    [JsonPropertyName("birthdayTasks")]
    public TaskEventSnapshot? BirthdayTasks { get; init; }

    /// <summary>Gets or sets the bonus count native keeps beside a global event's points.</summary>
    /// <value>The saved <c>bonusCount</c> (native board entry +0x24); 0 by default.</value>
    [JsonPropertyName("bonusCount")]
    public int BonusCount { get; init; }

    /// <summary>Gets or sets the player's points in a global event.</summary>
    /// <value>The saved <c>counter</c> (native board entry +0x20), which the event's thresholds are measured against; 0 by default.</value>
    [JsonPropertyName("counter")]
    public int Counter { get; init; }

    /// <summary>Gets or sets the player's Farm Together state, saved only for a Farm Together event (type 52).</summary>
    /// <value>The team, points, basket and claims of the event; <see langword="null"/> for every other event type.</value>
    [JsonPropertyName("farmTogether")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FarmTogetherSnapshot? FarmTogether { get; init; }

    /// <summary>Gets or sets whether home-farm completion has already run for the event.</summary>
    /// <value><see langword="true"/> if the client already ran the event's end handling on the player's own farm (saved as <c>finishedAtHomeFarm</c>); otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("finishedAtHomeFarm")]
    public bool CompletionProcessedAtHome { get; init; }

    /// <summary>Gets or sets the County Fair state associated with this event.</summary>
    /// <value>The fair's saved state, such as whether the player opened it, or <see langword="null"/> when the event has no County Fair.</value>
    [JsonPropertyName("countyFair")]
    public CountyFairSnapshot? CountyFair { get; init; }

    /// <summary>
    /// Gets or sets the Unix seconds when the event leaves the board.
    /// </summary>
    /// <value>The exclusive end of the event's run: the event counts as running while the server time is at least <see cref="StartTime"/> and below this value.</value>
    [JsonPropertyName("endTime")]
    public long EndTime { get; init; }

    /// <summary>Gets or sets the retained event id.</summary>
    /// <value>The id of the shop live event this board entry tracks (saved as <c>id</c>); commands and player data refer to the event by it.</value>
    [JsonPropertyName("id")]
    public int EventId { get; init; }

    /// <summary>Gets or sets whether the event's main UI has been opened.</summary>
    /// <value><see langword="true"/> if the player has opened the event's main screen; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("eventUIOpened")]
    public bool EventUserInterfaceOpened { get; init; }

    /// <summary>Gets or sets whether the Hay Day Wrapped rewards were given for this event.</summary>
    /// <value><see langword="true"/> if the board entry saved <c>hayDayWrappedRewardGiven</c>; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("hayDayWrappedRewardGiven")]
    public bool HayDayWrappedRewardGiven { get; init; }

    /// <summary>Gets or sets whether home-farm initialization has already completed for the event.</summary>
    /// <value><see langword="true"/> if the client already set the event up on the player's own farm (saved as <c>initDoneAtHomeFarm</c>); otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("initDoneAtHomeFarm")]
    public bool InitializationCompletedAtHome { get; init; }

    /// <summary>
    /// Gets or sets the display state of the event's leaderboard button, as native numbers it; 1 in captures.
    /// </summary>
    /// <value>0 once the notification is cleared, 1 when the event first gets a standing, and 2 after the standing drops; defaults to 1.</value>
    [JsonPropertyName("leaderboardButtonState")]
    public int LeaderboardButtonState { get; init; } = 1;

    /// <summary>
    /// Gets or sets the items the event's gift catalogue offers for its seasonal currency; empty for events without a catalogue.
    /// </summary>
    /// <value>The catalogue entries in their saved order; their positions are the gift indexes used by purchases and by <see cref="SeasonalGiftPurchaseCounts"/>.</value>
    [JsonPropertyName("seasonalCataloguePlayerGifts")]
    public ImmutableArray<SeasonalCatalogueGiftSnapshot> SeasonalCatalogueGifts { get; init; } = [];

    /// <summary>Gets or sets the event's retained seasonal-currency data id.</summary>
    /// <value>The global id of the seasonal currency row the event uses, or 0 when the event has none.</value>
    [JsonPropertyName("seasonalCurrency")]
    public int SeasonalCurrencyGlobalId { get; init; }

    /// <summary>
    /// Gets or sets how many times the player bought each catalogue item, indexed like the catalogue.
    /// </summary>
    /// <value>One purchase count per catalogue item; empty by default.</value>
    [JsonPropertyName("seasonalGiftPurchaseCounts")]
    public ImmutableArray<int> SeasonalGiftPurchaseCounts { get; init; } = [];

    /// <summary>Gets or sets whether this event has been marked seen.</summary>
    /// <value><see langword="true"/> if the event has been marked seen; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("seen")]
    public bool Seen { get; init; }

    /// <summary>Gets or sets whether the event-board viewing reward has been claimed.</summary>
    /// <value><see langword="true"/> if the player already received the cash (diamond) reward configured as <c>NewEventBoardEventSeenCashReward</c> for viewing the event on the board; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("seenInEventBoard")]
    public bool SeenInEventBoard { get; init; }

    /// <summary>Gets or sets whether the event's end animation was shown.</summary>
    /// <value><see langword="true"/> if the client played the end animation (saved as <c>eventEndAnimationShown</c>); otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("eventEndAnimationShown")]
    public bool EventEndAnimationShown { get; init; }

    /// <summary>Gets or sets whether the event's start has already been handled.</summary>
    /// <value><see langword="true"/> if the client has started the event (saved as <c>startCalled</c>); otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("startCalled")]
    public bool StartCalled { get; init; }

    /// <summary>
    /// Gets or sets the Unix seconds when the event begins.
    /// </summary>
    /// <value>The inclusive start of the event's run.</value>
    [JsonPropertyName("startTime")]
    public long StartTime { get; init; }

    /// <summary>
    /// Gets or sets the event's board category, which decides how the event behaves (for example 6 for a global event and 8 for a global
    /// fishing event).
    /// </summary>
    /// <value>The category native copies from the event's data when it saves the entry (board entry +0x28); not the live event's type.</value>
    [JsonPropertyName("type")]
    public int Type { get; init; }

    /// <summary>Gets or sets the rewards a global event pays at each of its thresholds, rolled when the event started.</summary>
    /// <value>One reward per threshold in threshold order (saved as <c>thresholdRewards</c>); empty for every other event.</value>
    [JsonPropertyName("thresholdRewards")]
    public ImmutableArray<EventThresholdRewardSnapshot> ThresholdRewards { get; init; } = [];

    /// <summary>Gets or sets the retained event variant id.</summary>
    /// <value>The variant of the live event the player was given; shop purchases and neighbourhood event commands carry it.</value>
    [JsonPropertyName("variantId")]
    public int VariantId { get; init; }

    /// <summary>Gets or sets the version of the event the state was saved for.</summary>
    /// <value>The version saved as <c>eventVersion</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("eventVersion")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EventVersion { get; init; }

    /// <summary>Gets or sets when the event appears on the board.</summary>
    /// <value>Seconds saved as <c>visibleStartTime</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("visibleStartTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? VisibleStartTime { get; init; }

    /// <summary>Gets or sets when the event leaves the board.</summary>
    /// <value>Seconds saved as <c>visibleEndTime</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("visibleEndTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? VisibleEndTime { get; init; }

    /// <summary>Gets or sets a value indicating whether the event-end notification has been shown.</summary>
    /// <value><see langword="true"/> once shown, saved as <c>eventEndNotificationShown</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("eventEndNotificationShown")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EventEndNotificationShown { get; init; }

    /// <summary>Gets or sets the title of the letter that carries the event's leftover reward.</summary>
    /// <value>The title saved as <c>rewardTitle</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("rewardTitle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RewardTitle { get; init; }

    /// <summary>Gets or sets the text of the letter that carries the event's leftover reward.</summary>
    /// <value>The text saved as <c>rewardText</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("rewardText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RewardText { get; init; }

    /// <summary>Gets or sets the seasonal object of the event.</summary>
    /// <value>The object's data id, saved as <c>seasonalObject</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("seasonalObject")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SeasonalObjectGlobalId { get; init; }

    /// <summary>Gets or sets the seasonal goods also turned into coins when the event ends.</summary>
    /// <value>Good data ids, saved as <c>additionalSeasonalGoodsToConvertAtEventEnd</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("additionalSeasonalGoodsToConvertAtEventEnd")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? AdditionalSeasonalGoodsToConvert { get; init; }

    /// <summary>Gets or sets how many coins one seasonal currency is worth when the event ends.</summary>
    /// <value>The value saved as <c>seasonalCurrencyGoldValue</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("seasonalCurrencyGoldValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SeasonalCurrencyCoinValue { get; init; }

    /// <summary>Gets or sets the event leaderboard the player is on.</summary>
    /// <value>The leaderboard id saved as <c>leaderboardId</c>; 0 when none, <see langword="null"/> when not saved.</value>
    [JsonPropertyName("leaderboardId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? LeaderboardId { get; init; }

    /// <summary>Gets or sets the lowest level that takes part in the leaderboard.</summary>
    /// <value>The level saved as <c>leaderboardLvlMin</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("leaderboardLvlMin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LeaderboardLowestLevel { get; init; }

    /// <summary>Gets or sets the player's last known leaderboard rank.</summary>
    /// <value>The rank saved as <c>latestKnownLeaderboardRank</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("latestKnownLeaderboardRank")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LatestKnownLeaderboardRank { get; init; }

    /// <summary>Gets or sets a value indicating whether the leaderboard rank is final.</summary>
    /// <value><see langword="true"/> once final, saved as <c>leaderboardRankIsFinal</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("leaderboardRankIsFinal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? LeaderboardRankIsFinal { get; init; }

    /// <summary>Gets or sets the leaderboard tiers whose rewards the player has claimed.</summary>
    /// <value>Tier numbers saved as <c>claimedLeaderboardRewards</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("claimedLeaderboardRewards")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? ClaimedLeaderboardRewards { get; init; }

    /// <summary>Gets or sets the rewards of each leaderboard tier.</summary>
    /// <value>One entry per tier, saved as <c>leaderboardTierRewards</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("leaderboardTierRewards")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<EventLeaderboardTierRewardSnapshot>? LeaderboardTierRewards { get; init; }

    /// <summary>Gets or sets the leaderboard ranks known before the latest update.</summary>
    /// <value>Ranks saved as <c>prevKnownLeaderboardRanks</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("prevKnownLeaderboardRanks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<long>? PreviousKnownLeaderboardRanks { get; init; }

    /// <summary>Gets or sets the leaderboard ranks known after the latest update.</summary>
    /// <value>Ranks saved as <c>latestKnownLeaderboardRanks</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("latestKnownLeaderboardRanks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<long>? LatestKnownLeaderboardRanks { get; init; }

    /// <summary>Gets or sets the list native saves as <c>revardi</c>.</summary>
    /// <value>Numbers saved as <c>revardi</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("revardi")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? Revardi { get; init; }
}
