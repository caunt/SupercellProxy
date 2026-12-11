using System.Collections.Immutable;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>The avatar's web subscription months.</summary>
public sealed record SubscriptionManagerSnapshot
{
    /// <summary>Gets or sets the months the server reported about.</summary>
    /// <value>One entry per month, saved as <c>Entries</c>; native drops months older than SubscriptionEntryRetentionMonths.</value>
    public ImmutableArray<SubscriptionEntrySnapshot> Entries { get; init; } = [];
}
