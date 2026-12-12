using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Settings;

/// <summary>One kind of obstacle placed on a design festival canvas.</summary>
public sealed record DecorationEventObstacleDefinition
{
    /// <summary>Gets or sets which obstacle is placed on the canvas before the player starts decorating.</summary>
    /// <value>The <c>obstacle</c> name, such as <c>fir_big_01</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("obstacle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Obstacle { get; init; }

    /// <summary>Gets or sets how many of the obstacle are placed.</summary>
    /// <value>The <c>quantity</c>.</value>
    [JsonPropertyName("quantity")]
    public int Quantity { get; init; }
}
