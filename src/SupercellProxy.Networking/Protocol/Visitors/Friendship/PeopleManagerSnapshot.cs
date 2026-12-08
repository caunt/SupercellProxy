using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Visitors.Friendship;

/// <summary>The saved visitor friendship book of release 1.74.99 (native <c>PeopleManager</c>, avatar +0x2f0).</summary>
public sealed record PeopleManagerSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the next analytics order id native hands out to a visitor order or quest.</summary>
    /// <value>The counter saved as <c>nextAnalyticsOrderId</c>.</value>
    [JsonPropertyName("nextAnalyticsOrderId")]
    public long NextAnalyticsOrderId { get; init; }

    /// <summary>Gets or sets the visitors the player has befriended.</summary>
    /// <value>One entry per visitor saved under <c>friends</c>; empty when the save has none.</value>
    [JsonPropertyName("friends")]
    public ImmutableArray<VisitorFriendSnapshot> Friends { get; init; } = [];
}
