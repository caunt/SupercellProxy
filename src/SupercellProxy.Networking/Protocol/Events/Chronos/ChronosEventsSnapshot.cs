using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.Chronos.Surveys;

namespace SupercellProxy.Networking.Protocol.Events.Chronos;

/// <summary>
/// Represents decoded <c language="csharp">ChronosEventsSnapshot</c> home data.
/// </summary>
public sealed record ChronosEventsSnapshot
{
    /// <summary>Gets or sets retained player-specific event selections and state.</summary>
    /// <value>One entry per event that saved its own player document (saved as <c>av_datas</c>, an array alternating event ids and JSON strings); empty when no event stored any.</value>
    [JsonPropertyName("av_datas")]
    [JsonConverter(typeof(ChronosEventPlayerDataConverter))]
    public ImmutableArray<ChronosEventPlayerData> PlayerData { get; init; } = [];

    /// <summary>
    /// Gets or sets the scheduled (non-targeted) events the player has already looked at, so they are not announced again.
    /// </summary>
    /// <value>Event ids in the order they were first seen, each listed once.</value>
    [JsonPropertyName("seen_active_event_ids")]
    public ImmutableArray<int> SeenActiveEventIds { get; init; } = [];

    /// <summary>
    /// Gets or sets the targeted events the player has looked at, one entry per event and impression.
    /// </summary>
    /// <value>Records of targeted (scheduling type 1) events in saved order; empty by default.</value>
    [JsonPropertyName("seen_events")]
    public ImmutableArray<SeenEventSnapshot> SeenEvents { get; init; } = [];

    /// <summary>
    /// Gets or sets the player's event board and the events on it.
    /// </summary>
    /// <value>The board's events and liked event types; an empty board when the save has none.</value>
    [JsonPropertyName("event_board_state")]
    public ChronosEventBoardSnapshot EventBoardState { get; init; } = new();

    /// <summary>Gets or sets the day the events manager last ran its daily reset.</summary>
    /// <value>A day index saved as <c>dri</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("dri")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DailyResetDayIndex { get; init; }

    /// <summary>Gets or sets when the events manager last updated.</summary>
    /// <value>Seconds saved as <c>prev_time</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("prev_time")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PreviousTime { get; init; }

    /// <summary>Gets or sets the events with a remembered state.</summary>
    /// <value>Event ids saved as <c>es_i</c>, paired by index with <see cref="EventStates"/>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("es_i")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? EventStateIds { get; init; }

    /// <summary>Gets or sets the remembered state of each event in <see cref="EventStateIds"/>.</summary>
    /// <value>States saved as <c>es_r</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("es_r")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? EventStates { get; init; }

    /// <summary>Gets or sets the shop offers of live events the player has bought.</summary>
    /// <value>Event ids saved as <c>purchased_shop_ids</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("purchased_shop_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? PurchasedShopIds { get; init; }

    /// <summary>Gets or sets the shop offers of live events the player has seen.</summary>
    /// <value>Event ids saved as <c>seen_shop_ids</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("seen_shop_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? SeenShopIds { get; init; }

    /// <summary>Gets or sets the dialogue events the player has seen.</summary>
    /// <value>Event ids saved as <c>seen_dialogue_event_ids</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("seen_dialogue_event_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? SeenDialogueEventIds { get; init; }

    /// <summary>Gets or sets the survey events the player has seen.</summary>
    /// <value>Event ids saved as <c>seen_survey_event_ids</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("seen_survey_event_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? SeenSurveyEventIds { get; init; }

    /// <summary>Gets or sets where the player stands with each survey event.</summary>
    /// <value>One entry per survey, saved as <c>survey_event_states_v2</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("survey_event_states_v2")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<SurveyEventStateSnapshot>? SurveyEventStates { get; init; }

    /// <summary>Gets or sets the targeted events the player has bought.</summary>
    /// <value>Records in the same form as <see cref="SeenEvents"/>, saved as <c>purchased_events</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("purchased_events")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<SeenEventSnapshot>? PurchasedEvents { get; init; }

    /// <summary>Gets or sets the flag native saves as <c>tsse</c>.</summary>
    /// <value><see langword="true"/> when set; native saves it only when set, so <see langword="null"/> means not set.</value>
    [JsonPropertyName("tsse")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? TargetedShopEventSeen { get; init; }
}
