using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>One bonus round (native LogicBonusRound, load 0x100453728); only its id is typed, the round's slots are kept as saved.</summary>
public sealed record BonusRoundSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the round's id in its manager.</summary>
    /// <value>The <c>Key</c>.</value>
    [JsonPropertyName("Key")]
    public int Key { get; init; }
}
