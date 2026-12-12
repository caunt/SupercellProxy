using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>The store packages a Farm Pass season is sold as.</summary>
public sealed record FarmPassShopOfferDefinition
{
    /// <summary>Gets or sets whether the season is a test run.</summary>
    /// <value>The <c>isTestRun</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("isTestRun")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? TestRun { get; init; }

    /// <summary>Gets or sets the package of the first pass.</summary>
    /// <value>The <c>packageName</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("packageName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PackageName { get; init; }

    /// <summary>Gets or sets the package of the second pass.</summary>
    /// <value>The <c>packageName2</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("packageName2")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SecondPackageName { get; init; }

    /// <summary>Gets or sets the package of the second and third passes together.</summary>
    /// <value>The <c>packageName2_3</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("packageName2_3")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SecondAndThirdPackageName { get; init; }

    /// <summary>Gets or sets the package of the third pass.</summary>
    /// <value>The <c>packageName3</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("packageName3")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ThirdPackageName { get; init; }

    /// <summary>Gets or sets the package of all passes together.</summary>
    /// <value>The <c>packageNameAll</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("packageNameAll")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AllPackageName { get; init; }

    /// <summary>Gets or sets whether the store uses regional prices.</summary>
    /// <value>The <c>useRegionalPricing</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("useRegionalPricing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? RegionalPricing { get; init; }
}
