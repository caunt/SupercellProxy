using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events;

/// <summary>Identifies the seasonal currency configured by an event.</summary>
public sealed record EventSeasonalCurrencyDefinition
{
    /// <summary>Gets or sets the seasonal currencies table entry the event pays and charges in.</summary>
    /// <value>The row name from the seasonal currencies table, read from the <c>SeasonalCurrency</c> key, or <see langword="null"/> when the event has no seasonal currency.</value>
    [JsonPropertyName("SeasonalCurrency")]
    public string? Name { get; init; }

    /// <summary>Gets or sets the custom art of the currency.</summary>
    /// <value>The <c>customUI</c> asset; <see langword="null"/> when the currency uses built-in icons.</value>
    [JsonPropertyName("customUI")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? CustomArt { get; init; }

    /// <summary>Gets or sets the currency description.</summary>
    /// <value>The <c>description</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>Gets or sets the coins one unit of the currency is worth when the season converts it.</summary>
    /// <value>The <c>goldValue</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("goldValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CoinValue { get; init; }

    /// <summary>Gets or sets the large icon export of the currency.</summary>
    /// <value>The <c>iconBigExportName</c>, empty when the built-in icon is used; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("iconBigExportName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LargeIconExportName { get; init; }

    /// <summary>Gets or sets the icon export of the currency.</summary>
    /// <value>The <c>iconExportName</c>, empty when the built-in icon is used; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("iconExportName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconExportName { get; init; }

    /// <summary>Gets or sets the currency's display name.</summary>
    /// <value>The <c>name</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DisplayName { get; init; }

    /// <summary>Gets or sets the text shown when the season ends and the currency is converted.</summary>
    /// <value>The <c>rewardText</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("rewardText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RewardText { get; init; }

    /// <summary>Gets or sets the title shown when the season ends and the currency is converted.</summary>
    /// <value>The <c>rewardTitle</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("rewardTitle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RewardTitle { get; init; }
}
