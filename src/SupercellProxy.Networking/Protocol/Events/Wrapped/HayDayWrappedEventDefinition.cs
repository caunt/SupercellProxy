using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Wrapped;

/// <summary>
/// The live event document of Hay Day Wrapped (live event type 50, board event type 44; native parser 0x1005ca7b0). Only its rewards are
/// typed; the page settings stay in the event text.
/// </summary>
public sealed record HayDayWrappedEventDefinition
{
    /// <summary>Gets or sets the rewards per archetype.</summary>
    /// <value>The <c>rewards</c> list, in document order; an archetype can have several entries.</value>
    [JsonPropertyName("rewards")]
    public ImmutableArray<HayDayWrappedReward> Rewards { get; init; } = [];
}
