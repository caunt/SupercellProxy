using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Commands;

namespace SupercellProxy.Networking.Assets.Tables;

/// <summary>
/// Looks up rows and cells in the game's CSV tables, either by global id (the number the game uses on the wire and in saves) or by
/// file and entry name. Tables are parsed on first use. Connections on the same asset bundle share one instance through
/// <see cref="Shared"/>.
/// </summary>
/// <remarks>
/// A table entry starts on a line whose first column holds its name; the unnamed lines after it are continuation lines that hold
/// further elements of array columns. Base-row lookups read only the named line, and an empty cell there counts as missing. Indexed
/// lookups read the given line of the entry and treat an empty cell as the type's default.
/// </remarks>
public sealed class DataTableResolver : ICommandDataResolver
{
    /// <summary>
    /// Row numbers available to each table in a global id: a global id is the table id times this value plus the entry's row index,
    /// so 1300002 is the third entry of table 13.
    /// </summary>
    public const int GlobalIdTableSize = 100000;

    // Tables the game stopped shipping: release 1.74.99 removed the events (harvest bonus) and boombox tables.
    private static readonly FrozenSet<string> RetiredFiles = FrozenSet.Create(StringComparer.Ordinal,
        GameAssetFiles.Events,
        GameAssetFiles.Boombox);

    private static readonly ConcurrentDictionary<string, DataTableResolver> SharedResolvers = new(StringComparer.Ordinal);

    // Patched resolvers reuse the parsed tables of unchanged files, so lookup caches hang off the parsed table and are shared with them.
    private static readonly ConditionalWeakTable<GameDataTable, IReadOnlyList<IReadOnlyDictionary<string, LiteralValue>>> TablePhysicalRows = [];
    private static readonly ConditionalWeakTable<GameDataTable, DataTableReference?[]> TableReferences = [];
    private static readonly ConditionalWeakTable<GameDataTable, FrozenDictionary<string, int>> TableRowNames = [];

    private readonly Dictionary<int, (GameAsset GameAsset, Lazy<GameDataTable> Table)> _dataTables;
    private readonly Dictionary<string, GameAsset> _resourcesByFile;
    private readonly Dictionary<string, int> _tableIdsByFile;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataTableResolver"/> class. Indexes a downloaded asset bundle by table id and file name; no table is parsed until it is first read.
    /// </summary>
    /// <param name="resources">Every file of the bundle. The tables the game numbers must all be present.</param>
    /// <exception cref="InvalidOperationException">A numbered table's file is missing from the bundle.</exception>
    public DataTableResolver(ImmutableArray<GameAsset> resources)
    {
        _resourcesByFile = resources.ToDictionary(static resource => resource.Fingerprint.File, StringComparer.Ordinal);

        Dictionary<int, (GameAsset GameAsset, Lazy<GameDataTable> Table)> resolvedDataTables = [];

        foreach ((int tableId, string? file) in DataTableRegistry.Create(_resourcesByFile.Values))
        {
            // A table the game has retired keeps its number but no longer ships, so its id simply stays empty.
            if (!_resourcesByFile.TryGetValue(file, out GameAsset? resource) && RetiredFiles.Contains(file))
                continue;

            if (resource is null)
                throw new InvalidOperationException(message: $"GameAsset {file} was not downloaded.");

            resolvedDataTables.Add(tableId, (resource, new Lazy<GameDataTable>(() => ParseTable(resource))));
        }

        _dataTables = resolvedDataTables;
        HighestTableId = resolvedDataTables.Keys.Max();

        _tableIdsByFile = resolvedDataTables.ToDictionary(static entry => entry.Value.GameAsset.Fingerprint.File,
            static entry => entry.Key,
            StringComparer.Ordinal);
    }

    /// <summary>
    /// Gets the largest table number this bundle defines; global ids above this table's range cannot resolve.
    /// </summary>
    /// <value>The highest table id the bundle's table registry assigns, fixed when the resolver is built and serialized as
    /// <c>HighestTableId</c>.</value>
    [JsonPropertyName("HighestTableId")]
    public int HighestTableId { get; }

    /// <summary>Gets the production goods tables of the bundle, which native registers from its production buildings goods table.</summary>
    /// <value>The table ids <c>data/production_buildings_goods.csv</c> lists, in file order, read when first asked for.</value>
    [JsonIgnore]
    public IReadOnlyList<int> ProductionGoodsTableIds => field ??= DataTableRegistry.ReadProductionGoodsTableIds(_resourcesByFile.Values);

