using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>Asks the server to scratch a card of a bonus round; the server answers with RevealBonusRoundSlotServerCommand.</summary>
/// <param name="BonusRoundId">The bonus round's id in its manager.</param>
/// <param name="Round">The round being scratched.</param>
/// <param name="SlotIndex">The card position scratched.</param>
/// <param name="EventId">The live event of the bonus round's host; the Valley ignores it.</param>
/// <param name="Kind">The bonus round's host: 0 the Valley, 1 a County Fair, 2 a task event.</param>
public sealed record ScratchBonusRoundSlotMessage(int BonusRoundId, int Round, int SlotIndex, int EventId, int Kind) : CodecMessage<ScratchBonusRoundSlotMessage>, ICodecProvider<ScratchBonusRoundSlotMessage>
{
    /// <inheritdoc />
    public static ICodec<ScratchBonusRoundSlotMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.BonusRoundId,
        Codecs.VarInt,
        static message => message.Round,
        Codecs.VarInt,
        static message => message.SlotIndex,
        Codecs.VarInt,
        static message => message.EventId,
        Codecs.VarInt,
        static message => message.Kind,
        static (bonusRoundId, round, slotIndex, eventId, kind) => new ScratchBonusRoundSlotMessage(bonusRoundId,
            round,
            slotIndex,
            eventId,
            kind));
}
