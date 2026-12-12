using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Reports;

/// <summary>One player whose design the player has reported, saved as the two halves of the 64-bit avatar id.</summary>
/// <param name="AvatarIdHigh">The high 32 bits of the avatar id, saved as <c>_hi</c>.</param>
/// <param name="AvatarIdLow">The low 32 bits of the avatar id, saved as <c>_lo</c>.</param>
public sealed record ReportedAvatarSnapshot([property: JsonPropertyName("_hi")] int AvatarIdHigh, [property: JsonPropertyName("_lo")] int AvatarIdLow);
