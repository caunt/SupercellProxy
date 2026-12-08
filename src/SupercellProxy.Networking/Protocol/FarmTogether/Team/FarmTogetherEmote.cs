using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Team;

/// <summary>An emote a Farm Together teammate sent, as listed in <see cref="FarmTogetherStateMessage"/>; the client shows each sender's newest one once and then reports it with <see cref="MarkFarmTogetherEmoteShownCommand"/>.</summary>
/// <param name="EmoteId">Which emote was sent.</param>
/// <param name="Timestamp">When it was sent; the client compares it with the newest emote already shown from that sender.</param>
/// <param name="SenderId">Account id of the teammate who sent it.</param>
public sealed record FarmTogetherEmote(int EmoteId, long Timestamp, LongId? SenderId) : ICodecProvider<FarmTogetherEmote>
{
    /// <inheritdoc />
    public static ICodec<FarmTogetherEmote> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.EmoteId,
        Codecs.VarLong,
        static value => value.Timestamp,
        Codecs.OptionalLongId,
        static value => value.SenderId,
        static (emoteId, timestamp, senderId) => new FarmTogetherEmote(emoteId, timestamp, senderId));
}
