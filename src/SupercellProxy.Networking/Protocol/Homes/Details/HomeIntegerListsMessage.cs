using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Homes.Details;

/// <summary>Returns two optional, parallel integer lists associated with one home.</summary>
/// <param name="EventIds">Event id of each photo-album design slot this home has.</param>
/// <param name="EventVariantIds">Event variant id of each design slot, matched to EventIds by index.</param>
/// <param name="HomeId">Home the lists belong to, answering an earlier <see cref="RequestHomeIntegerListsMessage"/>; <see langword="null"/> when absent.</param>
public sealed record HomeIntegerListsMessage(ImmutableArray<int>? EventIds, ImmutableArray<int>? EventVariantIds, LongId? HomeId) : CodecMessage<HomeIntegerListsMessage>, ICodecProvider<HomeIntegerListsMessage>
{
    /// <inheritdoc />
    public static ICodec<HomeIntegerListsMessage> Codec { get; } = Codecs.Complete(Codecs.Composite(Codecs.OptionalValue(Codecs.Array(Codecs.VarInt, CollectionCount.Bounded)),
            static message => message.EventIds,
            Codecs.OptionalValue(Codecs.Array(Codecs.VarInt, CollectionCount.Bounded)),
            static message => message.EventVariantIds,
            Codecs.OptionalLongId,
            static message => message.HomeId,
            static (eventIds, eventVariantIds, homeId) => new HomeIntegerListsMessage(eventIds, eventVariantIds, homeId)),
        trailingDataMessage: "The home integer lists have trailing data.");

    /// <summary>Omits the home identifier and list contents from routine diagnostics.</summary>
    /// <returns>Always the type name <c>HomeIntegerListsMessage</c>, whatever the message holds.</returns>
    public override string ToString()
    {
        return nameof(HomeIntegerListsMessage);
    }
}
