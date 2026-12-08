using SupercellProxy.Networking.Protocol.Events.Decoration.Gallery;
using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Decorations;

/// <summary>
/// Asks the server for one design for the photo album; <see cref="DecorationDesignMessage"/> answers it. The album keys a design by its event,
/// its variant and its designer.
/// </summary>
/// <param name="EventId">The album slot's first key, read as the decoration event the design was made for.</param>
/// <param name="DesignId">The designer, which identifies the design within the event.</param>
/// <param name="EventVariantId">The album slot's second key, read as the variant of that event.</param>
/// <remarks>
/// Native never names the two keys; the event-before-variant reading follows the featured-design request and the vote pair, whose fields sit
/// in the same order.
/// </remarks>
public sealed record RequestDecorationDesignMessage(int EventId, DesignAvatarId? DesignId, int EventVariantId)
    : CodecMessage<RequestDecorationDesignMessage>, ICodecProvider<RequestDecorationDesignMessage>
{
    /// <inheritdoc />
    /// <remarks>
    /// Releases 1.72.86 and 1.74.99 send event, variant and designer; release 1.73.81 sends variant, designer and event.
    /// </remarks>
    public static ICodec<RequestDecorationDesignMessage> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
            static message => message.EventId,
            Codecs.VarInt,
            static message => message.EventVariantId,
            Codecs.Optional(DesignAvatarId.Codec),
            static message => message.DesignId,
            static (eventId, eventVariantId, designId) => new RequestDecorationDesignMessage(eventId, designId, eventVariantId)),
        new ReleaseLayout<RequestDecorationDesignMessage>(Release17381.Version,
            Codecs.Composite(Codecs.VarInt,
                static message => message.EventVariantId,
                Codecs.Optional(DesignAvatarId.Codec),
                static message => message.DesignId,
                Codecs.VarInt,
                static message => message.EventId,
                static (eventVariantId, designId, eventId) => new RequestDecorationDesignMessage(eventId,
                    designId,
                    eventVariantId))),
        new ReleaseLayout<RequestDecorationDesignMessage>(Release17499.Version,
            Codecs.Composite(Codecs.VarInt,
                static message => message.EventId,
                Codecs.VarInt,
                static message => message.EventVariantId,
                Codecs.Optional(DesignAvatarId.Codec),
                static message => message.DesignId,
                static (eventId, eventVariantId, designId) => new RequestDecorationDesignMessage(eventId,
                    designId,
                    eventVariantId))));
}
