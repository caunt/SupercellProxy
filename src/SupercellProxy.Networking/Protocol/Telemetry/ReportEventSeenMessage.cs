using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Telemetry;

/// <summary>Reports that the player saw a live event.</summary>
/// <param name="EventName">Name of the live event.</param>
/// <param name="EventId">Id of the live event.</param>
/// <param name="VariantId">Variant of the live event the player got.</param>
/// <param name="SeenFrom">Name of the screen where the player saw the event.</param>
/// <param name="SeenCount">How many times the player has seen the event.</param>
public sealed record ReportEventSeenMessage(string? EventName, int EventId, int VariantId, string? SeenFrom, int SeenCount) : CodecMessage<ReportEventSeenMessage>, ICodecProvider<ReportEventSeenMessage>
{
    /// <inheritdoc />
    public static ICodec<ReportEventSeenMessage> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.OptionalUtf8String,
            static message => message.EventName,
            Codecs.VarInt,
            static message => message.EventId,
            Codecs.VarInt,
            static message => message.VariantId,
            Codecs.OptionalUtf8String,
            static message => message.SeenFrom,
            Codecs.VarInt,
            static message => message.SeenCount,
            static (eventName, eventId, variantId, source, @value) => new ReportEventSeenMessage(eventName,
                eventId,
                variantId,
                source,
                value)),
        new ReleaseLayout<ReportEventSeenMessage>(Release17499.Version,
            Codecs.Composite(Codecs.VarInt,
                static message => message.SeenCount,
                Codecs.VarInt,
                static message => message.EventId,
                Codecs.VarInt,
                static message => message.VariantId,
                Codecs.OptionalUtf8String,
                static message => message.EventName,
                Codecs.OptionalUtf8String,
                static message => message.SeenFrom,
                static (@value, eventId, variantId, eventName, source) => new ReportEventSeenMessage(eventName,
                    eventId,
                    variantId,
                    source,
                    value))));
}
