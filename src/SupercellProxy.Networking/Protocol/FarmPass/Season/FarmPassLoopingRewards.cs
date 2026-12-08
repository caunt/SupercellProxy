using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>The rewards a Farm Pass season keeps giving after its last level (native parser 0x10040d990).</summary>
public sealed record FarmPassLoopingRewards
{
    /// <summary>Gets or sets a value indicating whether points past the last level keep earning rewards.</summary>
    /// <value><see langword="true"/> if the season's looping rewards are on; otherwise, <see langword="false"/>.</value>
    /// <remarks>Without looping rewards native caps the season points at the last level.</remarks>
    [JsonPropertyName("enabled")]
    public bool Enabled { get; init; }

    /// <summary>Gets or sets the points each further looping reward needs, the last entry repeating.</summary>
    /// <value>Positive point counts read from <c>pointRequirements</c>; native requires at least one when looping is on.</value>
    [JsonPropertyName("pointRequirements")]
    public ImmutableArray<int> PointRequirements { get; init; } = [];
}
