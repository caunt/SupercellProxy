using SupercellProxy.Networking.Protocol.Friends.Entries;
using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Helpers;

/// <summary>Answers RequestHelpersMessage with the social profiles shown in the follower bar.</summary>
/// <param name="Helpers">Profiles of the players who helped; <see langword="null"/> when the list is absent.</param>
public sealed record HelperListMessage(ReadOnlyMemory<FriendEntry>? Helpers) : CodecMessage<HelperListMessage>, ICodecProvider<HelperListMessage>
{
    /// <inheritdoc />
    public static ICodec<HelperListMessage> Codec { get; } = Codecs.Composite(Codecs.NullableMemory(FriendEntry.Codec),
        static message => message.Helpers,
        static helpers => new HelperListMessage(helpers));
}
