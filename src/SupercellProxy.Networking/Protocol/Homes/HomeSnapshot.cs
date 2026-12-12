using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;
using SupercellProxy.Networking.Protocol.Expansion;
using SupercellProxy.Networking.Protocol.GameObjects;

namespace SupercellProxy.Networking.Protocol.Homes;

/// <summary>
/// Represents decoded <c language="csharp">HomeSnapshot</c> home data.
/// </summary>
public sealed record HomeSnapshot : ExtensibleDocument
{
    /// <summary>
    /// Gets or sets the running count of animal products made on the farm, one number per animal product kind.
    /// </summary>
    /// <value>Non-negative totals, one per animal product kind (six entries in captured farms); empty by default.</value>
    public ImmutableArray<int> CreatedAnimalProducts { get; init; } = [];

    /// <summary>
    /// Gets or sets the land expansions the player has started paying tools into, with the tools already handed in.
    /// </summary>
    /// <value>One entry per partly paid expansion; an expansion missing here has nothing paid. Empty by default.</value>
    public ImmutableArray<ExpansionReadyDataSnapshot> ExpansionReadyDatas { get; init; } = [];

    /// <summary>
    /// Gets or sets the running count per mine product, one number for each entry of the mine goods table in order.
    /// </summary>
    /// <value>One total per mine goods row, in table order. Empty by default.</value>
    public ImmutableArray<int> MineProducts { get; init; } = [];

    /// <summary>
    /// Gets or sets the revision of the saved object format (8 in 1.73.81 captures).
    /// </summary>
    /// <value>The format number written by the game that saved the home; older 1.72 captures show 7, and 0 means the key was absent.</value>
    public int ObjectVersion { get; init; }

    /// <summary>
    /// Gets or sets every object placed in the area: buildings, fields, trees, animals, decorations and the like.
    /// </summary>
    /// <value>The saved objects in the document's order, each with its own data id, position and state; empty by default.</value>
    public ImmutableArray<GameObjectSnapshot> Objects { get; init; } = [];

    /// <summary>
    /// Gets or sets the running count per smelter product, one number per product kind.
    /// </summary>
    /// <value>Non-negative totals, one per smelter product kind (five entries, all 0, in captured farms that have not smelted yet); empty by default.</value>
    public ImmutableArray<int> SmelterProducts { get; init; } = [];

    /// <summary>
    /// Gets or sets the height of the area's tile grid, in tiles.
    /// </summary>
    /// <value>The number of tile rows (86 on captured farms); 0 by default.</value>
    public int TileMapHeight { get; init; }

    /// <summary>
    /// Gets or sets the width of the area's tile grid, in tiles.
    /// </summary>
    /// <value>The number of tile columns (100 on captured farms); 0 by default.</value>
    public int TileMapWidth { get; init; }

    /// <summary>
    /// Gets or sets the recent action times of the timed achievements, one list per achievement action.
    /// </summary>
    /// <value>One entry per timed achievement action, saved under <c>TimeLists</c> (captured farms carry action 5); empty by default.</value>
    [JsonPropertyName("TimeLists")]
    public ImmutableArray<AchievementTimeListSnapshot> AchievementTimeLists { get; init; } = [];

    /// <summary>Gets or sets the border objects of the area.</summary>
    /// <value>Border object data ids saved as <c>BorderObjects</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("BorderObjects")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? BorderObjects { get; init; }

    /// <summary>Gets or sets the live event the area belongs to.</summary>
    /// <value>The event id saved as <c>EventId</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("EventId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EventId { get; init; }

    /// <summary>Reads the mastery stars of one seasonal object, which native saves under a key named after the object's data id.</summary>
    /// <param name="seasonalObjectGlobalId">The seasonal object's data id.</param>
    /// <returns>The value saved as <c>SeasonalObjectMasteryStars_</c> followed by the id; <see langword="null"/> when the save has none.</returns>
    public int? SeasonalObjectMasteryStars(int seasonalObjectGlobalId)
    {
        string name = "SeasonalObjectMasteryStars_" + seasonalObjectGlobalId.ToString(CultureInfo.InvariantCulture);

        return TryGetRetainedInt32(name, out int stars) ? stars : null;
    }

    /// <summary>Reads the level of one seasonal object, which native saves under a key named after the object's data id.</summary>
    /// <param name="seasonalObjectGlobalId">The seasonal object's data id.</param>
    /// <returns>The value saved as <c>SeasonalObjectRank_</c> followed by the id; <see langword="null"/> when the save has none.</returns>
    public int? SeasonalObjectRank(int seasonalObjectGlobalId)
    {
        return TryGetRetainedInt32("SeasonalObjectRank_" + seasonalObjectGlobalId.ToString(CultureInfo.InvariantCulture), out int rank)
            ? rank
            : null;
    }
}
