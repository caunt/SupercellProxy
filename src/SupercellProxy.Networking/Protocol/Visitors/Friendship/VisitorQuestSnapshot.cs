using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Visitors.Friendship;

/// <summary>A visitor's People Quest V2 quest as saved in the friendship book; unrecognised keys such as <c>exp</c> are retained.</summary>
public sealed record VisitorQuestSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the analytics order id native gave the quest.</summary>
    /// <value>The id saved as <c>analyticsOrderId</c>; 0 until one is handed out.</value>
    [JsonPropertyName("analyticsOrderId")]
    public long AnalyticsOrderId { get; init; }

    /// <summary>Gets or sets whether the player has seen the quest's window.</summary>
    /// <value><see langword="true"/> if the save holds <c>analyticsSeen</c> set, which native writes when the quest window first opens; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("analyticsSeen")]
    public bool AnalyticsSeen { get; init; }
}
