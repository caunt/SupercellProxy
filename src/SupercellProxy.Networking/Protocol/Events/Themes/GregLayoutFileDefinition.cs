using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Themes;

/// <summary>One layout file a Greg layout event gives: the file name and the layout JSON it holds.</summary>
public sealed record GregLayoutFileDefinition
{
    /// <summary>Gets or sets the layout JSON.</summary>
    /// <value>The <c>Content</c> string, a whole home layout in the save format (tile map size, object version, objects and time lists), kept as sent; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Content")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Content { get; init; }

    /// <summary>Gets or sets the layout file name.</summary>
    /// <value>The <c>File</c> name, such as <c>ai.json</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("File")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }
}
