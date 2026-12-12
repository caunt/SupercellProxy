using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events;
using SupercellProxy.Networking.Protocol.Events.ChainOffers;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>One subscription plan the store sells: its package, perks and what each period delivers.</summary>
public sealed record SubscriptionPlanDefinition
{
    /// <summary>Gets or sets what the plan delivers.</summary>
    /// <value>The <c>Deliverables</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Deliverables")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<ChainOfferRewardDefinition>? Deliverables { get; init; }

    /// <summary>Gets or sets the plan's description.</summary>
    /// <value>The <c>Description</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>Gets or sets the price tier the plan is sold at.</summary>
    /// <value>The <c>DynamicPricing</c>, such as <c>FarmPassBundleOffer</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("DynamicPricing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DynamicPricing { get; init; }

    /// <summary>Gets or sets the plan's store image.</summary>
    /// <value>The <c>Image</c> asset; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Image")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? Image { get; init; }

    /// <summary>Gets or sets the store package of the plan.</summary>
    /// <value>The <c>PackageName</c>, such as <c>com.supercell.soil.bundle_1299</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("PackageName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PackageName { get; init; }

    /// <summary>Gets or sets the perks the plan gives while it runs.</summary>
    /// <value>The <c>Perks</c>, each a perk name and amount; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Perks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<ChainOfferRewardValue>? Perks { get; init; }

    /// <summary>Gets or sets the plan's place among the plans.</summary>
    /// <value>The <c>Priority</c>, where a higher value is shown first; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Priority")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Priority { get; init; }

    /// <summary>Gets or sets the store product type of the plan.</summary>
    /// <value>The <c>ProductType</c>, such as <c>BUNDLE_ALL</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("ProductType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProductType { get; init; }

    /// <summary>Gets or sets the plan's id.</summary>
    /// <value>The <c>SubscriptionPlanId</c>, such as <c>SEASON_PASS</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("SubscriptionPlanId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PlanId { get; init; }

    /// <summary>Gets or sets the plan's title.</summary>
    /// <value>The <c>Title</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>Gets or sets whether the plan is shown in the store.</summary>
    /// <value>The <c>VisibleInStore</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("VisibleInStore")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? VisibleInStore { get; init; }
}
