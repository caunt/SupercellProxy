using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>
/// The County Fair's lucky bonus settings (native loader 0x1005fd644): a type name and an object of that name; the ticket sources of an
/// enabled bonus are kept as saved.
/// </summary>
public sealed record CountyFairLuckyBonusDefinition : ExtensibleDocument
{
    /// <summary>The type of a bonus that gives no tickets.</summary>
    public const string DisabledType = "Disabled";

    /// <summary>Gets or sets the bonus type.</summary>
    /// <value>The <c>Type</c>, such as <c>Disabled</c>.</value>
    [JsonPropertyName("Type")]
    public string? Type { get; init; }
}
