using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair.LuckyBonus;

/// <summary>The settings of an enabled County Fair lucky bonus.</summary>
public sealed record CountyFairLuckyBonusSettings
{
    /// <summary>Gets or sets where the lucky bonus tickets come from.</summary>
    /// <value>The <c>TicketSource</c> object; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("TicketSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CountyFairTicketSourceDefinition? TicketSource { get; init; }
}
