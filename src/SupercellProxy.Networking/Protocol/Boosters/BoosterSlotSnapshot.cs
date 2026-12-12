using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Boosters;

/// <summary>Represents one booster held in the player's booster storage.</summary>
public sealed record BoosterSlotSnapshot
{
    /// <summary>Gets or sets the stored booster's data global id.</summary>
    /// <value>The global id of the booster's row in the boosters table, saved as <c>BoosterId</c>.</value>
    [JsonPropertyName("BoosterId")]
    public int BoosterDataGlobalId { get; init; }

    /// <summary>Gets or sets a value indicating whether this booster is exempt from the normal storage-slot limit.</summary>
    /// <value><see langword="true"/> if the booster does not take up one of the limited storage slots; otherwise, <see langword="false"/>.</value>
    public bool IsFree { get; init; }

    /// <summary>Gets or sets the player's experience level when the booster was stored.</summary>
    /// <value>The experience level, from 1 to the maximum level, saved as <c>Level</c>.</value>
    [JsonPropertyName("Level")]
    public int StoredAtLevel { get; init; }

    /// <summary>Gets or sets a number for how the booster was obtained, saved as Tag: 229 when a pending booster is kept, 230 from a booster exchange, 231 from a tutorial step; other grants pass their own number.</summary>
    /// <value>The number saved as <c>Tag</c>.</value>
    [JsonPropertyName("Tag")]
    public int Source { get; init; }
}
