using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Team;

/// <summary>Sends an emote to a Farm Together teammate; <see cref="FarmTogetherRequestResultMessage"/> reports the outcome.</summary>
/// <param name="RecipientId">Account id of the teammate who receives the emote.</param>
/// <param name="EmoteId">Which emote was chosen on the emote screen.</param>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record SendFarmTogetherEmoteMessage(LongId? RecipientId, int EmoteId, int EventId) : CodecMessage<SendFarmTogetherEmoteMessage>, ICodecProvider<SendFarmTogetherEmoteMessage>
{
    /// <inheritdoc />
    public static ICodec<SendFarmTogetherEmoteMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalLongId,
        static message => message.RecipientId,
        Codecs.VarInt,
        static message => message.EmoteId,
        Codecs.VarInt,
        static message => message.EventId,
        static (recipientId, emoteId, eventId) => new SendFarmTogetherEmoteMessage(recipientId, emoteId, eventId));
}
