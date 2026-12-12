using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Inventory.Revocations;

/// <summary>The notices of items the server took back that the player has not seen yet.</summary>
public sealed record RevokeNotificationManagerSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the notices.</summary>
    /// <value>One record per notice, saved as <c>Records</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Records")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<RevokeNotificationRecordSnapshot>? Records { get; init; }
}
