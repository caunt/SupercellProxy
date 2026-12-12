using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Avatars;

/// <summary>The RENOVATOR live global as its JSON text holds it: the global's name and its settings.</summary>
public sealed record RenovatorLiveGlobal
{
    /// <summary>Gets or sets the name of the global.</summary>
    /// <value>The <c>ID</c>, <c>RENOVATOR</c> in every capture; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("ID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Gets or sets the settings of the global.</summary>
    /// <value>The <c>Params</c> object; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Params")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RenovatorLiveGlobalParameters? Parameters { get; init; }
}
