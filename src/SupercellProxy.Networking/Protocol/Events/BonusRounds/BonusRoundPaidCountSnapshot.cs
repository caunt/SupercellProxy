using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>How many continues were bought in one round of a bonus round.</summary>
/// <param name="Round">The 0-based round.</param>
/// <param name="Count">The continues bought in it.</param>
public sealed record BonusRoundPaidCountSnapshot([property: JsonPropertyName("Round")] int Round, [property: JsonPropertyName("Count")] int Count);
