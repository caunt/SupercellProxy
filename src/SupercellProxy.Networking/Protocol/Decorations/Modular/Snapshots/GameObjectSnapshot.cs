using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.GameObjects;

public sealed partial record GameObjectSnapshot
{
    /// <summary>Gets or sets the options chosen on a modular decoration, in the order they were chosen.</summary>
    /// <value>Modular option data ids (table 237), saved as <c>SelectedOptions</c>; <see langword="null"/> when none were chosen.</value>
    [JsonPropertyName("SelectedOptions")]
    public ImmutableArray<int>? SelectedOptions { get; init; }

    /// <summary>Gets or sets the price group a modular decoration's upgrades are paid from.</summary>
    /// <value>A modular decoration price row id (table 242), saved as <c>Price</c>; its line at the decoration's rank prices the next
    /// upgrade. <see langword="null"/> on every other object.</value>
    [JsonPropertyName("Price")]
    public int? ModularPriceGlobalId { get; init; }

    /// <summary>Gets or sets the modular decoration's place in the avatar's modular decoration list.</summary>
    /// <value>An index into <c>ModularDecoManager.Decos</c>, saved as <c>MDID</c>; -1 or <see langword="null"/> for none.</value>
    [JsonPropertyName("MDID")]
    public int? ModularDecorationIndex { get; init; }
}
