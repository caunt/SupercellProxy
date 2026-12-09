using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>One scratch-card bonus round (native LogicBonusRound, load 0x100453728) with its id in the manager.</summary>
public sealed record BonusRoundSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the round's id in its manager.</summary>
    /// <value>The <c>Key</c>.</value>
    [JsonPropertyName("Key")]
    public int Key { get; init; }

    /// <summary>Gets or sets the round being played.</summary>
    /// <value>The 0-based <c>CurrentRound</c>, also the round's configuration row.</value>
    [JsonPropertyName("CurrentRound")]
    public int CurrentRound { get; init; }

    /// <summary>Gets or sets the bombs revealed when the last continue was bought.</summary>
    /// <value>The <c>BombsPaid</c> count.</value>
    [JsonPropertyName("BombsPaid")]
    public int BombsPaid { get; init; }

    /// <summary>Gets or sets the continues bought per round.</summary>
    /// <value>The <c>BombsPaidCount</c> list.</value>
    [JsonPropertyName("BombsPaidCount")]
    public ImmutableArray<BonusRoundPaidCountSnapshot> BombsPaidCount { get; init; } = [];

    /// <summary>Gets or sets every card of every round, in creation order.</summary>
    /// <value>The <c>Prizes</c> list.</value>
    [JsonPropertyName("Prizes")]
    public ImmutableArray<BonusRoundSlotSnapshot> Prizes { get; init; } = [];

    /// <summary>Gets or sets whether the bonus round was finished.</summary>
    /// <value><see langword="true"/> if the save marks it <c>Claimed</c>; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("Claimed")]
    public bool Claimed { get; init; }

    /// <summary>Gets or sets whether the next scratch is guaranteed a prize after a continue.</summary>
    /// <value><see langword="true"/> if the save sets <c>GuaranteedReward</c>; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("GuaranteedReward")]
    public bool GuaranteedReward { get; init; }
}
