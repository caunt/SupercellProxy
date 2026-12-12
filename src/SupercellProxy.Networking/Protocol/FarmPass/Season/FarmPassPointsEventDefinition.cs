using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>The Farm Pass points bonus a live event of type 31 gives.</summary>
public sealed record FarmPassPointsEventDefinition
{
    /// <summary>The live event type of a Farm Pass points bonus.</summary>
    public const int EventType = 31;

    /// <summary>Gets or sets the points percentage the event pays.</summary>
    /// <value>The <c>bonusPoints</c> percentage, such as 200 for double points; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("bonusPoints")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? BonusPointsPercentage { get; init; }
}