    /// <summary>
    /// Gets the paths of every table the game numbers in this bundle; listing them parses none.
    /// </summary>
    /// <value>Bundle-relative paths such as <c>data/animals.csv</c>, one per table id; files without a table id are not listed.</value>
    public IEnumerable<string> TableFiles => _tableIdsByFile.Keys;

    /// <summary>Returns one resolver per asset fingerprint, so connections on the same assets share parsed tables.</summary>
    /// <param name="fingerprint">Catalog of the bundle; resolvers are cached for the life of the process under its
    /// <see cref="GameAssetFingerprint.Sha"/>. <see langword="null"/> skips the cache.</param>
    /// <param name="resources">Every file of the bundle. It is only read when no resolver is cached for the fingerprint yet, so later
    /// calls with the same fingerprint get the first call's tables.</param>
    /// <returns>The cached resolver for the fingerprint, built from <paramref name="resources"/> on first use; a new unshared resolver
    /// on every call when <paramref name="fingerprint"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="resources"/> is uninitialized.</exception>
    public static DataTableResolver Shared(GameAssetFingerprint? fingerprint, ImmutableArray<GameAsset> resources)
    {
        return resources.IsDefault
            ? throw new ArgumentException(message: "The asset bundle is uninitialized.", nameof(resources))
            : fingerprint is null
                ? new DataTableResolver(resources)
                : SharedResolvers.GetOrAdd(fingerprint.Sha, static (sha, assets) => new DataTableResolver(assets), resources);
    }

    /// <summary>Tells whether the bundle has a table with the given native table id.</summary>
    /// <param name="tableId">Table number as used in global ids.</param>
    /// <returns><see langword="true"/> if <see cref="ResolveAll(int)"/> can list the table; otherwise, <see langword="false"/>.</returns>
    public bool HasTable(int tableId)
    {
        return _dataTables.ContainsKey(tableId);
    }

    /// <summary>
    /// Reads any file of the bundle as UTF-8 text, including files that are not tables, such as the Valley map JSON.
    /// </summary>
    /// <param name="file">Path inside the bundle, as listed in <see cref="GameAssetFiles"/>.</param>
    /// <returns>The file's whole content, decoded anew on every call.</returns>
    /// <exception cref="InvalidDataException">The bundle has no such file.</exception>
    public string ReadAssetText(string file)
    {
        return _resourcesByFile.TryGetValue(file, out GameAsset? asset)
            ? asset.AsUnicodeTransformationFormat8
            : throw new InvalidDataException(message: $"The asset {file} is unavailable.");
    }

    /// <summary>
    /// Lists every entry of a numbered table, in file order, so the array index equals the entry's row index.
    /// </summary>
    /// <param name="file">Path of a table the game gives a table id.</param>
    /// <returns>A new array the caller owns, one reference per entry, where index <c>i</c> holds the entry whose global id is the table
    /// id times <see cref="GlobalIdTableSize"/> plus <c>i</c>; empty for a table without entries.</returns>
    /// <exception cref="InvalidDataException">The file is not a numbered table, or one of its entries has no name.</exception>
    public DataTableReference[] ResolveAll(string file)
    {
        if (!TryGetTableId(file, out int tableId) || References(tableId) is not { } references)
            throw new InvalidDataException(message: $"The data table {file} is unavailable.");

        // Callers own the returned array, so the shared row records are copied into a new one.
        DataTableReference[] entries = new DataTableReference[references.Length];

        for (int index = 0; index < references.Length; index++)
        {
            entries[index] = references[index]
                ?? throw new InvalidDataException(message: "The data table entry is unavailable.");
        }

        return entries;
    }

    /// <summary>
    /// Lists every entry of the table with the given native table id, in file order.
    /// </summary>
    /// <param name="tableId">Table number as used in global ids, such as 13 for animals.</param>
    /// <returns>A new array the caller owns, holding the same entries as <see cref="ResolveAll(string)"/> returns for the table's
    /// file.</returns>
    /// <exception cref="InvalidDataException">This bundle has no table with that number.</exception>
    public DataTableReference[] ResolveAll(int tableId)
    {
        return !_dataTables.TryGetValue(tableId, out (GameAsset GameAsset, Lazy<GameDataTable> Table) table)
            ? throw new InvalidDataException(message: "The requested native data table is unavailable.")
            : ResolveAll(table.GameAsset.Fingerprint.File);
    }

