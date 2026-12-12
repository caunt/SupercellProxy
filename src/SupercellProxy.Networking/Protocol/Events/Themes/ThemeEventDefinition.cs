using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Themes;

/// <summary>The seasonal theme a live event of type 3 selects.</summary>
public sealed record ThemeEventDefinition
{
    /// <summary>The live event type of a theme event.</summary>
    public const int EventType = 3;

    /// <summary>Gets or sets the theme name.</summary>
    /// <value>The <c>theme</c>, such as <c>Autumn</c> or <c>Halloween</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Theme { get; init; }
}
