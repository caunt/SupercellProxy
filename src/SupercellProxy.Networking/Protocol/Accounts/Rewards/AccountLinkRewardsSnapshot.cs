using System.Text.Json.Serialization;

using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Offers;

namespace SupercellProxy.Networking.Protocol.Accounts.Rewards;

/// <summary>The account-link reward flags saved by the native offer manager.</summary>
public sealed record AccountLinkRewardsSnapshot
{
    /// <summary>Gets or sets whether the Hay Day Pop decoration was already claimed.</summary>
    /// <value><see langword="true"/> if the save has the <c>PopPromoStatueClaimed</c> flag and it is set, so the <see cref="AccountLinkRewardKind.HayDayPop"/> reward was already claimed; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("PopPromoStatueClaimed")]
    public bool HayDayPopRewardClaimed { get; init; }

    /// <summary>Gets or sets whether the Supercell ID connection rewards were already claimed.</summary>
    /// <value><see langword="true"/> if the save has the <c>SCIDStatueClaimed</c> flag and it is set, so the <see cref="AccountLinkRewardKind.SupercellId"/> rewards were already given; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("SCIDStatueClaimed")]
    public bool SupercellIdRewardClaimed { get; init; }

    /// <summary>Gets or sets how the player has met each shop offer.</summary>
    /// <value>One entry per offer, saved as <c>OfferDatas</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("OfferDatas")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<OfferDataSnapshot>? Offers { get; init; }

    /// <summary>Gets or sets how many more times the starter pack offer waits before showing.</summary>
    /// <value>The count saved as <c>StarterPackagePauses</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StarterPackagePauses")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? StarterPackagePauses { get; init; }

    /// <summary>Gets or sets which starter pack offer comes next.</summary>
    /// <value>The index saved as <c>NextStarterPackOfferIndex</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("NextStarterPackOfferIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? NextStarterPackOfferIndex { get; init; }

    /// <summary>Gets or sets which starter pack offer comes next for players who have spent money.</summary>
    /// <value>The index saved as <c>SpenderNextStarterPackOfferIndex</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("SpenderNextStarterPackOfferIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SpenderNextStarterPackOfferIndex { get; init; }

    /// <summary>Gets or sets when the player last logged in.</summary>
    /// <value>Seconds saved as <c>PreviousLoginTime</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("PreviousLoginTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PreviousLoginTime { get; init; }

    /// <summary>Gets or sets when the player's last run of daily logins started.</summary>
    /// <value>Seconds saved as <c>PreviousLoginStickyStartTime</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("PreviousLoginStickyStartTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PreviousLoginStickyStartTime { get; init; }

    /// <summary>Gets or sets the silo's level the offers were last picked for.</summary>
    /// <value>The rank saved as <c>SiloRank</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("SiloRank")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SiloRank { get; init; }

    /// <summary>Gets or sets the barn's level the offers were last picked for.</summary>
    /// <value>The rank saved as <c>WarehouseRank</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("WarehouseRank")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? WarehouseRank { get; init; }

    /// <summary>Gets or sets a voucher code that waits to be redeemed.</summary>
    /// <value>The code saved as <c>PendingVoucherCode</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("PendingVoucherCode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PendingVoucherCode { get; init; }
}
