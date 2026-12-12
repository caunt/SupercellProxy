using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events;

namespace SupercellProxy.Networking.Protocol.Production;

/// <summary>The production-time change a live event of type 7 (buildings) or 34 (animal feed) makes.</summary>
public sealed record ProductionEventDefinition
{
    /// <summary>The live event type of a production-building event.</summary>
    public const int BuildingEventType = 7;

    /// <summary>The live event type of an animal-feed event.</summary>
    public const int AnimalFeedEventType = 34;

    /// <summary>Gets or sets the feed-mill time percentage.</summary>
    /// <value>The <c>animalFeedPercentTime</c> percentage of the normal time an animal feed takes; 0 when omitted.</value>
    [JsonPropertyName("animalFeedPercentTime")]
    public int AnimalFeedPercentTime { get; init; }

    /// <summary>Gets or sets the animal feeds the event speeds up.</summary>
    /// <value>The <c>animalFeeds</c> product names; <see langword="null"/> or empty when every feed is included.</value>
    [JsonPropertyName("animalFeeds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<string>? AnimalFeeds { get; init; }

    /// <summary>Gets or sets the production buildings the event speeds up.</summary>
    /// <value>The <c>buildings</c> building names; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("buildings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<string>? Buildings { get; init; }

    /// <summary>Gets or sets how many of the feeds one player gets the bonus for.</summary>
    /// <value>The <c>perPlayerAnimalFeedsLimit</c>; 0 when every listed feed is included.</value>
    [JsonPropertyName("perPlayerAnimalFeedsLimit")]
    public int PerPlayerAnimalFeedLimit { get; init; }

    /// <summary>Gets or sets how many of the buildings one player gets the bonus for.</summary>
    /// <value>The <c>perPlayerBuildingsLimit</c>; 0 when every listed building is included.</value>
    [JsonPropertyName("perPlayerBuildingsLimit")]
    public int PerPlayerBuildingLimit { get; init; }

    /// <summary>Gets or sets the building time percentage.</summary>
    /// <value>The <c>productionTimePercent</c> percentage of the normal time a product of an included building takes; 0 when omitted.</value>
    [JsonPropertyName("productionTimePercent")]
    public int ProductionTimePercent { get; init; }

    /// <summary>Gets or sets who the event is shown to.</summary>
    /// <value>The <c>requirements</c> object; <see langword="null"/> when the event has no level or reputation requirement.</value>
    [JsonPropertyName("requirements")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventLevelRequirements? Requirements { get; init; }
}
