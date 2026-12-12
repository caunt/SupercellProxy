using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Mail;

/// <summary>One package the postman holds for the player until it is collected.</summary>
public sealed record PostmanDeliverySnapshot
{
    /// <summary>Gets or sets the package letter's title.</summary>
    /// <value>The title saved as <c>title</c>; <see langword="null"/> when the package has none.</value>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>Gets or sets the package letter's text.</summary>
    /// <value>The text saved as <c>text</c>; <see langword="null"/> when the package has none.</value>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Gets or sets the live event that sent the package.</summary>
    /// <value>The event's id, saved as <c>chronosEventId</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("chronosEventId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EventId { get; init; }

    /// <summary>Gets or sets the variant of the live event that sent the package.</summary>
    /// <value>The variant's id, saved as <c>chronosVariantId</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("chronosVariantId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EventVariantId { get; init; }

    /// <summary>Gets or sets why the package was sent.</summary>
    /// <value>The reward reason code, saved as <c>customTag</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("customTag")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RewardReason { get; init; }

    /// <summary>Gets or sets the items in the package.</summary>
    /// <value>Item data ids, saved as <c>dataGlobalIds</c> and paired by index with <see cref="Amounts"/>; <see langword="null"/> in the older one-item form.</value>
    [JsonPropertyName("dataGlobalIds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? DataGlobalIds { get; init; }

    /// <summary>Gets or sets how many of each item the package holds.</summary>
    /// <value>One amount per entry of <see cref="DataGlobalIds"/>, saved as <c>amounts</c>; <see langword="null"/> in the older one-item form.</value>
    [JsonPropertyName("amounts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? Amounts { get; init; }

    /// <summary>Gets or sets the package's item in the older one-item form.</summary>
    /// <value>The item's data id, saved as <c>data</c>; <see langword="null"/> when the package uses <see cref="DataGlobalIds"/>.</value>
    [JsonPropertyName("data")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DataGlobalId { get; init; }

    /// <summary>Gets or sets how many of the item the package holds in the older one-item form.</summary>
    /// <value>The amount saved as <c>amount</c>; <see langword="null"/> when the package uses <see cref="Amounts"/>.</value>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Amount { get; init; }
}
