using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Patches;

/// <summary>The game art files a live event replaces, and when the replacements are downloaded.</summary>
public sealed record MovieClipPatchDefinition
{
    /// <summary>Gets or sets when the replacements are downloaded.</summary>
    /// <value>The <c>DownloadPriority</c>, such as <c>During loading screen. OK if fails.</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("DownloadPriority")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DownloadPriority { get; init; }

    /// <summary>Gets or sets the files replaced.</summary>
    /// <value>The <c>Files</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Files")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<MovieClipPatchFileDefinition>? Files { get; init; }
}
