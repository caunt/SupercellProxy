using System.Collections.ObjectModel;

using SupercellProxy.Networking.Assets.Tables;

namespace SupercellProxy.Networking.Protocol.Inventory;

/// <summary>
/// Defines the inventory collections encoded by native game releases. Native's inventory constructor registers one entry per data table,
/// and the section writes one unlock bit set per registered table in ascending table id, then the shop-badge list, then the value maps.
/// The registered tables are the ones native code names, which change by release, plus every production goods table that
/// <c>data/production_buildings_goods.csv</c> lists, which come from the game data.
/// </summary>
public sealed class AvatarInventoryLayout
{
    // The production goods tables data/production_buildings_goods.csv has listed in every release so far; used when no game data is at hand.
    private static readonly int[] DefaultProductionGoodsTableIds = [269, 274, 278, 279, 280, 281, 286, 294, 334];

    // The tables native code names, by the first release (major and minor) that names them, oldest first: the fixed unlock list, the tables
    // the inventory constructor registers itself, and its short extra list (in 1.74.99 the functions 0x10051d9f0, 0x100422a00 and
    // 0x10051da58). A release that registers other tables is one more entry here, never a version range.
    private static readonly NativeRelease[] Releases =
    [
        new(new Version(major: 1, minor: 72),
            Added:
            [
                3,
                4,
                6,
                13,
                15,
                16,
                17,
                22,
                23,
                24,
                25,
                26,
                27,
                28,
                29,
                30,
                33,
                36,
                38,
                44,
                48,
                51,
                60,
                61,
                64,
                65,
                66,
                68,
                69,
                75,
                77,
                78,
                80,
                82,
                84,
                101,
                105,
                109,
                115,
                117,
                118,
                119,
                120,
                121,
                129,
                133,
                134,
                145,
                148,
                149,
                150,
                152,
                153,
                166,
                167,
                168,
                169,
                170,
                176,
                177,
                184,
                185,
                187,
                202,
                236,
                238,
                239,
                240,
                241,
                247,
                248,
                253,
                261,
                262,
                263,
                264,
                265,
                266,
                267,
                268,
                270,
                311,
                345,
            ],
            MapCount: 3),
        new(new Version(major: 1, minor: 73), Added: [353, 354, DataTableRegistry.SupplyShedTableId], MapCount: 4),
        new(new Version(major: 1, minor: 74), Added: [343, 380], MapCount: 4),
    ];

    // One shared layout per release, built with the default production goods tables.
    private static readonly AvatarInventoryLayout[] ReleaseLayouts = [.. Enumerable.Range(start: 0, Releases.Length)
        .Select(static release => Create(release, DefaultProductionGoodsTableIds))];

    private readonly int[] _unlockTableIds;

    private AvatarInventoryLayout(int[] unlockTableIds, int mapCount)
    {
        _unlockTableIds = unlockTableIds;
        UnlockTableIds = Array.AsReadOnly(unlockTableIds);
        MapCount = mapCount;
    }

    /// <summary>Gets the inventory layout used by the 1.72 client.</summary>
    /// <value>A shared instance with the 1.72 unlock tables and three value maps; <see cref="For(Version?)"/> also returns it when the version is unknown.</value>
    public static AvatarInventoryLayout Legacy => ReleaseLayouts[0];

    /// <summary>Gets the layout of the newest release this client knows.</summary>
    /// <value>A shared instance; its tables include every table an older release registers, since no release has dropped one so far.</value>
    public static AvatarInventoryLayout Newest => ReleaseLayouts[^1];

    /// <summary>Gets the 1.73 layout, which adds mollusc goods, mollusc beds, the supply shed, and Angus's store.</summary>
    /// <value>A shared instance with the <see cref="Legacy"/> unlock tables plus tables 353, 354 and the supply shed table, and four value maps.</value>
    public static AvatarInventoryLayout WithAngus => ReleaseLayouts[1];

