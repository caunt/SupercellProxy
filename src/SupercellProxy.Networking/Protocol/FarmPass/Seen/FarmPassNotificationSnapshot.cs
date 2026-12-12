using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Seen;

/// <summary>One Farm Pass notification waiting to be shown or dismissed.</summary>
/// <param name="NotificationGlobalId">The notification's data id, saved as <c>ID</c>.</param>
/// <param name="Value">The value the notification carries.</param>
public sealed record FarmPassNotificationSnapshot([property: JsonPropertyName("ID")] int NotificationGlobalId, int Value);
