using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Decorations;

/// <summary>Delivers a decoration design entry to the design manager.</summary>
/// <param name="Name">Name the design entry is stored under in the design manager.</param>
/// <param name="Design">The design's picture and author; <see langword="null"/> when the entry carries none.</param>
/// <param name="Value0">First number after the design; its meaning is not identified.</param>
/// <param name="Value1">Second number after the design; not identified.</param>
/// <param name="Text">Text sent with the entry; its role is not identified.</param>
/// <param name="Value2">Number that closes the message; not identified.</param>
public sealed record DecorationDesignMessage(string? Name, DecorationDesign? Design, int Value0, int Value1, string? Text, int Value2) : CodecMessage<DecorationDesignMessage>, ICodecProvider<DecorationDesignMessage>
{
    /// <inheritdoc />
    /// <remarks>
    /// Release 1.72.86 sends value 1, design, text, value 0, value 2 and name; release 1.73.81 sends name, design, value 0, value 1, text and
    /// value 2; release 1.74.99 sends value 1, design, value 0, value 2, text and name.
    /// </remarks>
    public static ICodec<DecorationDesignMessage> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
            static message => message.Value1,
            Codecs.Optional(DecorationDesign.Codec),
            static message => message.Design,
            Codecs.OptionalUtf8String,
            static message => message.Text,
            Codecs.VarInt,
            static message => message.Value0,
            Codecs.VarInt,
            static message => message.Value2,
            Codecs.OptionalUtf8String,
            static message => message.Name,
            static (value1, design, text, value0, value2, name) => new DecorationDesignMessage(name,
                design,
                value0,
                value1,
                text,
                value2)),
        new ReleaseLayout<DecorationDesignMessage>(Release17381.Version,
            Codecs.Composite(Codecs.OptionalUtf8String,
                static message => message.Name,
                Codecs.Optional(DecorationDesign.Codec),
                static message => message.Design,
                Codecs.VarInt,
                static message => message.Value0,
                Codecs.VarInt,
                static message => message.Value1,
                Codecs.OptionalUtf8String,
                static message => message.Text,
                Codecs.VarInt,
                static message => message.Value2,
                static (name, design, value0, value1, text, value2) => new DecorationDesignMessage(name,
                    design,
                    value0,
                    value1,
                    text,
                    value2))),
        new ReleaseLayout<DecorationDesignMessage>(Release17499.Version,
            Codecs.Composite(Codecs.VarInt,
                static message => message.Value1,
                Codecs.Optional(DecorationDesign.Codec),
                static message => message.Design,
                Codecs.VarInt,
                static message => message.Value0,
                Codecs.VarInt,
                static message => message.Value2,
                Codecs.OptionalUtf8String,
                static message => message.Text,
                Codecs.OptionalUtf8String,
                static message => message.Name,
                static (value1, design, value0, value2, text, name) => new DecorationDesignMessage(name,
                    design,
                    value0,
                    value1,
                    text,
                    value2))));
}
