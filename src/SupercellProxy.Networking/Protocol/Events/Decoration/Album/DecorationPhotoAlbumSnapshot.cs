using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Album;

/// <summary>The decoration event photo album's pinned and hidden photos, saved as the <c>DecoEventPhotoAlbumManager</c> object.</summary>
public sealed record DecorationPhotoAlbumSnapshot
{
    /// <summary>Gets or sets the pinned photos, in the order they were pinned.</summary>
    /// <value>The <c>pinned_photos</c> photo ids; empty when none are pinned.</value>
    [JsonPropertyName("pinned_photos")]
    public ImmutableArray<int> PinnedPhotos { get; init; } = [];

    /// <summary>Gets or sets the hidden photos, in the order they were hidden.</summary>
    /// <value>The <c>hidden_photos</c> photo ids; empty when none are hidden.</value>
    [JsonPropertyName("hidden_photos")]
    public ImmutableArray<int> HiddenPhotos { get; init; } = [];
}
