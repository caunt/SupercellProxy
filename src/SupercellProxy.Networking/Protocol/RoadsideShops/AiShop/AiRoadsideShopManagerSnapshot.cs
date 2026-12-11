using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.RoadsideShops.AiShop;

/// <summary>Greg's roadside shop on the player's avatar: the day its stands were drawn, the rerolls bought that day, and the stands.</summary>
public sealed record AiRoadsideShopManagerSnapshot
{
    /// <summary>Gets or sets the day the stands were last drawn.</summary>
    /// <value>Whole UTC days since 1970, saved as <c>AIRoadsideShopRerollDayIndex</c>; -1 before the first draw.</value>
    [JsonPropertyName("AIRoadsideShopRerollDayIndex")]
    public int RerollDayIndex { get; init; } = -1;

    /// <summary>Gets or sets how many rerolls were bought on that day.</summary>
    /// <value>The count saved as <c>AIRoadsideShopNumberOfRerolls</c>; the game configuration caps it with
    /// <c>AIRoadsideShopNumberOfAllowedRerolls</c>.</value>
    [JsonPropertyName("AIRoadsideShopNumberOfRerolls")]
    public int NumberOfRerolls { get; init; }

    /// <summary>Gets or sets the items the latest draws offered, which the next draw skips.</summary>
    /// <value>Item global ids saved as <c>AIRoadsideShopPreviouslyOfferedItems</c>; empty when the save omits it.</value>
    [JsonPropertyName("AIRoadsideShopPreviouslyOfferedItems")]
    public ImmutableArray<int> PreviouslyOfferedItems { get; init; } = [];

    /// <summary>Gets or sets the shop's stands.</summary>
    /// <value>One entry per stand, saved as <c>AIRoadsideShopStandsList</c>; empty when the save omits it.</value>
    [JsonPropertyName("AIRoadsideShopStandsList")]
    public ImmutableArray<AiRoadsideStandSnapshot> Stands { get; init; } = [];
}
