using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry;

/// <summary>The player's answer to one privacy consent template, as the device information lists it.</summary>
public sealed record ConsentTemplateState
{
    /// <summary>Gets or sets whether the template covers processing the game needs to run.</summary>
    /// <value>The <c>isEssential</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("isEssential")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Essential { get; init; }

    /// <summary>Gets or sets whether the player agreed.</summary>
    /// <value>The <c>status</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("status")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Agreed { get; init; }

    /// <summary>Gets or sets which consent template the answer belongs to.</summary>
    /// <value>The <c>templateId</c>, such as <c>hv3CkcEHZ9EQ_j</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("templateId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TemplateId { get; init; }

    /// <summary>Gets or sets the version of the template the player answered.</summary>
    /// <value>The <c>version</c>, such as <c>1.0.2</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("version")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Version { get; init; }
}
