using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods;

/// <summary>
/// Clientbound neighbourhood ranking lists: scored neighbourhood profiles and two lists of scored ids; all three are empty in most
/// captures.
/// </summary>
public sealed record NeighborhoodListsMessage : CodecMessage<NeighborhoodListsMessage>, ICodecProvider<NeighborhoodListsMessage>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodListsMessage> Codec { get; } = Codecs.Complete(Codecs.Composite(Codecs.NullableArray(NeighborhoodIdValue.Codec,
                CollectionCount.VarInt.WithStrictAbsence()),
            static message => message.SampledEntries,
            Codecs.NullableArray(NeighborhoodIdValue.Codec, CollectionCount.VarInt.WithStrictAbsence()),
            static message => message.TopEntries,
            Codecs.NullableArray(NeighborhoodHeaderEntryValue.Codec, CollectionCount.VarInt.WithStrictAbsence()),
            static message => message.Profiles,
            Codecs.VarInt,
            static message => message.Revision,
            static (sampledEntries, topEntries, profiles, value) => new NeighborhoodListsMessage
            {
                SampledEntries = sampledEntries,
                TopEntries = topEntries,
                Profiles = profiles,
                Revision = value,
            }),
        trailingDataMessage: "The neighborhood lists contain trailing data.");

    /// <summary>Gets or sets the neighbourhood profiles with a score each, sorted from the highest score in the captures.</summary>
    /// <value>The third list on the wire, with a VarInt count; <see langword="null"/> when the server writes it as absent.</value>
    public ImmutableArray<NeighborhoodHeaderEntryValue>? Profiles { get; init; }

    /// <summary>Gets or sets the number that ends the message; 0 when the lists are empty.</summary>
    /// <value>The VarInt that ends the message; any bytes after it fail the decode.</value>
    public int Revision { get; init; }

    /// <summary>Gets or sets a sample of 20 neighbourhood ids with a number each (2 to about 2300), a different unsorted set in every capture.</summary>
    /// <value>The first list on the wire, with a VarInt count; <see langword="null"/> when the server writes it as absent.</value>
    public ImmutableArray<NeighborhoodIdValue>? SampledEntries { get; init; }

    /// <summary>Gets or sets the top 20 neighbourhood ids with a large number each, sorted from the highest; the same ids lead every capture and the numbers only grow.</summary>
    /// <value>The second list on the wire, with a VarInt count; <see langword="null"/> when the server writes it as absent.</value>
    public ImmutableArray<NeighborhoodIdValue>? TopEntries { get; init; }

    /// <summary>Returns only the message name, without the lists.</summary>
    /// <returns>Always <c>NeighborhoodListsMessage</c>, so logs never show the listed ids or profiles.</returns>
    public override string ToString()
    {
        return nameof(NeighborhoodListsMessage);
    }
}
