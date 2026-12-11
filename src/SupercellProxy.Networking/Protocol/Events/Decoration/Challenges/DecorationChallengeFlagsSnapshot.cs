using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Challenges;

/// <summary>One flag per step of an optional challenge chain.</summary>
public sealed record DecorationChallengeFlagsSnapshot
{
    /// <summary>Gets or sets the chain's step flags in step order.</summary>
    /// <value>The flags saved as <c>challengeChainDone</c>; a missing step reads as unset.</value>
    [JsonPropertyName("challengeChainDone")]
    public ImmutableArray<bool> Steps { get; init; } = [];
}
