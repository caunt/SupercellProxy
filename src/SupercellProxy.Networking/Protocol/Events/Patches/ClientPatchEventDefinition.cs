using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Patches;

/// <summary>The texts and art files a live event of type 38, 39 or 40 replaces in the game.</summary>
public sealed record ClientPatchEventDefinition
{
    /// <summary>The live event type that replaces art files only.</summary>
    public const int MovieClipEventType = 38;

    /// <summary>The live event type that replaces texts only.</summary>
    public const int TextEventType = 39;

    /// <summary>The live event type that may replace tables, texts and art files together.</summary>
    public const int CombinedEventType = 40;

    /// <summary>Gets or sets the art files replaced.</summary>
    /// <value>The <c>MovieClipPatch</c> object; <see langword="null"/> when the event replaces no art.</value>
    [JsonPropertyName("MovieClipPatch")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public MovieClipPatchDefinition? MovieClipPatch { get; init; }

    /// <summary>Gets or sets the texts replaced.</summary>
    /// <value>The <c>textPatches</c>; <see langword="null"/> when the event replaces no text.</value>
    [JsonPropertyName("textPatches")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<TextPatchDefinition>? TextPatches { get; init; }
}
