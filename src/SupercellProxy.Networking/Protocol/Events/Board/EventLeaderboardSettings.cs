using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Board;

/// <summary>A board event's leaderboard settings (native parser 0x1005d2694); only the bucket size is typed.</summary>
public sealed record EventLeaderboardSettings
{
    /// <summary>Gets or sets how many players share one leaderboard.</summary>
    /// <value>The <c>BucketSize</c>; a standing listing more top ranks than this is refused.</value>
    [JsonPropertyName("BucketSize")]
    public int BucketSize { get; init; }
}
