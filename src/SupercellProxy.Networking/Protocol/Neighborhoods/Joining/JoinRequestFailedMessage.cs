using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Joining;

/// <summary>Tells the player why their request to join a neighbourhood failed.</summary>
/// <param name="WaitSeconds">Seconds left before the player may ask again; used with results 4 (banned) and 5 (not allowed to join yet).</param>
/// <param name="Result">Why the join request failed: 1 neighbourhood not open, 2 request already sent, 3 level too low, 4 banned, 5 not allowed to join yet, 6 bad words in the request text; other codes show a generic failure.</param>
public sealed record JoinRequestFailedMessage(int WaitSeconds, int Result) : CodecMessage<JoinRequestFailedMessage>, ICodecProvider<JoinRequestFailedMessage>
{
    /// <inheritdoc />
    public static ICodec<JoinRequestFailedMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.WaitSeconds,
        Codecs.VarInt,
        static message => message.Result,
        static (@value, result) => new JoinRequestFailedMessage(value, result));
}
