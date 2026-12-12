using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events;

namespace SupercellProxy.Networking.Protocol.Orders;

/// <summary>Defines the seasonal production gate used by the truck goods pool.</summary>
public sealed record TruckSeasonalProductionEventDefinition
{
    /// <summary>Gets the seasonal-object type in the serialized event collection.</summary>
    public const int EventType = 29;

    /// <summary>Gets or sets the seasonal building data name.</summary>
    /// <value>Saved as <c>SeasonalObject</c>; the processing building row name whose seasonal goods may appear in truck orders while this event runs, or <see langword="null"/> when unset.</value>
    [JsonPropertyName("SeasonalObject")]
    public string? Building { get; init; }

    /// <summary>Gets or sets the participation level required by the seasonal object event.</summary>
    /// <value>Saved as <c>requirements</c>; holds the minimum experience level, or is <see langword="null"/> when the event sets none.</value>
    [JsonPropertyName("requirements")]
    public EventLevelRequirements? Requirements { get; init; }

    /// <summary>Gets or sets how long before event end seasonal orders stop being generated.</summary>
    /// <value>Whole minutes before the event's end time after which the building's seasonal goods are no longer added to new truck orders; 0 keeps them until the end.</value>
    public int StopSeasonalObjectMinutesBeforeEventEnd { get; init; }

    /// <summary>Gets or sets the seasonal goods converted when the event ends, beside the ones the building makes.</summary>
    /// <value>The <c>additionalSeasonalGoodsToConvertAtEventEnd</c> product names; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("additionalSeasonalGoodsToConvertAtEventEnd")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<string>? AdditionalGoodsToConvertAtEnd { get; init; }

    /// <summary>Gets or sets the product whose experience boat crates use during the event.</summary>
    /// <value>The <c>BoatCrateExpOverride</c> product name, such as <c>Mistletoe</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("BoatCrateExpOverride")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BoatCrateExperienceOverride { get; init; }

    /// <summary>Gets or sets the hints about where to get the seasonal ingredients.</summary>
    /// <value>The <c>ingredientHints</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("ingredientHints")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<SeasonalIngredientHintDefinition>? IngredientHints { get; init; }

    /// <summary>Gets or sets the text shown when the event ends and its goods are converted.</summary>
    /// <value>The <c>rewardText</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("rewardText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RewardText { get; init; }

    /// <summary>Gets or sets the title shown when the event ends and its goods are converted.</summary>
    /// <value>The <c>rewardTitle</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("rewardTitle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RewardTitle { get; init; }
}
