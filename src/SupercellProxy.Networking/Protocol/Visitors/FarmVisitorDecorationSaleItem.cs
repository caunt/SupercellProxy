using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors;

/// <summary>One decoration a yard-sale visitor may ask for.</summary>
public sealed record FarmVisitorDecorationSaleItem
{
    /// <summary>Gets or sets how many of the decoration the visitor asks for.</summary>
    /// <value>A positive count of the same decoration, such as 3 or 15, written as the entry's <c>amount</c>.</value>
    [JsonPropertyName("amount")]
    public int Amount { get; init; }

    /// <summary>Gets or sets the name of the decoration asked for.</summary>
    /// <value>The decoration's row name in the decorations table, such as "Empty Well", written as the entry's <c>data</c>.</value>
    [JsonPropertyName("data")]
    public string DataName { get; init; } = string.Empty;

    /// <summary>Gets or sets how much of the payment resource the visitor pays.</summary>
    /// <value>The whole amount paid for all <see cref="Amount"/> decorations together, such as 1000 coins, written as <c>paymentObjectAmount</c>.</value>
    [JsonPropertyName("paymentObjectAmount")]
    public int PaymentAmount { get; init; }

    /// <summary>Gets or sets the name of the resource the visitor pays with, such as Cash.</summary>
    /// <value>A row name of a resource table, written as <c>paymentObject</c>; empty when the entry omits it.</value>
    [JsonPropertyName("paymentObject")]
    public string PaymentName { get; init; } = string.Empty;
}
