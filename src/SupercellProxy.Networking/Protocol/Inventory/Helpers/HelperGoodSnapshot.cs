using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Inventory.Helpers;

/// <summary>One good a hired helper holds in its own storage.</summary>
/// <param name="GoodGlobalId">The good's data id, saved as <c>ID</c>.</param>
/// <param name="Value">How many of the good the helper holds.</param>
public sealed record HelperGoodSnapshot([property: JsonPropertyName("ID")] int GoodGlobalId, int Value);