    /// <summary>
    /// Counts the entries (named lines) of a numbered table; continuation lines are not counted.
    /// </summary>
    /// <param name="file">Path of a table the game gives a table id.</param>
    /// <param name="count">Number of entries, or 0 when the file is not a numbered table.</param>
    /// <returns><see langword="true"/> if <paramref name="file"/> is a numbered table of this bundle, which the first call parses;
    /// otherwise, <see langword="false"/>.</returns>
    public bool TryGetTableEntryCount(string file, out int count)
    {
        count = default;

        if (!_tableIdsByFile.TryGetValue(file, out int tableId))
            return false;

        if (ResolveTable(tableId) is not { } table)
            return false;

        count = table.Entries.Count;

        return true;
    }

    /// <summary>
    /// Finds the number the game gives a table file, which is the leading part of its entries' global ids.
    /// </summary>
    /// <param name="file">Path of the table inside the bundle.</param>
    /// <param name="tableId">The table's number, or 0 when the file is not a numbered table.</param>
    /// <returns><see langword="true"/> if the game gives <paramref name="file"/>, matched exactly with letter case, a table id in this
    /// bundle; otherwise, <see langword="false"/>.</returns>
    public bool TryGetTableId(string file, out int tableId)
    {
        return _tableIdsByFile.TryGetValue(file, out tableId);
    }

    /// <summary>
    /// Turns a global id received from the server or read from a save into the table entry it points at.
    /// </summary>
    /// <param name="globalId">Table id times <see cref="GlobalIdTableSize"/> plus the entry's row index.</param>
    /// <param name="reference">The entry's table, row and name; <see langword="null"/> when the id is out of range or points at an unnamed row.</param>
    /// <returns><see langword="true"/> if <paramref name="globalId"/> is at least <see cref="GlobalIdTableSize"/>, names a table of this
    /// bundle and falls on one of its named entries; otherwise, <see langword="false"/>.</returns>
    public bool TryResolve(int globalId, [NotNullWhen(true)] out DataTableReference? reference)
    {
        reference = null;

        if (globalId < GlobalIdTableSize)
            return false;

        int tableId = globalId / GlobalIdTableSize;
        int rowIndex = globalId % GlobalIdTableSize;

        if (References(tableId) is not { } references || rowIndex >= references.Length)
            return false;

        reference = references[rowIndex];

        return reference is not null;
    }

    /// <summary>
    /// Finds a numbered table's entry by its name, which gives its global id for use in commands.
    /// </summary>
    /// <param name="file">Path of a table the game gives a table id.</param>
    /// <param name="name">Entry name exactly as written in the table's first column, such as <c>Chicken</c>.</param>
    /// <param name="reference">The entry with its global id; <see langword="null"/> when the table or the name is unknown.</param>
    /// <returns><see langword="true"/> if <paramref name="file"/> is a numbered table with an entry named exactly <paramref name="name"/>;
    /// otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidDataException">Two entries in the table share the name.</exception>
    public bool TryResolve(string file, string name, [NotNullWhen(true)] out DataTableReference? reference)
    {
        reference = null;

        return _tableIdsByFile.TryGetValue(file, out int tableId)
            && ResolveTable(tableId) is { } table
            && TryFindRow(file, table, name, out int rowIndex)
            && TryResolve((tableId * GlobalIdTableSize) + rowIndex, out reference);
    }

    /// <summary>
    /// Reads a Boolean column from the named line of an entry.
    /// </summary>
    /// <param name="globalId">Entry to read, as a global id.</param>
    /// <param name="fieldName">Column header, such as <c>Disabled</c>.</param>
    /// <param name="value">The cell's value; <see langword="false"/> when it could not be read.</param>
    /// <returns><see langword="true"/> if <paramref name="globalId"/> points at an entry whose named line holds a Boolean in the column;
    /// otherwise, <see langword="false"/>.</returns>
    public bool TryResolveBoolean(int globalId, string fieldName, out bool value)
    {
        value = default;

        if (ResolveEntry(globalId) is not { } entry || !entry.BaseRow.TryGetValue(fieldName, out LiteralValue cell))
            return false;

        if (cell.Kind == LiteralKind.Null || !cell.TryGetBoolean(out bool booleanValue))
            return false;

        value = booleanValue;

        return true;
    }

