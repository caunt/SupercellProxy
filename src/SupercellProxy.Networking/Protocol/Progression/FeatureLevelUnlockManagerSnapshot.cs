using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Progression;

/// <summary>The levels at which features unlocked for the player.</summary>
public sealed record FeatureLevelUnlockManagerSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the unlock level of each feature.</summary>
    /// <value>One entry per feature, saved as <c>Features</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Features")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<FeatureUnlockLevelSnapshot>? Features { get; init; }
}
