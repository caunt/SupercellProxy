using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Consumables;

/// <summary>The saved energy manager (native avatar +0x328): the regenerating energy and consumable rows and the consumables' seen marks.</summary>
public sealed record EnergyManagerSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets whether the consumables information popup has been shown.</summary>
    /// <value><see langword="true"/> if the save holds <c>ConsumablesInfoPopupSeen</c> set; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("ConsumablesInfoPopupSeen")]
    public bool InformationPopupSeen { get; init; }

    /// <summary>Gets or sets the consumable bundles the player has seen in the supply shed shop.</summary>
    /// <value>The bundle data ids saved as <c>SeenConsumableShopBundleIDs</c>; empty when the save has none.</value>
    [JsonPropertyName("SeenConsumableShopBundleIDs")]
    public ImmutableArray<int> SeenBundleGlobalIds { get; init; } = [];

    /// <summary>Gets or sets the saved state of each energy or consumable row.</summary>
    /// <value>One entry per row saved under <c>EnergyStates</c>; empty when the save has none.</value>
    [JsonPropertyName("EnergyStates")]
    public ImmutableArray<EnergyStateSnapshot> States { get; init; } = [];
}
