using System.Globalization;
using System.Runtime.InteropServices;

namespace SupercellProxy.Networking.Assets.Tables;

/// <summary>
/// Reads the game's CSV tables: quoted cells, a column-name row, a column-type row, and entries whose array columns continue on
/// unnamed lines.
/// </summary>
public static class GameDataTableParser
{
    /// <summary>
    /// Parses a whole table, converting each cell to the type its column declares and grouping continuation lines under their entry.
    /// </summary>
    /// <param name="csvText">Full text of the CSV file.</param>
    /// <returns>The table with its header and type rows and one entry per named line, in file order; blank lines are skipped and empty
    /// cells are left out of each line's values.</returns>
    /// <exception cref="FormatException">
    /// The text lacks the two header rows, a cell does not fit its column type, or a continuation line comes before any named line.
    /// </exception>
    /// <exception cref="ArgumentException"><paramref name="csvText"/> is <see langword="null"/>, empty or only white space.</exception>
    public static GameDataTable Parse(string csvText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(csvText);

        List<List<string>> rows = ParseMutableRows(csvText);

        if (rows.Count < 2)
            throw new FormatException(message: "Expected at least a header row and a type row.");

        List<string> headers = rows[index: 0];
        List<string> types = Normalize(rows[index: 1], headers.Count, rowIndex: 1);
        List<GameDataTableEntryBuilder> entryBuilders = [];
        GameDataTableEntryBuilder? currentEntryBuilder = null;

        for (int rowIndex = 2; rowIndex < rows.Count; rowIndex++)
        {
            List<string> row = Normalize(rows[rowIndex], headers.Count, rowIndex);

            if (IsEmpty(row))
                continue;

            Dictionary<string, LiteralValue> parsedValues = ParseSparseValues(headers, types, row);
            bool startsNewEntry = !string.IsNullOrWhiteSpace(row[index: 0]);

            if (startsNewEntry)
            {
                currentEntryBuilder = new GameDataTableEntryBuilder(headers, row[index: 0]);

                currentEntryBuilder.ApplyBaseRow(parsedValues);
                entryBuilders.Add(currentEntryBuilder);

                continue;
            }

            if (currentEntryBuilder is null)
            {
                throw new FormatException(string.Create(CultureInfo.InvariantCulture,
                    handler: $"Continuation row at index {rowIndex} appeared before any entry start row."));
            }

            currentEntryBuilder.ApplyContinuationRow(parsedValues);
        }

        List<GameDataTableEntry> entries = new(entryBuilders.Count);

        foreach (GameDataTableEntryBuilder entryBuilder in entryBuilders)
            entries.Add(entryBuilder.Build());

        return new GameDataTable(headers.AsReadOnly(), types.AsReadOnly(), entries.AsReadOnly());
    }

    /// <summary>
    /// Splits CSV text into its lines and raw cell strings, header rows included, without typing or grouping anything; useful for
    /// CSV files that are not game tables.
    /// </summary>
    /// <param name="csvText">Full text of the CSV file.</param>
    /// <returns>Every line as its list of cell strings with quotes removed, header rows first; empty for empty text. Lines keep their
    /// own cell counts, and blank lines inside the text are kept.</returns>
    public static IReadOnlyList<IReadOnlyList<string>> ParsePhysicalRows(string csvText)
    {
        return ParseMutableRows(csvText).AsReadOnly();
    }

    internal static List<List<string>> ParseMutableRows(string csvText)
    {
        ArgumentNullException.ThrowIfNull(csvText);

        List<List<string>> rows = [];
        List<string> currentRow = [];
        List<char> currentCell = [];
        bool insideQuotes = false;

        for (int index = 0; index < csvText.Length; index++)
        {
            char currentCharacter = csvText[index];

            if (insideQuotes)
            {
                AppendQuotedCharacter(csvText, ref index, currentCharacter, currentCell, ref insideQuotes);

                continue;
            }

            if (currentCharacter == '"')
            {
                insideQuotes = true;

                continue;
            }

            if (currentCharacter == ',')
            {
                currentRow.Add(new string(CollectionsMarshal.AsSpan(currentCell)));
                currentCell.Clear();

                continue;
            }

            if (currentCharacter == '\r')
                continue;

            if (currentCharacter == '\n')
            {
                currentRow.Add(new string(CollectionsMarshal.AsSpan(currentCell)));
                currentCell.Clear();
                rows.Add(currentRow);

                currentRow = [];

                continue;
            }

            currentCell.Add(currentCharacter);
        }

        return Complete(rows, currentRow, currentCell, insideQuotes);
    }

