using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>A crate on the County Fair board (native crate, load 0x1005fdb1c).</summary>
public sealed record CountyFairCrateSnapshot
{
    /// <summary>Gets or sets the goods the crate asks for.</summary>
    /// <value>A goods row global id, saved as <c>data</c>.</value>
    [JsonPropertyName("data")]
    public int Data { get; init; }

    /// <summary>Gets or sets how many of the goods fill the crate.</summary>
    /// <value>The <c>amount</c> of goods.</value>
    [JsonPropertyName("amount")]
    public int Amount { get; init; }

    /// <summary>Gets or sets when a trashed crate comes back.</summary>
    /// <value>Unix seconds, saved as <c>timestamp</c>; 0 for a crate that can be filled.</value>
    [JsonPropertyName("timestamp")]
    public int Timestamp { get; init; }

    /// <summary>Gets or sets whether the crate is a hard one.</summary>
    /// <value><see langword="true"/> if the saved <c>hardCrate</c> flag marks a hard crate; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("hardCrate")]
    public bool HardCrate { get; init; }

    /// <summary>Gets or sets whether filling the crate gives a lucky bonus ticket.</summary>
    /// <value><see langword="true"/> if the saved <c>visibleLuckyBonus</c> flag marks a lucky crate; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("visibleLuckyBonus")]
    public bool VisibleLuckyBonus { get; init; }
}
