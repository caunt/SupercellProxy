using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Customization.Snapshots;

namespace SupercellProxy.Networking.Protocol.GameObjects;

public sealed partial record GameObjectSnapshot
{
    /// <summary>Gets or sets the renovator stand's sticker book.</summary>
    /// <value>One entry per customization part the stand has shown, saved as <c>StickerBookData</c>; <see langword="null"/> when the save omits
    /// it, which a stand created before the game saved it also does.</value>
    [JsonPropertyName("StickerBookData")]
    public ImmutableArray<CustomizationPartStateSnapshot>? StickerBookData { get; init; }

    /// <summary>Gets or sets the renovator stand's style guides.</summary>
    /// <value>The style guides the player has collected parts for, saved as <c>StyleGuideData</c>; <see langword="null"/> when the save omits it,
    /// meaning none.</value>
    [JsonPropertyName("StyleGuideData")]
    public ImmutableArray<StyleGuideSnapshot>? StyleGuideData { get; init; }
}
