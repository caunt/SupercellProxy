using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Chronos.Leaderboards;

/// <summary>One reward of a live event and how many of it the player gets.</summary>
/// <param name="DataGlobalId">The reward's data id, saved as <c>ID</c>.</param>
/// <param name="Value">How many of the reward the player gets.</param>
public sealed record EventRewardAmountSnapshot([property: JsonPropertyName("ID")] int DataGlobalId, int Value);