    /// <summary>Gets the number of integer arrays in the inventory section, which includes the ordered unlock bitsets and the final shop-badge list.</summary>
    /// <value>One more than the number of <see cref="UnlockTableIds"/>; the decoder reads exactly this many arrays, and encoding a section with another count fails.</value>
    public int ArrayCount => _unlockTableIds.Length + 1;

    /// <summary>Gets the primary and helper inventory map count.</summary>
    /// <value>How many data-id to value maps the inventory section carries, read right after the arrays: 3 in the 1.72 layout and 4 in the 1.73 layout.</value>
    public int MapCount { get; }

    /// <summary>Gets the array containing data ids with new-item shop badges.</summary>
    /// <value>The index of the shop-badge array, which comes right after the last unlock bitset and so equals the number of unlock tables.</value>
    public int ShopBadgeArrayIndex => _unlockTableIds.Length;

    /// <summary>Gets the table ids in native ascending serialization order.</summary>
    /// <value>A read-only, ascending list of data table ids; the bitset at array index <c>i</c> holds the unlocked rows of the table at position <c>i</c>.</value>
    public ReadOnlyCollection<int> UnlockTableIds { get; }

    /// <summary>Selects the native layout of a release with the default production goods tables.</summary>
    /// <param name="version">The game version the connection reported; only its major and minor parts count, and <see langword="null"/> selects the 1.72 layout.</param>
    /// <returns>The shared layout of the newest release entry not later than <paramref name="version"/>, or <see cref="Legacy"/> for an older or unknown version.</returns>
    public static AvatarInventoryLayout For(Version? version)
    {
        return For(version, productionGoodsTableIds: null);
    }

    /// <summary>Selects the native layout of a release for the production goods tables a bundle's data lists, as native builds it.</summary>
    /// <param name="version">The game version the connection reported; only its major and minor parts count, and <see langword="null"/> selects the 1.72 layout.</param>
    /// <param name="productionGoodsTableIds">The table ids <c>data/production_buildings_goods.csv</c> lists, or <see langword="null"/> when no game data is at hand.</param>
    /// <returns>The shared release layout when the tables are the usual ones or unknown; otherwise, a new layout with those tables.</returns>
    public static AvatarInventoryLayout For(Version? version, IReadOnlyCollection<int>? productionGoodsTableIds)
    {
        int release = ReleaseIndex(version);

        return productionGoodsTableIds is null || productionGoodsTableIds.Order().SequenceEqual(DefaultProductionGoodsTableIds)
            ? ReleaseLayouts[release]
            : Create(release, productionGoodsTableIds);
    }

    /// <summary>Finds the native unlock bitmap for a data table.</summary>
    /// <param name="tableId">Id of the data table whose rows can be unlocked, such as the table of a product or decoration.</param>
    /// <returns>The index of the table's unlock bitset in the inventory arrays, or a negative number when the layout keeps no unlock bits for that table.</returns>
    public int FindUnlockIndex(int tableId)
    {
        return Array.BinarySearch(_unlockTableIds, tableId);
    }

    // Every table native code names up to and including the release, plus the production goods tables, in ascending table id.
    private static AvatarInventoryLayout Create(int release, IEnumerable<int> productionGoodsTableIds)
    {
        int[] tables = [.. Releases.Take(release + 1)
            .SelectMany(static entry => entry.Added)
            .Concat(productionGoodsTableIds)
            .Distinct()
            .Order()];

        return new AvatarInventoryLayout(tables, Releases[release].MapCount);
    }

    // The newest release entry not later than the version's major and minor parts; the first entry for an older or unknown version.
    private static int ReleaseIndex(Version? version)
    {
        if (version is null)
            return 0;

        Version release = new(version.Major, version.Minor);

        return Math.Max(Array.FindLastIndex(Releases, entry => entry.Since <= release), val2: 0);
    }

    // The tables native code starts naming in a release and the number of value maps its inventory section carries.
    private sealed record NativeRelease(Version Since, int[] Added, int MapCount);
}
