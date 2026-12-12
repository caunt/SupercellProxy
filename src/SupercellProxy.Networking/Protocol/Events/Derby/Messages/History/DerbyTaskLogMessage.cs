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
            static message => message.FirstEntries,
            Codecs.NullableArray(DerbyMemberTaskLogEntry.Codec, CollectionCount.VarInt.WithStrictAbsence()),
            static message => message.SecondEntries,
            Codecs.VarInt,
            static message => message.DerbyType,
            Codecs.VarInt,
            static message => message.Value1,
            static (firstEntries, secondEntries, derbyType, value1) => new DerbyTaskLogMessage
            {
                FirstEntries = firstEntries,
                SecondEntries = secondEntries,
                DerbyType = derbyType,
                Value1 = value1,
            }),
        trailingDataMessage: "The derby message has trailing data.");

    /// <summary>Gets or sets the kind of derby the log belongs to; for kind 4 the log adds a header row showing <see cref="Value1"/>.</summary>
    /// <value>The var-int written after <see cref="SecondEntries"/>.</value>
    public int DerbyType { get; init; }

    /// <summary>Gets or sets the first optional collection in native order.</summary>
    /// <value>The member rows of the first list in the reply, or <see langword="null"/> when native wrote the -1 absent count; which tab of the log it fills is not yet identified.</value>
    public ImmutableArray<DerbyMemberTaskLogEntry>? FirstEntries { get; init; }

    /// <summary>Gets or sets the second optional collection in native order.</summary>
    /// <value>The member rows of the second list, read right after <see cref="FirstEntries"/>, or <see langword="null"/> when native wrote the -1 absent count.</value>
    public ImmutableArray<DerbyMemberTaskLogEntry>? SecondEntries { get; init; }

    /// <summary>Gets or sets the number shown in the header row the log adds for derby kind 4.</summary>
    /// <value>The var-int that ends the reply, written after <see cref="DerbyType"/>.</value>
    public int Value1 { get; init; }

    /// <summary>Omits member details from diagnostic text.</summary>
    /// <returns>The type name <c>DerbyTaskLogMessage</c> alone, so member identifiers and names never reach logs.</returns>
    public override string ToString()
    {
        return nameof(DerbyTaskLogMessage);
    }
}
