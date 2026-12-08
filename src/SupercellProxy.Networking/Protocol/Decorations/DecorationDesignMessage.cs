using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Decorations;

/// <summary>
/// Answers <see cref="RequestDecorationDesignMessage"/> with one design for the photo album: the album finds its slot by the design's
/// designer and the two event keys, and fills it in.
/// </summary>
/// <param name="Name">A name the album stores with the slot but never shows.</param>
/// <param name="Design">The design and its designer; <see langword="null"/> when the entry carries none.</param>
/// <param name="EventId">The album slot's first key, read as the decoration event the design was made for.</param>
/// <param name="SubmissionTime">When the design was submitted, in Unix seconds; the album shows its date.</param>
/// <param name="EventName">The name of the event, shown with the design.</param>
/// <param name="EventVariantId">The album slot's second key, read as the variant of that event.</param>
public sealed record DecorationDesignMessage(string? Name, DecorationDesign? Design, int EventId, int SubmissionTime, string? EventName, int EventVariantId)
    : CodecMessage<DecorationDesignMessage>, ICodecProvider<DecorationDesignMessage>
{
    /// <inheritdoc />
    /// <remarks>
    /// Release 1.72.86 sends submission time, design, event name, event, variant and name; release 1.73.81 sends name, design, event,
    /// submission time, event name and variant; release 1.74.99 sends submission time, design, event, variant, event name and name.
    /// </remarks>
    public static ICodec<DecorationDesignMessage> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
            static message => message.SubmissionTime,
            Codecs.Optional(DecorationDesign.Codec),
            static message => message.Design,
            Codecs.OptionalUtf8String,
            static message => message.EventName,
            Codecs.VarInt,
            static message => message.EventId,
            Codecs.VarInt,
            static message => message.EventVariantId,
            Codecs.OptionalUtf8String,
            static message => message.Name,
            static (submissionTime, design, eventName, eventId, eventVariantId, name) => new DecorationDesignMessage(name,
                design,
                eventId,
                submissionTime,
                eventName,
                eventVariantId)),
        new ReleaseLayout<DecorationDesignMessage>(Release17381.Version,
            Codecs.Composite(Codecs.OptionalUtf8String,
                static message => message.Name,
                Codecs.Optional(DecorationDesign.Codec),
                static message => message.Design,
                Codecs.VarInt,
                static message => message.EventId,
                Codecs.VarInt,
                static message => message.SubmissionTime,
                Codecs.OptionalUtf8String,
                static message => message.EventName,
                Codecs.VarInt,
                static message => message.EventVariantId,
                static (name, design, eventId, submissionTime, eventName, eventVariantId) => new DecorationDesignMessage(name,
                    design,
                    eventId,
                    submissionTime,
                    eventName,
                    eventVariantId))),
        new ReleaseLayout<DecorationDesignMessage>(Release17499.Version,
            Codecs.Composite(Codecs.VarInt,
                static message => message.SubmissionTime,
                Codecs.Optional(DecorationDesign.Codec),
                static message => message.Design,
                Codecs.VarInt,
                static message => message.EventId,
                Codecs.VarInt,
                static message => message.EventVariantId,
                Codecs.OptionalUtf8String,
                static message => message.EventName,
                Codecs.OptionalUtf8String,
                static message => message.Name,
                static (submissionTime, design, eventId, eventVariantId, eventName, name) => new DecorationDesignMessage(name,
                    design,
                    eventId,
                    submissionTime,
                    eventName,
                    eventVariantId))));
}
