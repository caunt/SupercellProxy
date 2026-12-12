using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Mail;

/// <summary>Collects all letters in the mailbox.</summary>
/// <param name="IsPostmanRequest">Whether the postman asks for the letters (<see langword="true"/>) rather than the player opening the letters popup (<see langword="false"/>). The popup sends <see langword="false"/> only once per session.</param>
public sealed record CollectAllLettersMessage(bool IsPostmanRequest) : CodecMessage<CollectAllLettersMessage>, ICodecProvider<CollectAllLettersMessage>
{
    /// <inheritdoc />
    public static ICodec<CollectAllLettersMessage> Codec { get; } = Codecs.Composite(Codecs.Boolean,
        static message => message.IsPostmanRequest,
        static shuffle => new CollectAllLettersMessage(shuffle));
}
