using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Fishing;

/// <summary>The saved state of native's fishing experience manager (<c>LogicFishingXpManager</c>), which release 1.74.99 added.</summary>
public sealed record FishingExperienceSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the manager's save version.</summary>
    /// <value>1 once native has set the manager up; 0 when the save has no version yet, which native fixes on the next load.</value>
    [JsonPropertyName("version")]
    public int Version { get; init; }

    /// <summary>Gets or sets where the one-time conversion of earlier fishing progress into fishing experience stands.</summary>
    /// <value>
    /// 1 when the player had caught no fish before release 1.74.99 (nothing to convert), 2 while the conversion can be claimed, 3 once it was
    /// claimed and 4 once its closing tutorial finished.
    /// </value>
    [JsonPropertyName("state")]
    public int State { get; init; }
}
