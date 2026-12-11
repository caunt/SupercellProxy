using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Customization.Snapshots;

/// <summary>A customization part with its state, as the renovator stand saves its sticker book and its style guide pieces.</summary>
public sealed record CustomizationPartStateSnapshot
{
    /// <summary>Gets or sets which customization part the entry tracks.</summary>
    /// <value>The global id of a truck, house or roadside shop customization part, saved as <c>ID</c>; the game drops an entry whose id
    /// belongs to any other table when it loads the stand.</value>
    [JsonPropertyName("ID")]
    public int PartGlobalId { get; init; }

    /// <summary>Gets or sets the part's state.</summary>
    /// <value>Saved as <c>Value</c>. In the sticker book 1 is new and 2 is seen; in a style guide 1 is owned, 2 is placed and 3 is unlocked.</value>
    [JsonPropertyName("Value")]
    public int State { get; init; }
}
