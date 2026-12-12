using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Recipients;

/// <summary>Delivers the recipient settings to the social manager.</summary>
/// <param name="ReceivesFriendRequests">Whether the player accepts in-game friend requests.</param>
/// <param name="PendingFriendRequestCount">Number of friend requests waiting; the friends button shows a badge while it is above 0.</param>
public sealed record RecipientSettingsMessage(bool ReceivesFriendRequests, int PendingFriendRequestCount) : CodecMessage<RecipientSettingsMessage>, ICodecProvider<RecipientSettingsMessage>
{
    /// <inheritdoc />
    public static ICodec<RecipientSettingsMessage> Codec { get; } = Codecs.Composite(Codecs.Boolean,
        static message => message.ReceivesFriendRequests,
        Codecs.VarInt,
        static message => message.PendingFriendRequestCount,
        static (flag, @value) => new RecipientSettingsMessage(flag, value));
}
