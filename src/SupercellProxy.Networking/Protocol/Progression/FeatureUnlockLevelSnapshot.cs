using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Progression;

/// <summary>The level at which one feature unlocked for the player.</summary>
public sealed record FeatureUnlockLevelSnapshot
{
    /// <summary>Gets or sets which feature unlocked.</summary>
    /// <value>The data id of the feature's row in the features table, saved as <c>FeatureID</c>.</value>
    [JsonPropertyName("FeatureID")]
    public int FeatureGlobalId { get; init; }

    /// <summary>Gets or sets the level the feature unlocked at.</summary>
    /// <value>The level saved as <c>UnlockLevel</c>.</value>
    [JsonPropertyName("UnlockLevel")]
    public int UnlockLevel { get; init; }
}
