using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Calendar;

/// <summary>Retains the calendar gifts already collected by the player.</summary>
public sealed record CalendarGiftManagerSnapshot
{
    /// <summary>Gets or sets the saved calendar event states.</summary>
    /// <value>The states saved as <c>eventStates</c>, in saved order; empty by default.</value>
    [JsonPropertyName("eventStates")]
    public ImmutableArray<CalendarGiftEventSnapshot> Events { get; init; } = [];

    /// <summary>Gets or sets the calendar event in the older single-calendar save form.</summary>
    /// <value>The event id saved as <c>EventId</c> on the manager itself, which native still reads; <see langword="null"/> in the current save form.</value>
    [JsonPropertyName("EventId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LegacyEventId { get; init; }

    /// <summary>Gets or sets which gifts were collected in the older single-calendar save form.</summary>
    /// <value>One flag per day saved as <c>Gifts</c> on the manager itself, which native still reads; <see langword="null"/> in the current save form.</value>
    [JsonPropertyName("Gifts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<bool>? LegacyGifts { get; init; }
}
