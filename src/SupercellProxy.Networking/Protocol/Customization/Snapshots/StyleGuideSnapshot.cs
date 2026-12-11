using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Customization.Snapshots;

/// <summary>A style guide on the renovator stand: the parts of its set the player owns, and whether the whole set was seen applied.</summary>
public sealed record StyleGuideSnapshot
{
    /// <summary>Gets or sets which set of parts this entry collects.</summary>
    /// <value>The global id of a customization_styleguide row, saved as <c>StyleGlobalID</c>; the row's <c>PartName</c> list is the set, and its
    /// <c>DiamondPrice</c> is paid when the completed set is unlocked.</value>
    [JsonPropertyName("StyleGlobalID")]
    public int StyleGuideGlobalId { get; init; }

    /// <summary>Gets or sets the guide's pieces.</summary>
    /// <value>One entry per part of the set the player owns, saved as <c>StyleParts</c>; empty when the save omits it.</value>
    [JsonPropertyName("StyleParts")]
    public ImmutableArray<CustomizationPartStateSnapshot> Pieces { get; init; } = [];

    /// <summary>Gets or sets whether the whole set was applied in one renovation.</summary>
    /// <value><see langword="true"/> if every part of the guide was applied to the farm in one renovation, saved as <c>CompleteSeen</c>;
    /// otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("CompleteSeen")]
    public bool CompleteSeen { get; init; }
}
