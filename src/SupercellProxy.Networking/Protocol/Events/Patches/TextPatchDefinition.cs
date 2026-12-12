using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Patches;

/// <summary>One text a live event replaces.</summary>
public sealed record TextPatchDefinition
{
    /// <summary>Gets or sets the new text.</summary>
    /// <value>The <c>PatchValue</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("PatchValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }

    /// <summary>Gets or sets the text key replaced.</summary>
    /// <value>The <c>TID</c>, such as <c>TID_GHOST_CHICKEN_TEXT</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("TID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TextId { get; init; }
}