    private static void AppendQuotedCharacter(string csvText, ref int index, char currentCharacter, List<char> currentCell, ref bool insideQuotes)
    {
        if (currentCharacter != '"')
        {
            currentCell.Add(currentCharacter);

            return;
        }

        int nextIndex = index + 1;

        if (nextIndex < csvText.Length && csvText[nextIndex] == '"')
        {
            currentCell.Add(item: '"');

            index++;

            return;
        }

        insideQuotes = false;
    }

    private static List<List<string>> Complete(List<List<string>> rows, List<string> currentRow, List<char> currentCell, bool insideQuotes)
    {
        if (insideQuotes)
            throw new FormatException(message: "CSV ended while still inside a quoted field.");

        currentRow.Add(new string(CollectionsMarshal.AsSpan(currentCell)));

        if (currentRow.Count > 1 || currentRow[index: 0].Length > 0)
            rows.Add(currentRow);

        return rows;
    }

    private static bool IsEmpty(List<string> row)
    {
        foreach (string value in row)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return false;
        }

        return true;
    }

    private static List<string> Normalize(List<string> row, int expectedColumnCount, int rowIndex)
    {
        // Native reads only the header's columns. Release 1.74.99 ends many rows with empty cells past the header, which carry nothing;
        // a filled cell there still fails, since it would be data this parser cannot place.
        if (row.Count > expectedColumnCount && row.Skip(expectedColumnCount).All(string.IsNullOrEmpty))
            row.RemoveRange(expectedColumnCount, row.Count - expectedColumnCount);

        if (row.Count > expectedColumnCount)
        {
            throw new FormatException(string.Create(CultureInfo.InvariantCulture,
                handler: $"Row {rowIndex} has {row.Count} columns but the header declares {expectedColumnCount} columns."));
        }

        if (row.Count == expectedColumnCount)
            return row;

        List<string> normalizedRow = new(expectedColumnCount);

        normalizedRow.AddRange(row);

        while (normalizedRow.Count < expectedColumnCount)
            normalizedRow.Add(string.Empty);

        return normalizedRow;
    }

    private static bool ParseBoolean(string cellText)
    {
        string normalizedValue = cellText.Trim();

        return normalizedValue.Equals(value: "true", StringComparison.OrdinalIgnoreCase)
            || (!normalizedValue.Equals(value: "false", StringComparison.OrdinalIgnoreCase)
                && (normalizedValue is "1"
                    || (normalizedValue is "0"
                        ? false
                        : throw new FormatException(message: $"Cannot parse boolean value '{cellText}'."))));
    }

    private static Dictionary<string, LiteralValue> ParseSparseValues(List<string> headers, List<string> types, List<string> row)
    {
        Dictionary<string, LiteralValue> values = new(headers.Count, StringComparer.Ordinal);

        for (int index = 0; index < headers.Count; index++)
        {
            string cellText = row[index];

            if (string.IsNullOrWhiteSpace(cellText))
                continue;

            values[headers[index]] = ParseValue(cellText, types[index]);
        }

        return values;
    }

    private static LiteralValue ParseValue(string cellText, string declaredType)
    {
        string normalizedType = declaredType.Trim().ToUpperInvariant();

        return normalizedType switch
        {
            "INT" => new LiteralValue(int.Parse(cellText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture)),
            "LONG" => new LiteralValue(long.Parse(cellText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture)),
            "FLOAT" => new LiteralValue(float.Parse(cellText.Trim(),
                NumberStyles.Float | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture)),
            "DOUBLE" => new LiteralValue(double.Parse(cellText.Trim(),
                NumberStyles.Float | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture)),
            "BOOLEAN" or "BOOL" => new LiteralValue(ParseBoolean(cellText)),
            "STRING" => new LiteralValue(cellText),
            _ => new LiteralValue(cellText),
        };
    }
}
