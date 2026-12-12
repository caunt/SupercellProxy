using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.GameObjects;

public sealed partial record GameObjectSnapshot
{
    /// <summary>Gets or sets a value indicating whether the object was placed as a copy of another.</summary>
    /// <value><see langword="true"/> when set, saved as <c>Duplicated</c>; native saves it only when set, so <see langword="null"/> means not set.</value>
    [JsonPropertyName("Duplicated")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Duplicated { get; init; }

    /// <summary>Gets or sets a value indicating whether the object waits to be reclaimed.</summary>
    /// <value><see langword="true"/> when set, saved as <c>Reclaim</c>; native saves it only when set, so <see langword="null"/> means not set.</value>
    [JsonPropertyName("Reclaim")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Reclaim { get; init; }

    /// <summary>Gets or sets a value indicating whether the object is drawn on the ground layer, under the other objects.</summary>
    /// <value><see langword="true"/> when set, saved as <c>GroundLayer</c>; native saves it only when set, so <see langword="null"/> means not set.</value>
    [JsonPropertyName("GroundLayer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? GroundLayer { get; init; }

    /// <summary>Gets or sets a value indicating whether the object is drawn on the top layer, over the other objects.</summary>
    /// <value><see langword="true"/> when set, saved as <c>TopLayer</c>; native saves it only when set, so <see langword="null"/> means not set.</value>
    [JsonPropertyName("TopLayer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? TopLayer { get; init; }

    /// <summary>Gets or sets a value indicating whether the object was given as a gift.</summary>
    /// <value><see langword="true"/> for a gifted fruit tree or mine, saved as <c>Gifted</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Gifted")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Gifted { get; init; }

    /// <summary>Gets or sets the accessory the animal wears.</summary>
    /// <value>The accessory's data id, saved as <c>Accessory</c>; <see langword="null"/> when the animal wears none.</value>
    [JsonPropertyName("Accessory")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? AccessoryGlobalId { get; init; }

    /// <summary>Gets or sets which kind of helper works at the object.</summary>
    /// <value>The helper kind saved as <c>HelperType</c>; <see langword="null"/> when the object has no helper.</value>
    [JsonPropertyName("HelperType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? HelperType { get; init; }

    /// <summary>Gets or sets the goods waiting at the donation box.</summary>
    /// <value>The donated goods, saved as <c>DonationList</c>; <see langword="null"/> for objects other than the donation box.</value>
    [JsonPropertyName("DonationList")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ItemQuantityListSnapshot? DonationList { get; init; }

    /// <summary>Gets or sets the live event the object belongs to.</summary>
    /// <value>The event's id, saved as <c>Event</c>, on the Valley stand and the Farm Pass building; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Event")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LiveEventId { get; init; }

    /// <summary>Gets or sets the Farm Pass building's level.</summary>
    /// <value>The rank saved as <c>FarmPassRank</c>; <see langword="null"/> for objects other than the Farm Pass building.</value>
    [JsonPropertyName("FarmPassRank")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FarmPassRank { get; init; }

    /// <summary>Gets or sets when the visitor spawner's gift count starts over.</summary>
    /// <value>A time in seconds, saved as <c>GiftResetTime</c>; <see langword="null"/> for objects other than a visitor spawner.</value>
    [JsonPropertyName("GiftResetTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? GiftResetTime { get; init; }

    /// <summary>Gets or sets a value indicating whether the object has already dropped its parachute.</summary>
    /// <value><see langword="true"/> once spawned, saved as <c>parachuteSpawned</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("parachuteSpawned")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ParachuteSpawned { get; init; }

    /// <summary>Gets or sets a value indicating whether the field has had a consumable used on it.</summary>
    /// <value><see langword="true"/> when set, saved as <c>ConsumableUsed</c>; <see langword="null"/> for objects other than a field.</value>
    [JsonPropertyName("ConsumableUsed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ConsumableUsed { get; init; }

    /// <summary>Gets or sets a value indicating whether the building or gatherer source has had its mastery upgrade applied.</summary>
    /// <value><see langword="true"/> once applied, saved as <c>MasteryUpgraded</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("MasteryUpgraded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MasteryUpgraded { get; init; }

    /// <summary>Gets or sets a value indicating whether the object has been moved over to the workbench rules.</summary>
    /// <value><see langword="true"/> once moved, saved as <c>MigratedToWorkbench</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("MigratedToWorkbench")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MigratedToWorkbench { get; init; }

    /// <summary>Gets or sets the production time the building had before it was moved over to the workbench rules.</summary>
    /// <value>The time saved as <c>ProductionTimeMigrated</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("ProductionTimeMigrated")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ProductionTimeMigrated { get; init; }

    /// <summary>Gets or sets the gather time the gatherer source had before it was moved over to the workbench rules.</summary>
    /// <value>The time saved as <c>MigratedGather</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("MigratedGather")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MigratedGather { get; init; }

    /// <summary>Gets or sets the theme the animal no longer shows.</summary>
    /// <value>The theme's data id, saved as <c>DisabledTheme</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("DisabledTheme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DisabledThemeGlobalId { get; init; }

    /// <summary>Gets or sets the sanctuary animal the object carries.</summary>
    /// <value>The animal's data id, saved as <c>SanctuaryAnimalGlobalID</c>; <see langword="null"/> for objects that carry none.</value>
    [JsonPropertyName("SanctuaryAnimalGlobalID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SanctuaryAnimalGlobalId { get; init; }

    /// <summary>Gets or sets the direction the object faces while it moves.</summary>
    /// <value>The angle saved as <c>Angle</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("Angle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Angle { get; init; }

    /// <summary>Gets or sets the precise vertical position an object carrying a sanctuary animal moves to.</summary>
    /// <value>
    /// The position saved under native's misspelled key <c>TargerAccurateY</c>, paired with <see cref="TargetAccurateX"/>; passengers use
    /// <see cref="TargetAccurateY"/> instead. <see langword="null"/> when not saved.
    /// </value>
    [JsonPropertyName("TargerAccurateY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SanctuaryAnimalTargetAccurateY { get; init; }
}
