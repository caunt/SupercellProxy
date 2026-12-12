using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.FarmPass.Rewards;

using SupercellProxy.Networking.Protocol.FarmPass.Seen;

using SupercellProxy.Networking.Protocol.Timing;

namespace SupercellProxy.Networking.Protocol.FarmPass;

/// <summary>Saved Farm Pass state of a home: its daily and weekly tasks, the joined season, and claimed perks.</summary>
public sealed record FarmPassSnapshot
{
    /// <summary>Gets or sets today's Farm Pass tasks.</summary>
    /// <value>The daily tasks of the current day, saved as <c>FarmPassDailyTasks</c>; empty by default.</value>
    [JsonPropertyName("FarmPassDailyTasks")]
    public ImmutableArray<FarmPassTaskSnapshot> DailyTasks { get; init; } = [];

    /// <summary>Gets or sets the id of the Farm Pass live event the manager runs; 0 when none was saved.</summary>
    /// <value>A Farm Pass live event id.</value>
    public int Event { get; init; }

    /// <summary>Gets or sets this season's weekly Farm Pass tasks, listed group after group.</summary>
    /// <value>Every weekly group since the event started, each holding its weekly tasks plus any extra diamond tasks.</value>
    [JsonPropertyName("FarmPassWeeklyTasks")]
    public ImmutableArray<FarmPassTaskSnapshot> WeeklyTasks { get; init; } = [];

    /// <summary>Gets or sets the hour index (hours since 1970) of the next daily task reset, as the daily reset timer saved it.</summary>
    /// <value>A UTC hour count whose hour of day should be the configured reset hour; 0 means no timer was saved.</value>
    public int NextExpireHourIndex { get; init; }

    /// <summary>Gets or sets yesterday's daily tasks.</summary>
    /// <value>The daily tasks that were current before the last reset; empty by default.</value>
    [JsonPropertyName("FarmPassDailyTasksExpired")]
    public ImmutableArray<FarmPassTaskSnapshot> ExpiredDailyTasks { get; init; } = [];

    /// <summary>Gets or sets the season the player joined; <see langword="null"/> before the first season.</summary>
    /// <value>The joined season's levels, points and purchases, saved as <c>FarmPassSeason</c>.</value>
    [JsonPropertyName("FarmPassSeason")]
    public FarmPassSeasonSnapshot? Season { get; init; }

    /// <summary>Gets or sets the id of the last live event whose season start the player has seen; 0 when none.</summary>
    /// <value>A Farm Pass live event id; -1 while a running event's season start is unseen.</value>
    public int SeenSeasonStart { get; init; }

    /// <summary>Gets or sets the daily tasks the player threw away today.</summary>
    /// <value>The discarded daily tasks since the last reset; empty by default.</value>
    [JsonPropertyName("FarmPassDailyTasksTrashed")]
    public ImmutableArray<FarmPassTaskSnapshot> TrashedDailyTasks { get; init; } = [];

    /// <summary>Gets or sets the chest of rewards the last season with a bought pass left unclaimed.</summary>
    /// <value>The chest saved as <c>Chest</c>, or <see langword="null"/> when there is none.</value>
    [JsonPropertyName("Chest")]
    public FarmPassLeftoverChestSnapshot? LeftoverChest { get; init; }

    /// <summary>Gets or sets the perks the player claimed from the pass, active or not.</summary>
    /// <value>One entry per claimed perk, saved as <c>FarmPassPerks_v1</c>; empty by default.</value>
    [JsonPropertyName("FarmPassPerks_v1")]
    public ImmutableArray<FarmPassPerkSnapshot> Perks { get; init; } = [];

    /// <summary>Gets or sets the subscription state the server last set.</summary>
    /// <value>0 none, 1 subscribed, 2 cancelled, 3 refunded, 4 pending; saved as <c>SubscriptionState</c> only when it is not 0.</value>
    public int SubscriptionState { get; init; }

