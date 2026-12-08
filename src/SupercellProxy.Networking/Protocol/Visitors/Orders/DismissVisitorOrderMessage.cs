using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Orders;

/// <summary>Reports that a visitor's order window was closed without deciding: the farm visitor popup's cancel button, or the People Quest V2 visitor screen closing while its quest is offered but not accepted.</summary>
/// <param name="VisitorObjectGlobalId">Game object id of the visitor standing on the farm; the People Quest V2 screen sends 0.</param>
/// <param name="VisitorGlobalId">Data id of the visitor (people.csv).</param>
public sealed record DismissVisitorOrderMessage(int VisitorObjectGlobalId, int VisitorGlobalId) : CodecMessage<DismissVisitorOrderMessage>, ICodecProvider<DismissVisitorOrderMessage>
{
    /// <inheritdoc />
    public static ICodec<DismissVisitorOrderMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.VisitorObjectGlobalId,
        Codecs.VarInt,
        static message => message.VisitorGlobalId,
        static (visitorObjectGlobalId, visitorGlobalId) => new DismissVisitorOrderMessage(visitorObjectGlobalId, visitorGlobalId));
}