    /// <summary>
    /// Reads a Boolean column from the named line of an entry found by name, in any CSV table of the bundle, including tables the
    /// game gives no table id.
    /// </summary>
    /// <param name="file">Path of the table inside the bundle.</param>
    /// <param name="name">Entry name as written in the table's first column.</param>
    /// <param name="fieldName">Column header to read.</param>
    /// <param name="value">The cell's value; <see langword="false"/> when it could not be read.</param>
    /// <returns><see langword="true"/> if the table has an entry named <paramref name="name"/> whose named line holds a Boolean in the
    /// column; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidDataException">Two entries in the table share the name.</exception>
    public bool TryResolveBoolean(string file, string name, string fieldName, out bool value)
    {
        value = default;

        if (ResolveEntry(file, name) is not { } entry || !entry.BaseRow.TryGetValue(fieldName, out LiteralValue cell))
            return false;

        if (cell.Kind == LiteralKind.Null || !cell.TryGetBoolean(out bool booleanValue))
            return false;

        value = booleanValue;

        return true;
    }

    /// <summary>
    /// Reads one element of a Boolean array column: the value on the entry's line at <paramref name="valueIndex"/>, where 0 is the
    /// named line and higher indexes are its continuation lines.
    /// </summary>
    /// <param name="globalId">Entry to read, as a global id.</param>
    /// <param name="fieldName">Column header to read.</param>
    /// <param name="valueIndex">Line within the entry, starting at 0 for the named line.</param>
    /// <param name="value">The element; <see langword="false"/> when that line leaves the cell empty.</param>
    /// <returns><see langword="true"/> if <paramref name="globalId"/> points at an entry that has the column and line
    /// <paramref name="valueIndex"/>, and the cell there is empty or a Boolean; otherwise, <see langword="false"/>.</returns>
    public bool TryResolveBoolean(int globalId, string fieldName, int valueIndex, out bool value)
    {
        value = default;

        if (ResolveEntry(globalId) is not { } entry)
            return false;

        if (!TryResolveIndexedValue(entry, fieldName, valueIndex, out LiteralValue cell))
            return false;

        if (cell.Kind == LiteralKind.Null)
            return true;

        if (cell.TryGetBoolean(out bool booleanValue))
        {
            value = booleanValue;

            return true;
        }

        return false;
    }

    /// <summary>Gets the number of rows belonging to one data-table entry, including continuation rows.</summary>
    /// <param name="globalId">Entry to measure, as a global id.</param>
    /// <param name="count">The named line plus its continuation lines; 0 when the entry is unknown.</param>
    /// <returns><see langword="true"/> if <paramref name="globalId"/> points at an entry of a numbered table; otherwise,
    /// <see langword="false"/>.</returns>
    public bool TryResolveEntryRowCount(int globalId, out int count)
    {
        GameDataTableEntry? entry = ResolveEntry(globalId);

        count = entry?.Snapshots.Count ?? 0;

        return entry is not null;
    }

    /// <summary>
    /// Reads an integer column from the named line of an entry.
    /// </summary>
    /// <param name="globalId">Entry to read, as a global id.</param>
    /// <param name="fieldName">Column header, such as <c>UnlockLevel</c>.</param>
    /// <param name="value">The cell's value; 0 when it could not be read.</param>
    /// <returns><see langword="true"/> if <paramref name="globalId"/> points at an entry whose named line holds a 32-bit integer in the
    /// column; otherwise, <see langword="false"/>.</returns>
    public bool TryResolveInt(int globalId, string fieldName, out int value)
    {
        value = default;

        if (ResolveEntry(globalId) is not { } entry || !entry.BaseRow.TryGetValue(fieldName, out LiteralValue cell))
            return false;

        if (cell.Kind == LiteralKind.Null || !cell.TryGetInt32(out int intValue))
            return false;

        value = intValue;

        return true;
    }

