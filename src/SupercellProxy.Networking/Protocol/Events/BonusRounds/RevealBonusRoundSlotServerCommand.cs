using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>
/// The server's answer to a scratch (execute 0x1004be1c4), which native always accepts: with the given seed it picks one of the round's covered
/// slots, avoiding bombs after a continue or on a round's first scratch when bombs are not allowed first, and reveals it at the scratched
/// position.
/// </summary>
/// <param name="Kind">The bonus round's host: 0 the Valley, 1 a County Fair, 2 a task event.</param>
/// <param name="SlotIndex">The card position the player scratched.</param>
/// <param name="Seed">The seed of the reveal's private generator.</param>
/// <param name="EventId">The live event of the bonus round's host; the Valley ignores it.</param>
/// <param name="BonusRoundId">The bonus round's id in its manager.</param>
/// <param name="Round">The round scratched, which must be the bonus round's current round.</param>
public sealed record RevealBonusRoundSlotServerCommand(int Kind, int SlotIndex, int Seed, int EventId, int BonusRoundId, int Round) : CodecServerCommand<RevealBonusRoundSlotServerCommand>, ICommandCodecProvider<RevealBonusRoundSlotServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RevealBonusRoundSlotServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.Kind,
            Codecs.VarInt,
            static command => command.SlotIndex,
            Codecs.VarInt,
            static command => command.Seed,
            Codecs.VarInt,
            static command => command.EventId,
            Codecs.VarInt,
            static command => command.BonusRoundId,
            Codecs.VarInt,
            static command => command.Round,
            static (kind, slotIndex, seed, eventId, bonusRoundId, round) => new RevealBonusRoundSlotServerCommand(kind,
                slotIndex,
                seed,
                eventId,
                bonusRoundId,
                round)),
        CommandLayout.MetadataFirst);
}
