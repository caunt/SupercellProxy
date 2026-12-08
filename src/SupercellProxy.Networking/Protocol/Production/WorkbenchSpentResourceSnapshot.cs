using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Production;

/// <summary>How much of one workbench material the player has spent on perks.</summary>
/// <param name="MaterialGlobalId">The workbench material's global id, saved as <c>ID</c>.</param>
/// <param name="Value">The total amount spent.</param>
public sealed record WorkbenchSpentResourceSnapshot([property: JsonPropertyName("ID")] int MaterialGlobalId, int Value);
