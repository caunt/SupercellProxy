using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Messages.History;

/// <summary>Returns both native member collections for the neighborhood's derby task log.</summary>
public sealed record DerbyTaskLogMessage : CodecMessage<DerbyTaskLogMessage>, ICodecProvider<DerbyTaskLogMessage>
{
    /// <inheritdoc />
    public static ICodec<DerbyTaskLogMessage> Codec { get; } = Codecs.Complete(Codecs.Composite(Codecs.NullableArray(DerbyMemberTaskLogEntry.Codec,
                CollectionCount.VarInt.WithStrictAbsence()),
            static message => message.TaskEntries,
            Codecs.NullableArray(DerbyMemberTaskLogEntry.Codec, CollectionCount.VarInt.WithStrictAbsence()),
            static message => message.BingoEntries,
            Codecs.VarInt,
            static message => message.DerbyType,
            Codecs.VarInt,
            static message => message.TrashedTaskCount,
            static (taskEntries, bingoEntries, derbyType, trashedTaskCount) => new DerbyTaskLogMessage
            {
                TaskEntries = taskEntries,
                BingoEntries = bingoEntries,
                DerbyType = derbyType,
                TrashedTaskCount = trashedTaskCount,
            }),
        trailingDataMessage: "The derby message has trailing data.");

    /// <summary>Gets or sets the per-member rows of the bingo section: bingo lines and bingo points.</summary>
    /// <value>The member rows of the second list, read right after <see cref="TaskEntries"/>, or <see langword="null"/> when native wrote the -1 absent count.</value>
    public ImmutableArray<DerbyMemberTaskLogEntry>? BingoEntries { get; init; }

    /// <summary>Gets or sets the kind of derby the log belongs to; for kind 4 the log adds a 'Trashed tasks' row showing <see cref="TrashedTaskCount"/>.</summary>
    /// <value>The var-int written after <see cref="BingoEntries"/>.</value>
    public int DerbyType { get; init; }

    /// <summary>Gets or sets the per-member rows of the task log: tasks done, level and points.</summary>
    /// <value>The member rows of the first list in the reply, or <see langword="null"/> when native wrote the -1 absent count; which tab of the log it fills is not yet identified.</value>
    public ImmutableArray<DerbyMemberTaskLogEntry>? TaskEntries { get; init; }

    /// <summary>Gets or sets how many tasks the neighbourhood trashed in this derby; shown as "&lt;AMOUNT&gt; tasks" under "Trashed tasks in this derby:" only when DerbyType is 4.</summary>
    /// <value>The var-int that ends the reply, written after <see cref="DerbyType"/>.</value>
    public int TrashedTaskCount { get; init; }

    /// <summary>Omits member details from diagnostic text.</summary>
    /// <returns>The type name <c>DerbyTaskLogMessage</c> alone, so member identifiers and names never reach logs.</returns>
    public override string ToString()
    {
        return nameof(DerbyTaskLogMessage);
    }
}
