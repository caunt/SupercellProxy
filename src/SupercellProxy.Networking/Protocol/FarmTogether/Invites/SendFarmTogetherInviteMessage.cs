using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>Invites a player to the Farm Together team; <see cref="Team.FarmTogetherRequestResultMessage"/> reports the outcome (1 invalid or expired, 2 team full, 3 not solo, 4 phase closed, 5 rate limited, 6 cap reached, 7 not eligible, 8 mutual invite).</summary>
/// <param name="PlayerId">Account id of the invited player.</param>
/// <param name="IsFriend">Whether the invited player is in the inviter's friend list.</param>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record SendFarmTogetherInviteMessage(LongId? PlayerId, bool IsFriend, int EventId) : CodecMessage<SendFarmTogetherInviteMessage>, ICodecProvider<SendFarmTogetherInviteMessage>
{
    /// <inheritdoc />
    public static ICodec<SendFarmTogetherInviteMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalLongId,
        static message => message.PlayerId,
        Codecs.Boolean,
        static message => message.IsFriend,
        Codecs.VarInt,
        static message => message.EventId,
        static (playerId, isFriend, eventId) => new SendFarmTogetherInviteMessage(playerId, isFriend, eventId));
}
