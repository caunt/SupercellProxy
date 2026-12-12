using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Inventory.Revocations;

/// <summary>Items the server took back, kept until the player has been told.</summary>
public sealed record RevokeNotificationRecordSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the items taken back.</summary>
    /// <value>Item data ids saved as <c>Items</c>, paired by index with <see cref="Amounts"/>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Items")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? Items { get; init; }

    /// <summary>Gets or sets how many of each item were taken back.</summary>
    /// <value>Amounts saved as <c>Amounts</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Amounts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? Amounts { get; init; }

    /// <summary>Gets or sets when the items were taken back.</summary>
    /// <value>Seconds saved as <c>DateSeconds</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("DateSeconds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DateSeconds { get; init; }
}
