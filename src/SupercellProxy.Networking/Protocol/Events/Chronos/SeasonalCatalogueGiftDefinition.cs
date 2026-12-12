using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Chronos;

/// <summary>One gift of a seasonal catalogue: what it gives, what it costs and the days it can be bought on.</summary>
public sealed record SeasonalCatalogueGiftDefinition
{
    /// <summary>Gets or sets the last day the gift can be bought.</summary>
    /// <value>The <c>endDayIndex</c>, counted from the first day of the catalogue.</value>
    [JsonPropertyName("endDayIndex")]
    public int EndDayIndex { get; init; }

    /// <summary>Gets or sets the diamond price of the gift after its days have passed.</summary>
    /// <value>The <c>expiredDiamondPrice</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("expiredDiamondPrice")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ExpiredDiamondPrice { get; init; }

    /// <summary>Gets or sets how many times the fallback gift can be bought.</summary>
    /// <value>The <c>fallbackNumTimesPurchaseable</c>; <see langword="null"/> when the gift has no fallback.</value>
    [JsonPropertyName("fallbackNumTimesPurchaseable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FallbackPurchaseLimit { get; init; }

    /// <summary>Gets or sets the price of the fallback gift.</summary>
    /// <value>The <c>fallbackPriceAmount</c>; <see langword="null"/> when the gift has no fallback.</value>
    [JsonPropertyName("fallbackPriceAmount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FallbackPriceAmount { get; init; }

    /// <summary>Gets or sets what the fallback gift is paid with.</summary>
    /// <value>The <c>fallbackPriceData</c> item name, such as a seasonal currency; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("fallbackPriceData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FallbackPriceItem { get; init; }

    /// <summary>Gets or sets the fallback gift, given when the player already owns the gift.</summary>
    /// <value>The <c>fallbackReward</c> item name; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("fallbackReward")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FallbackReward { get; init; }

    /// <summary>Gets or sets the amount of the fallback gift.</summary>
    /// <value>The <c>fallbackRewardAmount</c>; <see langword="null"/> when the gift has no fallback.</value>
    [JsonPropertyName("fallbackRewardAmount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FallbackRewardAmount { get; init; }

    /// <summary>Gets or sets how many times the gift can be bought.</summary>
    /// <value>The <c>numTimesPurchaseable</c>.</value>
    [JsonPropertyName("numTimesPurchaseable")]
    public int PurchaseLimit { get; init; }

    /// <summary>Gets or sets the gift's price.</summary>
    /// <value>The <c>priceAmount</c>.</value>
    [JsonPropertyName("priceAmount")]
    public int PriceAmount { get; init; }

    /// <summary>Gets or sets what the gift is paid with.</summary>
    /// <value>The <c>priceData</c> item name, such as <c>SeasonalCurrency7</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("priceData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PriceItem { get; init; }

    /// <summary>Gets or sets the gift.</summary>
    /// <value>The <c>reward</c> item name; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("reward")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reward { get; init; }

    /// <summary>Gets or sets the amount of the gift.</summary>
    /// <value>The <c>rewardAmount</c>.</value>
    [JsonPropertyName("rewardAmount")]
    public int RewardAmount { get; init; }

    /// <summary>Gets or sets the first day the gift can be bought.</summary>
    /// <value>The <c>startDayIndex</c>, counted from the first day of the catalogue.</value>
    [JsonPropertyName("startDayIndex")]
    public int StartDayIndex { get; init; }
}
