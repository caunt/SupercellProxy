using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.CountyFair.LuckyBonus;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>
/// The County Fair's lucky bonus settings (native loader 0x1005fd644): a type name, <c>Enabled</c> or <c>Disabled</c>, and an object of that
/// name.
/// </summary>
public sealed record CountyFairLuckyBonusDefinition
{
    /// <summary>The type of a bonus that gives no tickets.</summary>
    public const string DisabledType = "Disabled";

    /// <summary>Gets or sets the bonus type.</summary>
    /// <value>The <c>Type</c>, such as <c>Disabled</c>.</value>
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>Gets or sets the settings of an enabled bonus.</summary>
    /// <value>The <c>Enabled</c> object; <see langword="null"/> when the bonus is disabled.</value>
    [JsonPropertyName("Enabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CountyFairLuckyBonusSettings? Enabled { get; init; }

    /// <summary>Gets or sets the empty object of a disabled bonus.</summary>
    /// <value>The <c>Disabled</c> object; <see langword="null"/> when the bonus is enabled.</value>
    [JsonPropertyName("Disabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventEmptySettings? Disabled { get; init; }
}
