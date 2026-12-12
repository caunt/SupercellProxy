using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Billing;

/// <summary>A purchase the store has started but the game has not delivered yet.</summary>
public sealed record PendingPurchaseSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the item bought.</summary>
    /// <value>The item's data id, saved as <c>DataId</c>.</value>
    [JsonPropertyName("DataId")]
    public int DataGlobalId { get; init; }

    /// <summary>Gets or sets the live event the purchase belongs to.</summary>
    /// <value>The event id saved as <c>EventId</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("EventId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EventId { get; init; }

    /// <summary>Gets or sets the variant of the live event the purchase belongs to.</summary>
    /// <value>The variant id saved as <c>VariantId</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("VariantId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? VariantId { get; init; }

    /// <summary>Gets or sets when the purchase started.</summary>
    /// <value>Seconds saved as <c>StartTime</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("StartTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? StartTime { get; init; }

    /// <summary>Gets or sets when the store's receipt arrived.</summary>
    /// <value>Seconds saved as <c>ReceiptTime</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("ReceiptTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ReceiptTime { get; init; }

    /// <summary>Gets or sets how many receipts arrived for the purchase.</summary>
    /// <value>The count saved as <c>ReceiptCount</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("ReceiptCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ReceiptCount { get; init; }

    /// <summary>Gets or sets where in the game the purchase was started.</summary>
    /// <value>The origin saved as <c>Origin</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Origin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Origin { get; init; }

    /// <summary>Gets or sets the Farm Pass purchase the item is.</summary>
    /// <value>The purchase kind saved as <c>FarmPassPurchase</c>; -1 for other items, <see langword="null"/> when not saved.</value>
    [JsonPropertyName("FarmPassPurchase")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FarmPassPurchase { get; init; }

    /// <summary>Gets or sets the feature the purchase was started from, for analytics.</summary>
    /// <value>The name saved as <c>UiFeature</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("UiFeature")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InterfaceFeature { get; init; }

    /// <summary>Gets or sets the action that started the purchase, for analytics.</summary>
    /// <value>The name saved as <c>UiAction</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("UiAction")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InterfaceAction { get; init; }

    /// <summary>Gets or sets the screen the purchase was started from, for analytics.</summary>
    /// <value>The name saved as <c>UiSource</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("UiSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InterfaceSource { get; init; }
}