    /// <summary>
    /// Reads an integer column from a CSV line counted across the whole table rather than within one entry. Values left empty on a
    /// continuation line carry over from earlier lines of the same entry. Suits tables whose lines are a plain list, such as
    /// per-level tables.
    /// </summary>
    /// <param name="file">Path of any CSV table in the bundle.</param>
    /// <param name="physicalRowIndex">Line number after the two header rows, starting at 0, skipping blank lines.</param>
    /// <param name="fieldName">Column header to read.</param>
    /// <param name="value">The cell's value; 0 when it could not be read.</param>
    /// <returns><see langword="true"/> if the table has line <paramref name="physicalRowIndex"/> and the column holds a 32-bit integer
    /// there, possibly carried over from an earlier line of the entry; otherwise, <see langword="false"/>.</returns>
    public bool TryResolveInt(string file, int physicalRowIndex, string fieldName, out int value)
    {
        value = default;

        if (ResolvePhysicalRow(file, physicalRowIndex) is not { } row)
            return false;

        if (!row.TryGetValue(fieldName, out LiteralValue cell) || cell.Kind == LiteralKind.Null)
            return false;

        if (!cell.TryGetInt32(out int intValue))
            return false;

        value = intValue;

        return true;
    }

    /// <summary>
    /// Reads an integer column from the named line of an entry found by name, in any CSV table of the bundle.
    /// </summary>
    /// <param name="file">Path of the table inside the bundle.</param>
    /// <param name="name">Entry name as written in the table's first column.</param>
    /// <param name="fieldName">Column header to read.</param>
    /// <param name="value">The cell's value; 0 when it could not be read.</param>
    /// <returns><see langword="true"/> if the table has an entry named <paramref name="name"/> whose named line holds a 32-bit integer in
    /// the column; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidDataException">Two entries in the table share the name.</exception>
    public bool TryResolveInt(string file, string name, string fieldName, out int value)
    {
        value = default;

        if (ResolveEntry(file, name) is not { } entry || !entry.BaseRow.TryGetValue(fieldName, out LiteralValue cell))
            return false;

        if (cell.Kind == LiteralKind.Null || !cell.TryGetInt32(out int intValue))
            return false;

        value = intValue;

        return true;
    }

    /// <summary>
    /// Reads one element of an integer array column from an entry found by name, in any CSV table of the bundle.
    /// </summary>
    /// <param name="file">Path of the table inside the bundle.</param>
    /// <param name="name">Entry name as written in the table's first column.</param>
    /// <param name="fieldName">Column header to read.</param>
    /// <param name="valueIndex">Line within the entry, starting at 0 for the named line.</param>
    /// <param name="value">The element; 0 when that line leaves the cell empty.</param>
    /// <returns><see langword="true"/> if the table has the entry, the column and line <paramref name="valueIndex"/>, and the cell there is
    /// empty or a 32-bit integer; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidDataException">Two entries in the table share the name.</exception>
    public bool TryResolveInt(string file, string name, string fieldName, int valueIndex, out int value)
    {
        value = default;

        if (ResolveEntry(file, name) is not { } entry || !TryResolveIndexedValue(entry, fieldName, valueIndex, out LiteralValue cell))
            return false;

        if (cell.Kind == LiteralKind.Null)
            return true;

        if (cell.TryGetInt32(out int intValue))
        {
            value = intValue;

            return true;
        }

        return false;
    }

    /// <summary>
    /// Reads one element of an integer array column, such as one level's value in a per-level column.
    /// </summary>
    /// <param name="globalId">Entry to read, as a global id.</param>
    /// <param name="fieldName">Column header to read.</param>
    /// <param name="valueIndex">Line within the entry, starting at 0 for the named line.</param>
    /// <param name="value">The element; 0 when that line leaves the cell empty.</param>
    /// <returns><see langword="true"/> if <paramref name="globalId"/> points at an entry that has the column and line
    /// <paramref name="valueIndex"/>, and the cell there is empty or a 32-bit integer; otherwise, <see langword="false"/>.</returns>
    public bool TryResolveInt(int globalId, string fieldName, int valueIndex, out int value)
    {
        value = default;

        if (ResolveEntry(globalId) is not { } entry)
            return false;

        if (!TryResolveIndexedValue(entry, fieldName, valueIndex, out LiteralValue cell))
            return false;

        if (cell.Kind == LiteralKind.Null)
            return true;

        if (cell.TryGetInt32(out int intValue))
        {
            value = intValue;

            return true;
        }

        return false;
    }

