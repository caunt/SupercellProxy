using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Boosters.FreshBeats;

namespace SupercellProxy.Networking.Protocol.Boosters;

/// <summary>Represents the decoded <c>BoosterManager</c> avatar-data document.</summary>
public sealed record BoosterManagerSnapshot
{
    /// <summary>Gets or sets the currently active Fresh Beats.</summary>
    /// <value>The running Fresh Beats with their countdowns, or <see langword="null"/> when the save has no <c>BeatList</c> object.</value>
    public BoosterListSnapshot? BeatList { get; init; }

    /// <summary>Gets or sets the Fresh Beats retained for later activation.</summary>
    /// <value>The stored Fresh Beat slots, or <see langword="null"/> when the save has no <c>BeatStorage</c> object.</value>
    public BoosterStorageSnapshot? BeatStorage { get; init; }

    /// <summary>Gets or sets the currently active boosters.</summary>
    /// <value>The running boosters with their countdowns, or <see langword="null"/> when the save has no <c>BoosterList</c> object.</value>
    public BoosterListSnapshot? BoosterList { get; init; }

    /// <summary>Gets or sets the boosters the player owns but has not activated.</summary>
    /// <value>The stored booster slots, or <see langword="null"/> when the save has no <c>BoosterStorage</c> object.</value>
    public BoosterStorageSnapshot? BoosterStorage { get; init; }

    /// <summary>Gets or sets the newly received boosters awaiting a storage decision.</summary>
    /// <value>The pending boosters the player must keep, swap or discard, or <see langword="null"/> when the save has no <c>PendingBoosters</c> object.</value>
    public PendingBoosterStorageSnapshot? PendingBoosters { get; init; }

    /// <summary>Gets or sets the selected filter tab of the booster screen.</summary>
    /// <value>The tab index saved as <c>boosterUIFilter</c>; 0 when the save has none.</value>
    [JsonPropertyName("boosterUIFilter")]
    public int ScreenFilter { get; init; }

    /// <summary>Gets or sets the boosters the player has thrown away.</summary>
    /// <value>A list in the same form as <see cref="BoosterList"/>, saved as <c>BoosterDeleted</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("BoosterDeleted")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BoosterListSnapshot? DeletedBoosters { get; init; }

    /// <summary>Gets or sets the fresh beats the player has thrown away.</summary>
    /// <value>A list in the same form as <see cref="BeatList"/>, saved as <c>BeatDeleted</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("BeatDeleted")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BoosterListSnapshot? DeletedBeats { get; init; }

    /// <summary>Gets or sets the progress toward the conditions that unlock boosters.</summary>
    /// <value>The progress saved as <c>Conditions</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Conditions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BoosterConditionsSnapshot? Conditions { get; init; }

    /// <summary>Gets or sets the replays of the animal fresh beat.</summary>
    /// <value>The replay state saved as <c>BeatReplayAnimal</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("BeatReplayAnimal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BeatReplaySnapshot? AnimalBeatReplay { get; init; }

    /// <summary>Gets or sets the replays of the field fresh beat.</summary>
    /// <value>The replay state saved as <c>BeatReplayField</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("BeatReplayField")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BeatReplaySnapshot? FieldBeatReplay { get; init; }

    /// <summary>Gets or sets the replays of the production fresh beat.</summary>
    /// <value>The replay state saved as <c>BeatReplayProd</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("BeatReplayProd")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BeatReplaySnapshot? ProductionBeatReplay { get; init; }
}
