using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.MapGame;

/// <summary>Saved progress of the Valley's themed tasks.</summary>
public sealed record MapGameThemedTasksSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the day index the themed task state belongs to.</summary>
    /// <value>The day number the saved themed task progress was made on; 0 by default when not saved.</value>
    [JsonPropertyName("CurrentDayIndex")]
    public int CurrentDayIndex { get; init; }

    /// <summary>Gets or sets how many chickens the player has collected for the themed tasks.</summary>
    /// <value>The count saved as <c>CollectedChickenCount</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("CollectedChickenCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CollectedChickenCount { get; init; }

    /// <summary>Gets or sets how many sanctuary animals the player has delivered for the themed tasks.</summary>
    /// <value>The count saved as <c>DeliveredSanctuaryAnimalCount</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("DeliveredSanctuaryAnimalCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DeliveredSanctuaryAnimalCount { get; init; }
}