    /// <summary>
    /// Counts the non-blank CSV lines of a table below its two header rows, named and continuation lines alike; this is the range of
    /// line numbers the line-based integer lookup accepts.
    /// </summary>
    /// <param name="file">Path of any CSV table in the bundle.</param>
    /// <param name="count">Number of lines; 0 when the file is missing or not a table.</param>
    /// <returns><see langword="true"/> if the bundle has <paramref name="file"/> and it parses as a game table; otherwise,
    /// <see langword="false"/>.</returns>
    public bool TryResolvePhysicalRowCount(string file, out int count)
    {
        count = default;

        if (!TryResolvePhysicalRows(file, out IReadOnlyList<IReadOnlyDictionary<string, LiteralValue>>? rows))
            return false;

        count = rows.Count;

        return true;
    }

    /// <summary>
    /// Reads a text column from the named line of an entry. Commands use it to pick a payload layout from a data entry's type column.
    /// </summary>
    /// <param name="globalId">Entry to read, as a global id.</param>
    /// <param name="fieldName">Column header, such as <c>Tags</c>.</param>
    /// <param name="value">The cell's text; <see langword="null"/> when it could not be read.</param>
    /// <returns><see langword="true"/> if <paramref name="globalId"/> points at an entry whose named line has text in the column, so an
    /// empty cell or a numeric or Boolean column does not qualify; otherwise, <see langword="false"/>.</returns>
    public bool TryResolveString(int globalId, string fieldName, [NotNullWhen(true)] out string? value)
    {
        value = null;

        if (ResolveEntry(globalId) is not { } entry || !entry.BaseRow.TryGetValue(fieldName, out LiteralValue cell))
            return false;

        if (cell.Kind == LiteralKind.Null || !cell.TryGetString(out string? stringValue))
            return false;

        value = stringValue;

        return true;
    }

    /// <summary>
    /// Reads one element of a text array column of an entry found by global id.
    /// </summary>
    /// <param name="globalId">Entry to read, as a global id.</param>
    /// <param name="fieldName">Column header to read.</param>
    /// <param name="valueIndex">Line within the entry, starting at 0 for the named line.</param>
    /// <param name="value">The element; an empty string when that line leaves the cell empty.</param>
    /// <returns><see langword="true"/> if <paramref name="globalId"/> points at an entry that has the column and line
    /// <paramref name="valueIndex"/>, and the cell there is empty or text; otherwise, <see langword="false"/>.</returns>
    public bool TryResolveString(int globalId, string fieldName, int valueIndex, [NotNullWhen(true)] out string? value)
    {
        value = null;

        if (ResolveEntry(globalId) is not { } entry)
            return false;

        if (!TryResolveIndexedValue(entry, fieldName, valueIndex, out LiteralValue cell))
            return false;

        if (cell.Kind == LiteralKind.Null)
        {
            value = string.Empty;

            return true;
        }

        if (cell.TryGetString(out string? stringValue))
        {
            value = stringValue;

            return true;
        }

        return false;
    }

    /// <summary>
    /// Reads one element of a text array column of an entry found by name, in any CSV table of the bundle; with index 0 this reads
    /// the named line, which is how single-value settings tables are read.
    /// </summary>
    /// <param name="file">Path of the table inside the bundle.</param>
    /// <param name="name">Entry name as written in the table's first column.</param>
    /// <param name="fieldName">Column header to read.</param>
    /// <param name="valueIndex">Line within the entry, starting at 0 for the named line.</param>
    /// <param name="value">The element; an empty string when that line leaves the cell empty.</param>
    /// <returns><see langword="true"/> if the table has the entry, the column and line <paramref name="valueIndex"/>, and the cell there is
    /// empty or text; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidDataException">Two entries in the table share the name.</exception>
    public bool TryResolveString(string file, string name, string fieldName, int valueIndex, [NotNullWhen(true)] out string? value)
    {
        value = null;

        if (ResolveEntry(file, name) is not { } entry || !TryResolveIndexedValue(entry, fieldName, valueIndex, out LiteralValue cell))
            return false;

        if (cell.Kind == LiteralKind.Null)
        {
            value = string.Empty;

            return true;
        }

        if (cell.TryGetString(out string? stringValue))
        {
            value = stringValue;

            return true;
        }

        return false;
    }

