using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Orders;

/// <summary>A hint telling the player where to get a seasonal ingredient.</summary>
public sealed record SeasonalIngredientHintDefinition
{
    /// <summary>Gets or sets the ingredient.</summary>
    /// <value>The <c>good</c> product name; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("good")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Good { get; init; }

    /// <summary>Gets or sets the hint text.</summary>
    /// <value>The <c>hint</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("hint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Hint { get; init; }
}
