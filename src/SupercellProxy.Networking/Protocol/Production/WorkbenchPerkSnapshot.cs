using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Production;

/// <summary>A perk of one building mastery level (native perk state, load 0x10069d57c): its level, perk row, activation and markers.</summary>
public sealed record WorkbenchPerkSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets whether the perk is active.</summary>
    /// <value><see langword="true"/> if the perk currently gives its bonus, such as faster production or extra truck or boat coins and experience; otherwise, <see langword="false"/>.</value>
    public bool Active { get; init; }

    /// <summary>Gets or sets the workbench perk data id.</summary>
    /// <value>Saved as <c>PerkType</c>; the global id of the perk row, such as <c>Speed</c>, <c>Truck_Coins</c> or <c>Boat_XP</c>.</value>
    [JsonPropertyName("PerkType")]
    public int PerkGlobalId { get; init; }

    /// <summary>Gets or sets the material discount for building the perk.</summary>
    /// <value>The <c>DiscountPercentage</c> taken off each material amount; native saves it only when it is 1 or more.</value>
    public int DiscountPercentage { get; init; }

    /// <summary>Gets or sets whether the player dismissed the perk's new-perk card.</summary>
    /// <value><see langword="true"/> if the save marks the new-perk card dismissed; otherwise, <see langword="false"/>.</value>
    public bool NewPerkDismissed { get; init; }

    /// <summary>Gets or sets whether the player cleared the perk's notification.</summary>
    /// <value><see langword="true"/> if the save marks the notification of a perk not yet built as cleared; otherwise, <see langword="false"/>.</value>
    public bool NotificationCleared { get; init; }

    /// <summary>Gets or sets whether the perk came from legacy mastery.</summary>
    /// <value><see langword="true"/> if the perk was carried over from the older building mastery system; otherwise, <see langword="false"/>.</value>
    public bool Legacy { get; init; }

    /// <summary>Gets or sets the building level containing the perk.</summary>
    /// <value>The mastery level of the building at which the perk is installed.</value>
    public int Level { get; init; }
}
