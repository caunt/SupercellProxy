using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Events;

/// <summary>One donation basket of a Farm Together event: the goods it accepts and how often it is picked.</summary>
public sealed record FarmTogetherBasketDefinition
{
    /// <summary>Gets or sets the first good the basket accepts.</summary>
    /// <value>The <c>good1</c> product name; <see langword="null"/> or empty when the column is unused.</value>
    [JsonPropertyName("good1")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Good1 { get; init; }

    /// <summary>Gets or sets the second good the basket accepts.</summary>
    /// <value>The <c>good2</c> product name; <see langword="null"/> or empty when the column is unused.</value>
    [JsonPropertyName("good2")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Good2 { get; init; }

    /// <summary>Gets or sets the third good the basket accepts.</summary>
    /// <value>The <c>good3</c> product name; <see langword="null"/> or empty when the column is unused.</value>
    [JsonPropertyName("good3")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Good3 { get; init; }

    /// <summary>Gets or sets the fourth good the basket accepts.</summary>
    /// <value>The <c>good4</c> product name; <see langword="null"/> or empty when the column is unused.</value>
    [JsonPropertyName("good4")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Good4 { get; init; }

    /// <summary>Gets or sets the fifth good the basket accepts.</summary>
    /// <value>The <c>good5</c> product name; <see langword="null"/> or empty when the column is unused.</value>
    [JsonPropertyName("good5")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Good5 { get; init; }

    /// <summary>Gets or sets the sixth good the basket accepts.</summary>
    /// <value>The <c>good6</c> product name; <see langword="null"/> or empty when the column is unused.</value>
    [JsonPropertyName("good6")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Good6 { get; init; }

    /// <summary>Gets or sets the basket's id.</summary>
    /// <value>The <c>id</c>, which the player's Farm Together state saves as <c>BasketId</c>; empty by default.</value>
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    /// <summary>Gets or sets the basket's weight in the daily pick.</summary>
    /// <value>The <c>weight</c>; 0 keeps the basket from being picked.</value>
    [JsonPropertyName("weight")]
    public int Weight { get; init; }
}
