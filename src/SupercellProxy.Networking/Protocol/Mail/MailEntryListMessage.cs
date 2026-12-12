using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Mail;

/// <summary>Lists mail entries; the client ignores it.</summary>
/// <param name="Entries">The letters listed; <see langword="null"/> when the list is absent.</param>
/// <param name="HasMore">Switch sent after the list; the client never reads it (it ignores the whole message).</param>
public sealed record MailEntryListMessage(ReadOnlyMemory<MailEntry>? Entries, bool HasMore) : CodecMessage<MailEntryListMessage>, ICodecProvider<MailEntryListMessage>
{
    /// <inheritdoc />
    public static ICodec<MailEntryListMessage> Codec { get; } = Codecs.Composite(Codecs.NullableMemory(MailEntry.Codec),
        static message => message.Entries,
        Codecs.Boolean,
        static message => message.HasMore,
        static (entries, flag) => new MailEntryListMessage(entries, flag));
}
