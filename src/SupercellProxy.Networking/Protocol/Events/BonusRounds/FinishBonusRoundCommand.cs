using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>
/// Finishes a scratch-card bonus round (execute 0x1004bdc70): when collecting, native grants every revealed prize of every round, then marks
/// the bonus round claimed.
/// </summary>
/// <param name="BonusRoundId">The bonus round's id in its manager.</param>
/// <param name="CollectRewards">Whether the revealed prizes are granted; native refuses collecting after an unpaid bomb or with no prize.</param>
/// <param name="Kind">The bonus round's host: 0 the Valley, 1 a County Fair, 2 a task event.</param>
/// <param name="EventId">The live event of the bonus round's host; the Valley ignores it.</param>
public sealed record FinishBonusRoundCommand(int BonusRoundId, bool CollectRewards, int Kind, int EventId) : CodecCommand<FinishBonusRoundCommand>, ICommandCodecProvider<FinishBonusRoundCommand>
{
    /// <inheritdoc />
    public static CommandCodec<FinishBonusRoundCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.BonusRoundId,
        Codecs.Boolean,
        static command => command.CollectRewards,
        Codecs.VarInt,
        static command => command.Kind,
        Codecs.VarInt,
        static command => command.EventId,
        static (bonusRoundId, collectRewards, kind, eventId) => new FinishBonusRoundCommand(bonusRoundId,
            collectRewards,
            kind,
            eventId)));
}
