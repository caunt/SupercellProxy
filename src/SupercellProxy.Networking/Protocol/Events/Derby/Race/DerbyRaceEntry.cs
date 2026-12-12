using System.Collections.Immutable;
using System.Runtime.InteropServices;

using SupercellProxy.Networking.Protocol.Neighborhoods.Directory;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Race;

/// <summary>Preserves one neighborhood's complete native derby race entry.</summary>
public sealed record DerbyRaceEntry : ICodecProvider<DerbyRaceEntry>
{
    /// <summary>Gets the number of fixed native values following the neighborhood name.</summary>
    public const int RetainedValueCount = 28;

    private const int RankFieldIndex = 0;
    private const int ScoreFieldIndex = 1;

    /// <inheritdoc />
    public static ICodec<DerbyRaceEntry> Codec { get; } = Codecs.Composite(NeighborhoodBadge.Codec,
        static entry => entry.Badge,
        Codecs.LongId,
        static entry => entry.InstanceId,
        Codecs.LongId,
        static entry => entry.EntryId,
        Codecs.LongId,
        static entry => entry.NeighborhoodId,
        Codecs.VarInt,
        static entry => entry.Revision,
        Codecs.OptionalUtf8String,
        static entry => entry.NeighborhoodName,
        Codecs.FixedArray(Codecs.VarInt, RetainedValueCount),
        static entry => entry.Values,
        Codecs.Optional(DerbyResultEntries.Codec),
        static entry => entry.Results,
        static (badge, instanceId, entryId, neighborhoodId, value, neighborhoodName, values, results) => new DerbyRaceEntry
        {
            Badge = badge,
            InstanceId = instanceId,
            EntryId = entryId,
            NeighborhoodId = neighborhoodId,
            Revision = value,
            NeighborhoodName = neighborhoodName,
            Values = values,
            Results = results,
        });

    /// <summary>Gets or sets the racing neighborhood's emblem.</summary>
    /// <value>The background, pattern and symbol written first in the entry.</value>
    public NeighborhoodBadge Badge { get; init; } = new(Background: 0, Pattern: 0, Symbol: 0);

    /// <summary>Gets or sets the server id of this race row; unique per row (ids step by 1000 in captures). The client keeps it but never reads it.</summary>
    /// <value>The identifier written between <see cref="InstanceId"/> and <see cref="NeighborhoodId"/>.</value>
    public LongId EntryId { get; init; }

    /// <summary>Gets or sets the derby instance used to identify this race entry.</summary>
    /// <value>The identifier of the derby race instance this entry belongs to, the same kind of identifier a race-page request selects.</value>
    public LongId InstanceId { get; init; }

    /// <summary>Gets or sets the neighborhood identifier.</summary>
    /// <value>The identifier of the neighborhood racing in this entry.</value>
    public LongId NeighborhoodId { get; init; }

    /// <summary>Gets or sets the neighborhood's display name.</summary>
    /// <value>The name shown on the race page, or <see langword="null"/> when native wrote the absent-string marker.</value>
    public string? NeighborhoodName { get; init; }

    /// <summary>Gets the score used by the native race ordering.</summary>
    /// <value>The second element of <see cref="Values"/>, the neighborhood's score in the race; it changes only when <see cref="Values"/> is replaced.</value>
    public int RaceScore => Values[ScoreFieldIndex];

    /// <summary>Gets the neighborhood's race rank.</summary>
    /// <value>The first element of <see cref="Values"/>, the neighborhood's place in the race; <see cref="With(int)"/> returns a copy with a different rank.</value>
    public int Rank => Values[RankFieldIndex];

    /// <summary>Gets or sets the optional end-of-derby result collection.</summary>
    /// <value>The result rows that close the entry once the derby has ended, or <see langword="null"/> when the presence flag before them is clear.</value>
    public DerbyResultEntries? Results { get; init; }

    /// <summary>Gets or sets the number sent after the ids; 1 in every capture and never read by the client.</summary>
    /// <value>The var-int written after <see cref="NeighborhoodId"/> and before <see cref="NeighborhoodName"/>.</value>
    public int Revision { get; init; }

    /// <summary>Gets or sets the race row's 28 numbers: index 5 is the neighbourhood's place in the previous update; indexes 6 to 8 are three totals, each the sum of the matching column of the four triples at indexes 12 to 23; 9 to 11 are a separate triple; 2 to 4 and 24 to 27 are 0 in every capture. The client reads none of them directly.</summary>
    /// <value>Exactly <see cref="RetainedValueCount"/> var-ints, where index 0 is <see cref="Rank"/> and index 1 is <see cref="RaceScore"/>, as the summary describes; writing an array of any other length throws <see cref="InvalidDataException"/>. It defaults to 28 zeros.</value>
    public ImmutableArray<int> Values { get; init; } = ImmutableCollectionsMarshal.AsImmutableArray(new int[RetainedValueCount]);

    /// <summary>Omits neighborhood details from diagnostic text.</summary>
    /// <returns>The type name <c>DerbyRaceEntry</c> alone, so the neighborhood name and identifiers never reach logs.</returns>
    public override string ToString()
    {
        return nameof(DerbyRaceEntry);
    }

    /// <summary>Copies the entry with the rank assigned by the native race ordering.</summary>
    /// <param name="rank">The place to store in the first element of <see cref="Values"/>; it is stored as given, without range checks.</param>
    /// <returns>A new entry equal to this one except that <see cref="Rank"/> is <paramref name="rank"/>; the values array is copied, so this entry is left unchanged.</returns>
    public DerbyRaceEntry With(int rank)
    {
        return this with
        {
            Values = Values.SetItem(RankFieldIndex, rank)
        };
    }
}
