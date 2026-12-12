using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.FarmPass.Season;

namespace SupercellProxy.Networking.Protocol.FarmPass;

/// <summary>Live event describing one Farm Pass season: its baby pet, road, levels and rewards.</summary>
public sealed record FarmPassEventDefinition
{
    /// <summary>Gets or sets the name of the season's baby pet table entry.</summary>
    /// <value>A row name of the baby pets table, read from <c>farmPassBabyPet</c>.</value>
    [JsonPropertyName("farmPassBabyPet")]
    public string? BabyPet { get; init; }

    /// <summary>Gets or sets a value indicating whether the player may buy the rest of the current level with diamonds.</summary>
    /// <value><see langword="true"/> if the season's <c>DiamondLevelSkipEnabled</c> is set; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("DiamondLevelSkipEnabled")]
    public bool DiamondLevelSkipEnabled { get; init; }

    /// <summary>Gets or sets the rewards that keep coming after the last level; <see langword="null"/> when the season has none.</summary>
    /// <value>The <c>loopingRewards</c> object of the event document.</value>
    [JsonPropertyName("loopingRewards")]
    public FarmPassLoopingRewards? LoopingRewards { get; init; }

    /// <summary>Gets or sets the diamond options of the season; <see langword="null"/> when it has none.</summary>
    /// <value>The <c>diamondSinksConfig</c> object of the event document.</value>
    [JsonPropertyName("diamondSinksConfig")]
    public FarmPassDiamondSinks? DiamondSinks { get; init; }

    /// <summary>Gets or sets the season's levels in order, each with the points that reach it and its free and premium rewards.</summary>
    /// <value>One entry per level, first level first; empty when the event lists no tiers.</value>
    [JsonPropertyName("rewardTiers")]
    public ImmutableArray<FarmPassRewardTierDefinition> RewardTiers { get; init; } = [];

    /// <summary>Gets or sets the name of the season's Farm Pass road table entry.</summary>
    /// <value>A row name of the Farm Pass road table, read from <c>farmPassRoad</c>.</value>
    [JsonPropertyName("farmPassRoad")]
    public string? Road { get; init; }

    /// <summary>Gets or sets the season point marks that split the season into stages.</summary>
    /// <value>Ascending season-point totals read from <c>farmPassThresholds</c>; empty when the event defines no stages.</value>
    [JsonPropertyName("farmPassThresholds")]
    public ImmutableArray<int> Thresholds { get; init; } = [];

    /// <summary>Gets or sets whether the season is a beta season.</summary>
    /// <value>The <c>Beta</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Beta")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Beta { get; init; }

    /// <summary>Gets or sets the decorations drawn along the pass road.</summary>
    /// <value>The <c>roadDecorations</c> names, one per road section; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("roadDecorations")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<string>? RoadDecorations { get; init; }

    /// <summary>Gets or sets the store packages the season is sold as.</summary>
    /// <value>The <c>shopOffer</c> object; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("shopOffer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FarmPassShopOfferDefinition? ShopOffer { get; init; }

    /// <summary>Gets or sets whether the bundle offer is shown in the store.</summary>
    /// <value>The <c>showBundleOfferInStore</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("showBundleOfferInStore")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowBundleOfferInStore { get; init; }

    /// <summary>Gets or sets whether the single-pass offer is shown in the store.</summary>
    /// <value>The <c>showSingleOfferInStore</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("showSingleOfferInStore")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowSingleOfferInStore { get; init; }
}
