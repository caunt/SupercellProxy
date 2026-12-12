using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>The subscription plans a live event of type 59 offers.</summary>
public sealed record SubscriptionPlanEventDefinition
{
    /// <summary>The live event type of a subscription plan event.</summary>
    public const int EventType = 59;

    /// <summary>Gets or sets the subscription plans the store offers while the event runs.</summary>
    /// <value>The <c>Plans</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Plans")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<SubscriptionPlanDefinition>? Plans { get; init; }
}
