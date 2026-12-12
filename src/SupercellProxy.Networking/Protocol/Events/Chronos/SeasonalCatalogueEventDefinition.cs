using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Chronos;

/// <summary>The seasonal catalogue a live event of type 36 opens: its gifts and texts.</summary>
public sealed record SeasonalCatalogueEventDefinition
{
    /// <summary>The live event type of a seasonal catalogue.</summary>
    public const int EventType = 36;

    /// <summary>Gets or sets the text of the claim button.</summary>
    /// <value>The <c>claimText</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("claimText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ClaimText { get; init; }

    /// <summary>Gets or sets the catalogue's custom art.</summary>
    /// <value>The <c>CustomUI</c> asset; <see langword="null"/> when the catalogue uses the default art.</value>
    [JsonPropertyName("CustomUI")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? CustomArt { get; init; }

    /// <summary>Gets or sets the icon the catalogue draws on its gifts.</summary>
    /// <value>The <c>GiftIconExportName</c>, such as <c>icon_gift_box_exclusive_01</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("GiftIconExportName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GiftIconExportName { get; init; }

    /// <summary>Gets or sets the object a bought gift arrives in.</summary>
    /// <value>The <c>GiftObject</c> name, such as <c>SmallPresent</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("GiftObject")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GiftObject { get; init; }

    /// <summary>Gets or sets what the catalogue sells, each with its price and the days it can be bought on.</summary>
    /// <value>The <c>Gifts</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Gifts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<SeasonalCatalogueGiftDefinition>? Gifts { get; init; }

    /// <summary>Gets or sets the text about converting what is left when the catalogue ends.</summary>
    /// <value>The <c>infoConvert</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("infoConvert")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ConversionText { get; init; }

    /// <summary>Gets or sets the text about earning the currency.</summary>
    /// <value>The <c>infoGet</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("infoGet")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EarningText { get; init; }

    /// <summary>Gets or sets the catalogue's main info text.</summary>
    /// <value>The <c>infoMain</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("infoMain")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MainText { get; init; }

    /// <summary>Gets or sets the text about the catalogue's time limit.</summary>
    /// <value>The <c>infoTimeLimit</c> text or text key; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("infoTimeLimit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TimeLimitText { get; init; }

    /// <summary>Gets or sets the text about spending the currency.</summary>
    /// <value>The <c>infoUse</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("infoUse")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SpendingText { get; init; }
}
