using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Sanctuary;

/// <summary>One piece of a sanctuary puzzle in the older save form.</summary>
/// <param name="Index">The piece's position in the puzzle, saved as <c>i</c>.</param>
/// <param name="State">The piece's state, saved as <c>v</c>: 0 missing, 1 received but not placed, 2 placed.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SanctuaryPuzzlePieceSnapshot([property: JsonPropertyName("i")] int Index, [property: JsonPropertyName("v")] int State);
