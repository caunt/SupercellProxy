using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Chronos.Surveys;

/// <summary>Where the player stands with one survey live event.</summary>
/// <param name="EventId">The survey event's id, saved as <c>eventId</c>.</param>
/// <param name="ImpressionId">The impression the survey was shown under, saved as <c>impressionId</c>.</param>
/// <param name="State">The survey's state for the player, saved as <c>state</c>.</param>
public sealed record SurveyEventStateSnapshot([property: JsonPropertyName("eventId")] int EventId,
    [property: JsonPropertyName("impressionId")] int ImpressionId,
    [property: JsonPropertyName("state")] int State);
