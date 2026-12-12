using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.GameObjects;

public sealed partial record GameObjectSnapshot
{
    /// <summary>Gets or sets the visitor order's number for analytics.</summary>
    /// <value>The number saved as <c>AnalyticsOrderId</c>; <see langword="null"/> for objects other than a visitor.</value>
    [JsonPropertyName("AnalyticsOrderId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? AnalyticsOrderId { get; init; }

    /// <summary>Gets or sets a value indicating whether the visitor brings a friend quest.</summary>
    /// <value><see langword="true"/> when set, saved as <c>UsesFriendQuest</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("UsesFriendQuest")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UsesFriendQuest { get; init; }
}
