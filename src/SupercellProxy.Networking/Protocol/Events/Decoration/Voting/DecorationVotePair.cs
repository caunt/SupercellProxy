using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;
using SupercellProxy.Networking.Protocol.Decorations;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Voting;

/// <summary>Two decoration designs of one event offered for a vote.</summary>
/// <param name="EventId">The decoration event id.</param>
/// <param name="First">The first candidate design.</param>
/// <param name="Second">The second candidate design.</param>
/// <param name="EventVariantId">The decoration event variant id.</param>
public sealed record DecorationVotePair(int EventId, DecorationDesign? First, DecorationDesign? Second, int EventVariantId) : ICodecProvider<DecorationVotePair>
{
    /// <inheritdoc />
    /// <remarks>Releases before 1.74.99 send event, first, second and variant; release 1.74.99 sends variant, first, event and second.</remarks>
    public static ICodec<DecorationVotePair> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
            static value => value.EventId,
            Codecs.Optional(DecorationDesign.Codec),
            static value => value.First,
            Codecs.Optional(DecorationDesign.Codec),
            static value => value.Second,
            Codecs.VarInt,
            static value => value.EventVariantId,
            static (eventId, first, second, eventVariantId) => new DecorationVotePair(eventId, first, second, eventVariantId)),
        new ReleaseLayout<DecorationVotePair>(Release17499.Version,
            Codecs.Composite(Codecs.VarInt,
                static value => value.EventVariantId,
                Codecs.Optional(DecorationDesign.Codec),
                static value => value.First,
                Codecs.VarInt,
                static value => value.EventId,
                Codecs.Optional(DecorationDesign.Codec),
                static value => value.Second,
                static (eventVariantId, first, eventId, second) => new DecorationVotePair(eventId,
                    first,
                    second,
                    eventVariantId))));
}
