using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.Decoration.Challenges;

namespace SupercellProxy.Networking.Protocol.Events.Decoration;

/// <summary>Represents the decoded DecorationEventDefinition JSON contract.</summary>
public sealed record DecorationEventDefinition
{
    /// <summary>Gets or sets the length of the phase in which players build and submit their designs; <see langword="null"/> when the event defines none.</summary>
    /// <value>Seconds from the event's start time until the decoration phase ends and voting begins.</value>
    [JsonPropertyName("decorationPhaseDuration")]
    public int? DecorationPhaseDuration { get; init; }

    /// <summary>Gets or sets the number of votes in one voting batch.</summary>
    /// <value>The vote quota of one batch, read from <c>voteBatchSize</c>, or <see langword="null"/> when the definition omits it.</value>
    [JsonPropertyName("voteBatchSize")]
    public int? VoteBatchSize { get; init; }

    /// <summary>Gets or sets the diamond price of skipping a whole voting cooldown.</summary>
    /// <value>The price saved as <c>skipCoolDownFullPrice</c>; a refill pays its share for the time left, or <see langword="null"/> when omitted.</value>
    [JsonPropertyName("skipCoolDownFullPrice")]
    public int? SkipCooldownFullPrice { get; init; }

    /// <summary>Gets or sets the cooldown in seconds after exhausting a voting batch.</summary>
    /// <value>A duration in seconds (saved as <c>votingCoolDown</c>), or <see langword="null"/> when omitted.</value>
    [JsonPropertyName("votingCoolDown")]
    public int? VotingCooldownSeconds { get; init; }

    /// <summary>Gets or sets the challenges a design must complete before it can be submitted.</summary>
    /// <value>The challenges saved as <c>requiredChallenges</c>; empty when omitted.</value>
    [JsonPropertyName("requiredChallenges")]
    public ImmutableArray<DecorationChallengeSnapshot> RequiredChallenges { get; init; } = [];

    /// <summary>Gets or sets the optional challenge chains as flat rows.</summary>
    /// <value>The rows saved as <c>optionalChallengesTable</c>: a row with a challenge type starts a chain, a row without one adds a step;
    /// empty when omitted.</value>
    [JsonPropertyName("optionalChallengesTable")]
    public ImmutableArray<DecorationChallengeSnapshot> OptionalChallengesTable { get; init; } = [];

    /// <summary>Gets or sets the optional challenge chains in the older nested form.</summary>
    /// <value>The chains saved as <c>optionalChallenges</c>; empty when omitted. An event never sets both forms.</value>
    [JsonPropertyName("optionalChallenges")]
    public ImmutableArray<DecorationChallengeChainSnapshot> OptionalChallenges { get; init; } = [];

    /// <summary>Gets or sets the diamonds a second submission of a design costs.</summary>
    /// <value>The price saved as <c>resubmitDiamondPrice</c>, or <see langword="null"/> when omitted.</value>
    [JsonPropertyName("resubmitDiamondPrice")]
    public int? ResubmitDiamondPrice { get; init; }

    /// <summary>Gets or sets how many designs a player can report.</summary>
    /// <value>The count saved as <c>maxReportsPerPlayer</c>, or <see langword="null"/> when omitted.</value>
    [JsonPropertyName("maxReportsPerPlayer")]
    public int? ReportLimit { get; init; }
}
