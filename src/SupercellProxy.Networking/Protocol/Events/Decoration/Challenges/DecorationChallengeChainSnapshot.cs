using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Challenges;

/// <summary>An optional challenge chain in the older nested form: one challenge type with its steps in order.</summary>
public sealed record DecorationChallengeChainSnapshot
{
    /// <summary>Gets or sets what every step of the chain counts.</summary>
    /// <value>A challenge type name, saved as <c>challengeType</c>.</value>
    [JsonPropertyName("challengeType")]
    public string? ChallengeType { get; init; }

    /// <summary>Gets or sets the one decoration every step counts.</summary>
    /// <value>A decoration name, saved as <c>decoration</c>; <see langword="null"/> when any counts.</value>
    [JsonPropertyName("decoration")]
    public string? Decoration { get; init; }

    /// <summary>Gets or sets the chain's steps, each with a higher target.</summary>
    /// <value>The steps saved as <c>steps</c>; empty when omitted.</value>
    [JsonPropertyName("steps")]
    public ImmutableArray<DecorationChallengeSnapshot> Steps { get; init; } = [];
}
