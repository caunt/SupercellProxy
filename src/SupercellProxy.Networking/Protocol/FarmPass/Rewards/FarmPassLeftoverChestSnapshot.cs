using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Rewards;

/// <summary>
/// The chest of unclaimed rewards a season with a bought pass leaves behind when the next season starts, saved as the Farm Pass
/// manager's <c>Chest</c>.
/// </summary>
public sealed record FarmPassLeftoverChestSnapshot
{
    /// <summary>Gets or sets the ended season's event.</summary>
    /// <value>The Chronos event id saved as <c>chronosEventId</c>.</value>
    [JsonPropertyName("chronosEventId")]
    public int ChronosEventId { get; init; }

    /// <summary>Gets or sets the rewards the chest holds.</summary>
    /// <value>The entries saved as <c>rewards</c>; empty when omitted.</value>
    [JsonPropertyName("rewards")]
    public ImmutableArray<FarmPassLeftoverChestEntrySnapshot> Rewards { get; init; } = [];
}