    /// <summary>
    /// Counts the lines of an entry found by name that can hold an element of the column, which is the length of the array the
    /// column stores for that entry.
    /// </summary>
    /// <param name="file">Path of the table inside the bundle.</param>
    /// <param name="name">Entry name as written in the table's first column.</param>
    /// <param name="fieldName">Column header to measure.</param>
    /// <param name="count">The named line plus its continuation lines when the column exists; otherwise 0.</param>
    /// <returns><see langword="true"/> if the table has an entry named <paramref name="name"/> and a column headed
    /// <paramref name="fieldName"/>, even when every cell of it is empty; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidDataException">Two entries in the table share the name.</exception>
    public bool TryResolveValueCount(string file, string name, string fieldName, out int count)
    {
        count = default;

        if (ResolveEntry(file, name) is not { } entry)
            return false;

        count = CountRowsWith(entry.Snapshots, fieldName);

        return count > 0;
    }

    /// <summary>
    /// Counts how many lines of an entry actually fill the column, which is how many elements an array column such as a list of
    /// export variants holds. Lines that leave the cell empty are not counted.
    /// </summary>
    /// <param name="globalId">Entry to measure, as a global id.</param>
    /// <param name="fieldName">Column header to measure.</param>
    /// <param name="count">Number of filled lines; 0 when no line fills the column.</param>
    /// <returns><see langword="true"/> if <paramref name="globalId"/> points at an entry and at least one of its lines fills the column;
    /// otherwise, <see langword="false"/>.</returns>
    public bool TryResolveValueCount(int globalId, string fieldName, out int count)
    {
        count = default;

        if (ResolveEntry(globalId) is not { } entry)
            return false;

        count = (entry.BaseRow.ContainsKey(fieldName) ? 1 : 0) + CountRowsWith(entry.ContinuationRows, fieldName);

        return count > 0;
    }

    /// <summary>
    /// Builds a separate resolver over a copy of the bundle with live table-change events applied; this resolver is left untouched.
    /// </summary>
    /// <param name="changes">Edits from the table-change events that are running, applied in order.</param>
    /// <returns>A new, unshared resolver whose edited tables are parsed afresh; files no edit touches keep this resolver's parsed
    /// tables. An empty <paramref name="changes"/> list gives a resolver over the same files.</returns>
    /// <exception cref="InvalidDataException">An edit names a table, entry or column the bundle does not have.</exception>
    public DataTableResolver With(IReadOnlyList<DataTableChange> changes)
    {
        return new(DataTablePatcher.Apply(_resourcesByFile.Values, changes));
    }

    // Kept apart from the lookup so the callback's captured state is allocated only when a table's records are first built.
    private static DataTableReference?[] AddReferences(int tableId, GameDataTable table, GameAssetFingerprintEntry fingerprint)
    {
        return TableReferences.GetValue(table, entries => CreateReferences(tableId, entries, fingerprint));
    }

    // A plain loop: lookups run for every good of every snapshot, and a capturing lambda would allocate on each call.
    private static int CountRowsWith(IReadOnlyList<IReadOnlyDictionary<string, LiteralValue>> rows, string fieldName)
    {
        int count = 0;

        for (int index = 0; index < rows.Count; index++)
        {
            if (rows[index].ContainsKey(fieldName))
                count++;
        }

        return count;
    }

    private static DataTableReference?[] CreateReferences(int tableId, GameDataTable table, GameAssetFingerprintEntry fingerprint)
    {
        DataTableReference?[] references = new DataTableReference?[table.Entries.Count];

        for (int rowIndex = 0; rowIndex < references.Length; rowIndex++)
        {
            string name = table.Entries[rowIndex].Name;

            if (!string.IsNullOrWhiteSpace(name))
            {
                references[rowIndex] = new DataTableReference((tableId * GlobalIdTableSize) + rowIndex,
                    tableId,
                    rowIndex,
                    name,
                    fingerprint.File,
                    fingerprint.Sha);
            }
        }

        return references;
    }

    private static FrozenDictionary<string, int> IndexNames(IReadOnlyList<GameDataTableEntry> entries)
    {
        Dictionary<string, int> rows = new(entries.Count, StringComparer.Ordinal);

        for (int index = 0; index < entries.Count; index++)
            rows[entries[index].Name] = rows.ContainsKey(entries[index].Name) ? -1 : index;

        return rows.ToFrozenDictionary(StringComparer.Ordinal);
    }

    private static GameDataTable ParseTable(GameAsset resource)
    {
        try
        {
            if (resource.TryGetTable(out GameDataTable? table))
                return table;
        }
        catch (FormatException exception)
        {
            throw new InvalidDataException(message: $"Failed to parse {resource.Fingerprint.File}.", exception);
        }

        throw new InvalidOperationException(message: $"Failed to parse {resource.Fingerprint.File}.");
    }

