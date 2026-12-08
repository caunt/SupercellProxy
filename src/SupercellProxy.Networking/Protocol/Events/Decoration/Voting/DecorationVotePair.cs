using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;
using SupercellProxy.Networking.Protocol.Decorations;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Voting;

/// <summary>Two decoration designs of one event offered for a vote.</summary>
/// <param name="EventId">The decoration event id.</param>
/// <param name="Left">The design shown on the left.</param>
/// <param name="Right">The design shown on the right.</param>
/// <param name="EventVariantId">The decoration event variant id.</param>
public sealed record DecorationVotePair(int EventId, DecorationDesign? Left, DecorationDesign? Right, int EventVariantId) : ICodecProvider<DecorationVotePair>
{
    /// <inheritdoc />
    /// <remarks>
    /// Releases before 1.74.99 send variant, left, right and event; release 1.74.99 sends event, left, variant and right. Native saves the
    /// same fields under <c>left</c>, <c>right</c>, <c>eventId</c> and <c>eventVariantId</c>.
    /// </remarks>
    public static ICodec<DecorationVotePair> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
            static value => value.EventVariantId,
            Codecs.Optional(DecorationDesign.Codec),
            static value => value.Left,
            Codecs.Optional(DecorationDesign.Codec),
            static value => value.Right,
            Codecs.VarInt,
            static value => value.EventId,
            static (eventVariantId, left, right, eventId) => new DecorationVotePair(eventId, left, right, eventVariantId)),
        new ReleaseLayout<DecorationVotePair>(Release17499.Version,
            Codecs.Composite(Codecs.VarInt,
                static value => value.EventId,
                Codecs.Optional(DecorationDesign.Codec),
                static value => value.Left,
                Codecs.VarInt,
                static value => value.EventVariantId,
                Codecs.Optional(DecorationDesign.Codec),
                static value => value.Right,
                static (eventId, left, eventVariantId, right) => new DecorationVotePair(eventId, left, right, eventVariantId))));
}
