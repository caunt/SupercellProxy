using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.ChainOffers;

namespace SupercellProxy.Networking.Protocol.ShopEvents.Offers;

/// <summary>Defines one shop offer, the JSON of a "ShopNew" shop event: what it gives, what it costs and how often it can be bought.</summary>
public sealed record ShopOfferDefinition
{
    /// <summary>The native shop-event type of shop offers.</summary>
    public const int EventType = 1;

    /// <summary>The package of offers bought with in-game currency instead of real money.</summary>
    public const string InGameCurrencyPackage = "com.supercell.soil.ingamecurrency";

    /// <summary>Gets or sets the goods the offer gives, in native order.</summary>
    /// <value>One reward entry per deliverable in the definition's <c>Deliverables</c> array, each naming its category in <see cref="ChainOfferRewardDefinition.Type"/>; empty when the definition lists none.</value>
    public ImmutableArray<ChainOfferRewardDefinition> Deliverables { get; init; } = [];

    /// <summary>Gets or sets the offer's title as the player sees it.</summary>
    /// <value>The JSON <c>displayName</c> text, or <see langword="null"/> when the definition leaves it out.</value>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>Gets or sets the in-game currency price, or <see langword="null"/> for offers sold for real money.</summary>
    /// <value>The JSON <c>ingameCurrencyPrice</c> object; with <see cref="PackageName"/> set to <see cref="InGameCurrencyPackage"/> and a price that <see cref="ShopOfferPrice.IsFree"/>, the offer is a free shop gift.</value>
    [JsonPropertyName("ingameCurrencyPrice")]
    public ShopOfferPrice? InGameCurrencyPrice { get; init; }

    /// <summary>Gets or sets the store package the offer is sold as.</summary>
    /// <value>The JSON <c>packageName</c>, such as <see cref="InGameCurrencyPackage"/> for offers paid in diamonds or gacha keys; <see langword="null"/> when absent.</value>
    [JsonPropertyName("packageName")]
    public string? PackageName { get; init; }

    /// <summary>Gets or sets how many times the offer can be bought.</summary>
    /// <value>The JSON <c>NumTimesPurchasable</c> count; 1 when the definition leaves it out.</value>
    [JsonPropertyName("NumTimesPurchasable")]
    public int PurchaseLimit { get; init; } = 1;

    /// <summary>Gets or sets the diamonds the offer is worth before its extra.</summary>
    /// <value>The <c>baseDiamondValue</c>, which the offer art compares with the price; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("baseDiamondValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? BaseDiamondValue { get; init; }

    /// <summary>Gets or sets the discount badge drawn on the offer.</summary>
    /// <value>The <c>discountBadge</c> object, whose text may be empty; <see langword="null"/> when the offer has no badge.</value>
    [JsonPropertyName("discountBadge")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ShopOfferBadgeDefinition? DiscountBadge { get; init; }

    /// <summary>Gets or sets the ribbon text drawn across the offer.</summary>
    /// <value>The <c>discountRibbonText</c> text, such as a best-value label; <see langword="null"/> when the offer has no ribbon.</value>
    [JsonPropertyName("discountRibbonText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DiscountRibbonText { get; init; }

    /// <summary>Gets or sets the dynamic pricing tier the offer is sold at.</summary>
    /// <value>The <c>dynamicPricing</c> tier name, such as <c>DiamondPack5</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("dynamicPricing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DynamicPricing { get; init; }

    /// <summary>Gets or sets the dynamic pricing tier the offer was first configured with.</summary>
    /// <value>The <c>dynamicPricingOriginal</c> tier name; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("dynamicPricingOriginal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalDynamicPricing { get; init; }

    /// <summary>Gets or sets the extra diamonds the offer adds to its base value.</summary>
    /// <value>The <c>extraDiamondValue</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("extraDiamondValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ExtraDiamondValue { get; init; }

    /// <summary>Gets or sets the offer's place in the shop.</summary>
    /// <value>The <c>orderOverride</c> position; <see langword="null"/> when the shop orders the offer itself.</value>
    [JsonPropertyName("orderOverride")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ShopOrder { get; init; }

    /// <summary>Gets or sets the store package the offer was first configured with.</summary>
    /// <value>The <c>packageNameOriginal</c> package name, such as <c>com.supercell.soil.diamondpackage5</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("packageNameOriginal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalPackageName { get; init; }

    /// <summary>Gets or sets whether and how the offer is also listed in the Supercell Store.</summary>
    /// <value>The <c>SupercellStore</c> object; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("SupercellStore")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SupercellStoreListingDefinition? SupercellStore { get; init; }
}
