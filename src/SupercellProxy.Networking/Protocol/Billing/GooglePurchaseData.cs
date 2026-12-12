using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Billing;

/// <summary>The purchase Google Play signed, as the JSON of a Google Play receipt holds it.</summary>
public sealed record GooglePurchaseData
{
    /// <summary>Gets or sets whether the app has already confirmed the purchase to Google Play.</summary>
    /// <value>The <c>acknowledged</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("acknowledged")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Acknowledged { get; init; }

    /// <summary>Gets or sets the account id the game attached to the purchase in hashed form.</summary>
    /// <value>The <c>obfuscatedAccountId</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("obfuscatedAccountId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ObfuscatedAccountId { get; init; }

    /// <summary>Gets or sets the Google Play order the purchase belongs to.</summary>
    /// <value>The <c>orderId</c>, starting with <c>GPA.</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("orderId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OrderId { get; init; }

    /// <summary>Gets or sets the app the purchase was made in.</summary>
    /// <value>The <c>packageName</c>, <c>com.supercell.hayday</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("packageName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PackageName { get; init; }

    /// <summary>Gets or sets the store product bought.</summary>
    /// <value>The <c>productId</c>, such as <c>com.supercell.soil.bundle_029</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("productId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProductId { get; init; }

    /// <summary>Gets or sets whether the purchase went through.</summary>
    /// <value>The <c>purchaseState</c>: 0 for purchased, 1 for cancelled, 2 for pending; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("purchaseState")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PurchaseState { get; init; }

    /// <summary>Gets or sets when the purchase was made.</summary>
    /// <value>The <c>purchaseTime</c> in Unix milliseconds; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("purchaseTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? PurchaseTime { get; init; }

    /// <summary>Gets or sets the token Google Play identifies the purchase by when it is checked or consumed.</summary>
    /// <value>The <c>purchaseToken</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("purchaseToken")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PurchaseToken { get; init; }

    /// <summary>Gets or sets how many of the product were bought at once.</summary>
    /// <value>The <c>quantity</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("quantity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Quantity { get; init; }
}
