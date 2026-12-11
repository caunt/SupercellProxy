using System.Collections.Immutable;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>A subscription month: the web reports about it and whether it activated a Farm Pass season.</summary>
public sealed record SubscriptionEntrySnapshot
{
    /// <summary>Gets or sets the season the month activated.</summary>
    /// <value>A Farm Pass live event id, saved as <c>FarmPassChronosId</c>.</value>
    public int FarmPassChronosId { get; init; }

    /// <summary>Gets or sets the web reports about the month, oldest first.</summary>
    /// <value>The reports saved as <c>Messages</c>; empty when the save omits them.</value>
    public ImmutableArray<SubscriptionMessageSnapshot> Messages { get; init; } = [];

    /// <summary>Gets or sets the offer the month was bought from.</summary>
    /// <value>The offer's live event id, saved as <c>OfferEventId</c>; 0 when the purchase named none.</value>
    public int OfferEventId { get; init; }

    /// <summary>Gets or sets the month.</summary>
    /// <value>The year and the month with a separator, saved as <c>PeriodId</c>; native drops an unreadable period at load.</value>
    public string? PeriodId { get; init; }

    /// <summary>Gets or sets whether the month activated a season's pass.</summary>
    /// <value><see langword="true"/> if the month's subscription unlocked a season's pass tiers, saved as <c>WasActivated</c>; otherwise,
    /// <see langword="false"/>.</value>
    public bool WasActivated { get; init; }
}
