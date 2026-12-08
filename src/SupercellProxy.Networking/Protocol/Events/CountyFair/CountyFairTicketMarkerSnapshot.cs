using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>A ribbon threshold of one County Fair day that gives a lucky bonus ticket (native marker, load 0x1005fef00).</summary>
public sealed record CountyFairTicketMarkerSnapshot
{
    /// <summary>Gets or sets the ribbons the day needs for the ticket.</summary>
    /// <value>The <c>ribbonThreshold</c>.</value>
    [JsonPropertyName("ribbonThreshold")]
    public int RibbonThreshold { get; init; }

    /// <summary>Gets or sets whether the ticket was given.</summary>
    /// <value><see langword="true"/> if the saved <c>claimed</c> flag marks it given; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("claimed")]
    public bool Claimed { get; init; }
}
