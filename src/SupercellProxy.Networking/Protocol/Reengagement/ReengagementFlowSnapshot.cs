using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Reengagement;

/// <summary>
/// Saved state of the welcome-back flow shown to players who return after a long break.
/// </summary>
public sealed record ReengagementFlowSnapshot
{
    /// <summary>
    /// Gets or sets the coins the welcome-back flow gives the returning player.
    /// </summary>
    /// <value>The coin amount saved under <c>coinReward</c>; 0 when the save omits the key.</value>
    [JsonPropertyName("coinReward")]
    public int CoinReward { get; init; }

    /// <summary>
    /// Gets or sets the diamonds the welcome-back flow gives the returning player.
    /// </summary>
    /// <value>The diamond amount saved under <c>diamondReward</c>; 0 when the save omits the key.</value>
    [JsonPropertyName("diamondReward")]
    public int DiamondReward { get; init; }

    /// <summary>Gets or sets the step saved under <c>uiStep</c>, the 1-based row of the re-engagement step table: 1–3 the welcome screens, 4 the order board, 5 Farm Pass, 6 thumbs up, 7 rewards, 8 visitors, 9 Tom, 10 forest clearing, 11 the chain event; 0 when the key is missing.</summary>
    /// <value>The step number saved under <c>uiStep</c>, 0 when the key is missing; which number stands for which screen is not yet identified.</value>
    [JsonPropertyName("uiStep")]
    public int CurrentStep { get; init; }
}
