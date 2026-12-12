using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events;

namespace SupercellProxy.Networking.Protocol.MiniPass;

/// <summary>Saved event configuration of a Mini Pass.</summary>
public sealed record MiniPassEventConfigurationSnapshot
{
    /// <summary>Gets or sets the presentation settings the live event gave the pass.</summary>
    /// <value>Saved as <c>UI</c>; holds the displayed title, or is <see langword="null"/> when the event supplied none.</value>
    [JsonPropertyName("UI")]
    public MiniPassEventInterfaceSnapshot? Interface { get; init; }

    /// <summary>Gets or sets the Mini Pass data row name.</summary>
    /// <value>Saved as <c>passType</c>; the name of the Mini Pass table row the event selects, or <see langword="null"/> when absent.</value>
    [JsonPropertyName("passType")]
    public string? PassType { get; init; }

    /// <summary>Gets or sets how long the pass runs for the player once started.</summary>
    /// <value>Seconds saved as <c>personalDuration</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("personalDuration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PersonalDuration { get; init; }

    /// <summary>Gets or sets the seed the pass's random choices start from.</summary>
    /// <value>The seed saved as <c>propRandomSeed</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("propRandomSeed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RandomSeed { get; init; }

    /// <summary>Gets or sets the HUD theme art of the pass.</summary>
    /// <value>The <c>ThemeFile</c> asset; <see langword="null"/> when the pass uses the built-in theme.</value>
    [JsonPropertyName("ThemeFile")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? ThemeFile { get; init; }
}
