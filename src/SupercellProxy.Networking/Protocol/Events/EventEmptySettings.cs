namespace SupercellProxy.Networking.Protocol.Events;

/// <summary>
/// The empty object a live event gives under the name of a chosen type that needs no settings, such as <c>Disabled</c> for a switched-off
/// store listing or lucky bonus, or <c>CharacterPopup</c> for a dialogue line shown in the character pop-up.
/// </summary>
public sealed record EventEmptySettings;
