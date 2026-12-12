using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry;

/// <summary>Reports that the player followed a link out to the store.</summary>
/// <param name="RecipientId">Player the store purchase is for; the client skips the report when it is the player's own id.</param>
/// <param name="SecondaryId">Second id the store link carries; zero when there is none. What it identifies is not traced.</param>
/// <param name="Source">Which confirmation sent the player to the store: 1 or 2.</param>
public sealed record ReportStoreLinkOutMessage(LongId RecipientId, LongId SecondaryId, int Source) : CodecMessage<ReportStoreLinkOutMessage>, ICodecProvider<ReportStoreLinkOutMessage>
{
    /// <inheritdoc />
    public static ICodec<ReportStoreLinkOutMessage> Codec { get; } = Codecs.Composite(Codecs.LongId,
        static message => message.RecipientId,
        Codecs.LongId,
        static message => message.SecondaryId,
        Codecs.VarInt,
        static message => message.Source,
        static (recipientId, secondaryId, source) => new ReportStoreLinkOutMessage(recipientId, secondaryId, source));
}