    // Each entry name maps to its row once per table. A name two entries share maps to -1 and fails only when it is looked up, as the
    // scan it replaces did.
    private static bool TryFindRow(string file, GameDataTable table, string name, out int rowIndex)
    {
        FrozenDictionary<string, int> rows = TableRowNames.GetValue(table, static parsed => IndexNames(parsed.Entries));

        return rows.TryGetValue(name, out rowIndex)
            && (rowIndex is -1
                ? throw new InvalidDataException(message: $"Data table {file} contains duplicate entry name {name}.")
                : true);
    }

    private static bool TryResolveIndexedValue(GameDataTableEntry entry, string fieldName, int valueIndex, out LiteralValue value)
    {
        value = default;

        if (valueIndex < 0 || valueIndex >= entry.Snapshots.Count || !entry.Snapshots[index: 0].ContainsKey(fieldName))
            return false;

        IReadOnlyDictionary<string, LiteralValue> row = valueIndex is 0 ? entry.BaseRow : entry.ContinuationRows[valueIndex - 1];

        value = row.GetValueOrDefault(fieldName);

        return true;
    }

    // Row records never change for a parsed table, so each table's are built once and shared; unnamed rows stay null. A bundle that
    // numbers the same file differently gets records of its own.
    private DataTableReference?[]? References(int tableId)
    {
        if (!_dataTables.TryGetValue(tableId, out (GameAsset GameAsset, Lazy<GameDataTable> Table) source))
            return null;

        GameDataTable table = source.Table.Value;

        if (!TableReferences.TryGetValue(table, out DataTableReference?[]? references))
            references = AddReferences(tableId, table, source.GameAsset.Fingerprint);

        bool numbered = references.Length is 0 || references[0] is not { } first || first.TableId == tableId;

        return numbered ? references : CreateReferences(tableId, table, source.GameAsset.Fingerprint);
    }

    private GameDataTableEntry? ResolveEntry(int id)
    {
        return TryResolveTableEntry(id, out GameDataTableEntry? entry) ? entry : null;
    }

    private GameDataTableEntry? ResolveEntry(string file, string name)
    {
        return TryResolveTableEntry(file, name, out GameDataTableEntry? entry) ? entry : null;
    }

    private IReadOnlyDictionary<string, LiteralValue>? ResolvePhysicalRow(string file, int index)
    {
        return index < 0
            ? null
            : !TryResolvePhysicalRows(file, out IReadOnlyList<IReadOnlyDictionary<string, LiteralValue>>? rows)
                ? null
                : index < rows.Count ? rows[index] : null;
    }

    private GameDataTable? ResolveTable(int id)
    {
        return _dataTables.TryGetValue(id, out (GameAsset GameAsset, Lazy<GameDataTable> Table) table)
            ? table.Table.Value
            : null;
    }

    private bool TryResolvePhysicalRows(string file, [NotNullWhen(true)] out IReadOnlyList<IReadOnlyDictionary<string, LiteralValue>>? rows)
    {
        rows = null;

        if (!_resourcesByFile.TryGetValue(file, out GameAsset? resource) || !resource.TryGetTable(out GameDataTable? table))
            return false;

        rows = TablePhysicalRows.GetValue(table,
            static parsed => [.. parsed.Entries.SelectMany(static entry => entry.Snapshots)]);

        return true;
    }

    private bool TryResolveTableEntry(int globalId, [NotNullWhen(true)] out GameDataTableEntry? entry)
    {
        if (globalId < GlobalIdTableSize)
        {
            entry = null;

            return false;
        }

        int tableId = globalId / GlobalIdTableSize;
        int rowIndex = globalId % GlobalIdTableSize;

        if (ResolveTable(tableId) is not { } table || rowIndex >= table.Entries.Count)
        {
            entry = null;

            return false;
        }

        entry = table.Entries[rowIndex];

        return true;
    }

    private bool TryResolveTableEntry(string file, string name, [NotNullWhen(true)] out GameDataTableEntry? entry)
    {
        entry = null;

        if (!_resourcesByFile.TryGetValue(file, out GameAsset? resource) || !resource.TryGetTable(out GameDataTable? table))
            return false;

        if (!TryFindRow(file, table, name, out int rowIndex))
            return false;

        entry = table.Entries[rowIndex];

        return true;
    }
}
