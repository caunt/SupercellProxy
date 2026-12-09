using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>A bonus-round card's reward as saved: its item and amount, or an id of 0 for a bomb.</summary>
/// <param name="DataGlobalId">The reward item's global id, saved as <c>ID</c>; 0 for a bomb.</param>
/// <param name="Value">How many of the item the card gives.</param>
public sealed record BonusRoundRewardSnapshot([property: JsonPropertyName("ID")] int DataGlobalId, int Value);
