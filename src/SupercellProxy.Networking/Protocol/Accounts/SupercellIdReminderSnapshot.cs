using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Accounts;

/// <summary>How often the game has reminded the player to connect Supercell ID.</summary>
public sealed record SupercellIdReminderSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets how many times the reminder was shown.</summary>
    /// <value>The count saved as <c>numTimesShown</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("numTimesShown")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TimesShown { get; init; }

    /// <summary>Gets or sets when the reminder was last shown.</summary>
    /// <value>Seconds saved as <c>lastTimeShown</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("lastTimeShown")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? LastTimeShown { get; init; }
}
