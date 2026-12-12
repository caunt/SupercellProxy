using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Avatars;

/// <summary>The settings of the RENOVATOR live global.</summary>
public sealed record RenovatorLiveGlobalParameters
{
    /// <summary>Gets or sets the home parts Greg's farm may be renovated with.</summary>
    /// <value>
    /// The <c>gregFarmOptions</c> part paths, such as <c>Home.Roof.RoofOpengableGold</c>; <see langword="null"/> when the global gives none.
    /// </value>
    [JsonPropertyName("gregFarmOptions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<string>? GregFarmOptions { get; init; }
}
