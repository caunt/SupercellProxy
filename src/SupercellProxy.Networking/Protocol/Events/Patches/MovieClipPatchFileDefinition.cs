using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Patches;

/// <summary>One game art file a live event replaces with a downloaded one.</summary>
public sealed record MovieClipPatchFileDefinition
{
    /// <summary>Gets or sets the game file replaced.</summary>
    /// <value>The <c>InGameFileName</c>, such as <c>sc/farmpass.sc</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("InGameFileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GameFileName { get; init; }

    /// <summary>Gets or sets the downloaded file used instead.</summary>
    /// <value>The <c>PatchFile</c> asset; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("PatchFile")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? PatchFile { get; init; }
}
