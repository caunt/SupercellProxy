using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Homes;

/// <summary>
/// Represents the <c language="csharp">VisitHomeMessage</c> protocol message.
/// </summary>
public sealed record VisitHomeMessage : CodecMessage<VisitHomeMessage>, ICodecProvider<VisitHomeMessage>
{
    /// <inheritdoc />
    public static ICodec<VisitHomeMessage> Codec { get; } = Codecs.Composite(Codecs.Byte,
        static message => message.LeadingByte,
        Codecs.Byte,
        static message => message.TrailingByte,
        static (leadingByte, trailingByte) => new VisitHomeMessage
        {
            LeadingByte = leadingByte,
            TrailingByte = trailingByte
        });

    /// <summary>Gets or sets the first byte of the 1.72.86 visit request; 1 in the only capture. Gone from later protocols, so no client code can be checked.</summary>
    /// <value>One raw byte at wire position 0, kept as received so the message can be forwarded unchanged; the message exists only in the 1.72.86 protocol.</value>
    public required byte LeadingByte { get; init; }

    /// <summary>Gets or sets the second byte; 2 in the only capture.</summary>
    /// <value>One raw byte at wire position 1, read right after <see cref="LeadingByte"/> and kept as received.</value>
    public required byte TrailingByte { get; init; }
}
