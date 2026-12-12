using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Town;

/// <summary>Carries two town passenger values; the client ignores it.</summary>
/// <param name="Status">First number of the message; the client decodes it and ignores the message.</param>
/// <param name="Reason">Second number of the message; ignored like the first.</param>
public sealed record TownPassengerStateMessage(int Status, int Reason) : CodecMessage<TownPassengerStateMessage>, ICodecProvider<TownPassengerStateMessage>
{
    /// <inheritdoc />
    public static ICodec<TownPassengerStateMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.Status,
        Codecs.VarInt,
        static message => message.Reason,
        static (status, reason) => new TownPassengerStateMessage(status, reason));
}