    /// <summary>Gets or sets when the subscription state takes effect.</summary>
    /// <value>Unix seconds, saved as <c>SubscriptionStateEffectiveTime</c> with a state other than 0.</value>
    public int SubscriptionStateEffectiveTime { get; init; }

    /// <summary>Gets or sets when the last subscribed state began.</summary>
    /// <value>Unix seconds, saved as <c>SubscriptionActiveFromTime</c>; the effective time when the save omits it.</value>
    public int? SubscriptionActiveFromTime { get; init; }

    /// <summary>Gets or sets which pass tiers the subscription buys.</summary>
    /// <value>0 to 2 one pass tier, 3 every tier, 4 the second and third tier; -1 for none, saved as <c>SubscriptionProductType</c>.</value>
    public int SubscriptionProductType { get; init; } = -1;

    /// <summary>Gets or sets when the server made the last transition native took.</summary>
    /// <value>Unix seconds, saved as <c>SubscriptionLastTransitionTime</c>; an older transition is ignored.</value>
    public int SubscriptionLastTransitionTime { get; init; }

    /// <summary>Gets or sets the season whose subscription deliverables were granted.</summary>
    /// <value>A Farm Pass live event id, saved as <c>SubscriptionDeliverablesClaimedSeasonId</c>; -1 for none.</value>
    public int SubscriptionDeliverablesClaimedSeasonId { get; init; } = -1;

    /// <summary>Gets or sets whether the box the subscription delivered still waits to be opened.</summary>
    /// <value><see langword="true"/> if the delivered decision box is pending, saved as <c>SubscriptionActivationBoxPending</c>; otherwise,
    /// <see langword="false"/>.</value>
    public bool SubscriptionActivationBoxPending { get; init; }

    /// <summary>Gets or sets the decision box the subscription delivered.</summary>
    /// <value>A decision box global id, saved as <c>SubscriptionActivationBoxId</c> only while the box is pending.</value>
    public int SubscriptionActivationBoxId { get; init; }

    /// <summary>Gets or sets which subscription popup waits to be shown.</summary>
    /// <value>0 none, 1 subscribed, 2 activated, 3 renewed at a season start; saved as <c>SubscriptionPopupPending</c>.</value>
    public int SubscriptionPopupPending { get; init; }

    /// <summary>Gets or sets the Farm Pass season that waiting popup belongs to.</summary>
    /// <value>A Farm Pass live event id, saved as <c>SubscriptionPopupPendingSeasonId</c>; -1 for none.</value>
    public int SubscriptionPopupPendingSeasonId { get; init; } = -1;

    /// <summary>Gets or sets the season whose subscription popup the player saw.</summary>
    /// <value>A Farm Pass live event id, saved as <c>SubscriptionPopupSeenSeasonId</c>; -1 for none.</value>
    public int SubscriptionPopupSeenSeasonId { get; init; } = -1;

    /// <summary>Gets or sets the countdown to the end of the current Farm Pass season.</summary>
    /// <value>The countdown saved as <c>Timer</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Timer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TimerSnapshot? SeasonTimer { get; init; }

    /// <summary>Gets or sets when the current Farm Pass season started.</summary>
    /// <value>Seconds saved as <c>SeasonStartTime</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("SeasonStartTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SeasonStartTime { get; init; }

    /// <summary>Gets or sets when the current Farm Pass season ends.</summary>
    /// <value>Seconds saved as <c>SeasonEndTime</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("SeasonEndTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SeasonEndTime { get; init; }

    /// <summary>Gets or sets the experience level the season's tasks were picked for.</summary>
    /// <value>The level saved as <c>ExpLevel</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("ExpLevel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ExperienceLevel { get; init; }

    /// <summary>Gets or sets the Farm Pass points the player has already seen counted.</summary>
    /// <value>The points saved as <c>FarmPointsSeen</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("FarmPointsSeen")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FarmPointsSeen { get; init; }

    /// <summary>Gets or sets the Farm Pass notifications waiting for the player.</summary>
    /// <value>One entry per notification, saved as <c>Notifications</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Notifications")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<FarmPassNotificationSnapshot>? Notifications { get; init; }
}
