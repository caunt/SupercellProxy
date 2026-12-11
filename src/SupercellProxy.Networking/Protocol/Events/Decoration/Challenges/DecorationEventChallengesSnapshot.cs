using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Challenges;

/// <summary>The player's progress on the decoration event's challenges, saved as the avatar's <c>DecoEventChallengesMgr</c>.</summary>
public sealed record DecorationEventChallengesSnapshot
{
    /// <summary>Gets or sets the experience the reward percentages apply to.</summary>
    /// <value>The experience to the next level when the event's challenges were first set up, saved as <c>xpScale</c>; 0 until then.</value>
    [JsonPropertyName("xpScale")]
    public int XpScale { get; init; }

    /// <summary>Gets or sets the progress on each required challenge.</summary>
    /// <value>One count per required challenge, saved as <c>requiredTasksProgress</c>; empty when omitted.</value>
    [JsonPropertyName("requiredTasksProgress")]
    public ImmutableArray<int> RequiredProgress { get; init; } = [];

    /// <summary>Gets or sets whether each completed required challenge was shown.</summary>
    /// <value>One flag per required challenge, saved as <c>requiredTasksSeen</c>; empty when omitted.</value>
    [JsonPropertyName("requiredTasksSeen")]
    public ImmutableArray<bool> RequiredSeen { get; init; } = [];

    /// <summary>Gets or sets the progress on each optional chain.</summary>
    /// <value>One count per chain, saved as <c>optionalTasksProgress</c>; empty when omitted.</value>
    [JsonPropertyName("optionalTasksProgress")]
    public ImmutableArray<int> OptionalProgress { get; init; } = [];

    /// <summary>Gets or sets which steps' rewards were claimed.</summary>
    /// <value>One flag list per chain, saved as <c>optionalTasksClaimed</c>; empty when omitted.</value>
    [JsonPropertyName("optionalTasksClaimed")]
    public ImmutableArray<DecorationChallengeFlagsSnapshot> OptionalClaimed { get; init; } = [];

    /// <summary>Gets or sets which steps' completion was shown.</summary>
    /// <value>One flag list per chain, saved as <c>optionalTasksSeen</c>; empty when omitted.</value>
    [JsonPropertyName("optionalTasksSeen")]
    public ImmutableArray<DecorationChallengeFlagsSnapshot> OptionalSeen { get; init; } = [];

    /// <summary>Gets or sets which claimable steps were shown.</summary>
    /// <value>One flag list per chain, saved as <c>optionalTasksClaimedSeen</c>; empty when omitted.</value>
    [JsonPropertyName("optionalTasksClaimedSeen")]
    public ImmutableArray<DecorationChallengeFlagsSnapshot> OptionalClaimedSeen { get; init; } = [];

    /// <summary>Gets or sets which steps were complete when a design was submitted, which canvas chains need before a claim.</summary>
    /// <value>One flag list per chain, saved as <c>optionalTasksSubmitted</c>; empty when omitted.</value>
    [JsonPropertyName("optionalTasksSubmitted")]
    public ImmutableArray<DecorationChallengeFlagsSnapshot> OptionalSubmitted { get; init; } = [];
}
