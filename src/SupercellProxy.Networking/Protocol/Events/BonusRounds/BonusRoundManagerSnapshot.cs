using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>The bonus rounds a County Fair, task event or Valley game holds (native LogicBonusRoundManager, load 0x100454d84).</summary>
public sealed record BonusRoundManagerSnapshot
{
    /// <summary>Gets or sets the rounds, each with its id.</summary>
    /// <value>The <c>BonusRounds</c> list.</value>
    [JsonPropertyName("BonusRounds")]
    public ImmutableArray<BonusRoundSnapshot> Rounds { get; init; } = [];
}
