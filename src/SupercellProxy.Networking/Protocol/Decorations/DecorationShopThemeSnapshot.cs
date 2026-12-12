using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Decorations;

/// <summary>What the decoration shop shows as new, and its current theme.</summary>
public sealed record DecorationShopThemeSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the decorations the shop marks as new.</summary>
    /// <value>Decoration data ids saved as <c>newestDecos</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("newestDecos")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? NewestDecorations { get; init; }

    /// <summary>Gets or sets the shop's current theme.</summary>
    /// <value>The theme's data id, saved as <c>currentTheme</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("currentTheme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CurrentThemeGlobalId { get; init; }
}
