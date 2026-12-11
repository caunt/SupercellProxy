using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>One web report about a subscription month: a purchase, a refund or a cancellation.</summary>
public sealed record SubscriptionMessageSnapshot
{
    /// <summary>Gets or sets what the report was.</summary>
    /// <value>0 a purchase, 1 a refund, 2 a cancellation; saved as <c>EventType</c>.</value>
    [JsonPropertyName("EventType")]
    public int Kind { get; init; }

    /// <summary>Gets or sets the web purchase the report is about.</summary>
    /// <value>The purchase id, saved as <c>PurchaseId</c>; <see langword="null"/> when the save omits it.</value>
    public string? PurchaseId { get; init; }

    /// <summary>Gets or sets the subscription product of a purchase.</summary>
    /// <value>The product type, saved as <c>ProductType</c>; -1 for none.</value>
    public int ProductType { get; init; } = -1;
}
