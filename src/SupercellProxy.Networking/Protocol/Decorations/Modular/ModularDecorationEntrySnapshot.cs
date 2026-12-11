using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Decorations.Modular;

/// <summary>The avatar's copy of one modular decoration, kept while it is placed and while it waits in storage.</summary>
public sealed record ModularDecorationEntrySnapshot
{
    /// <summary>Gets or sets the decoration's upgrade rank.</summary>
    /// <value>How many upgrades the decoration has had, saved as <c>Rank</c>.</value>
    public int Rank { get; init; }

    /// <summary>Gets or sets the options chosen on the decoration, in the order they were chosen.</summary>
    /// <value>Modular option data ids (table 237); <see langword="null"/> when none were chosen.</value>
    public ImmutableArray<int>? SelectedOptions { get; init; }

    /// <summary>Gets or sets the price group the decoration's upgrades are paid from.</summary>
    /// <value>A modular decoration price row id (table 242), saved as <c>Price</c>; <see langword="null"/> when the entry has none.</value>
    [JsonPropertyName("Price")]
    public int? PriceGlobalId { get; init; }

    /// <summary>Gets or sets the entry's own place in the list.</summary>
    /// <value>The index the decoration's <c>MDID</c> points at.</value>
    [JsonPropertyName("MDID")]
    public int Index { get; init; }

    /// <summary>Gets or sets which modular decoration this is.</summary>
    /// <value>A modular decoration data id (table 236), saved as <c>Data</c>.</value>
    [JsonPropertyName("Data")]
    public int DataGlobalId { get; init; }

    /// <summary>Gets or sets the game mode the decoration is placed in.</summary>
    /// <value>The game mode of the area that shows it, saved as <c>Placed</c>; <see langword="null"/> while it is in storage.</value>
    [JsonPropertyName("Placed")]
    public int? PlacedGameMode { get; init; }
}
