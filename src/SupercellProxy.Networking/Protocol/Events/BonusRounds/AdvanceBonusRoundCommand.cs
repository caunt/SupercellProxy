using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>
/// Moves a scratch-card bonus round on to its next round (execute 0x1004bd274) once the current round revealed enough prizes.
/// </summary>
/// <param name="EventId">The live event of the bonus round's host; the Valley ignores it.</param>
/// <param name="Kind">The bonus round's host: 0 the Valley, 1 a County Fair, 2 a task event.</param>
/// <param name="NextRound">The round to move to, one past the current round.</param>
/// <param name="BonusRoundId">The bonus round's id in its manager.</param>
public sealed record AdvanceBonusRoundCommand(int EventId, int Kind, int NextRound, int BonusRoundId) : CodecCommand<AdvanceBonusRoundCommand>, ICommandCodecProvider<AdvanceBonusRoundCommand>
{
    /// <inheritdoc />
    public static CommandCodec<AdvanceBonusRoundCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.EventId,
            Codecs.VarInt,
            static command => command.Kind,
            Codecs.VarInt,
            static command => command.NextRound,
            Codecs.VarInt,
            static command => command.BonusRoundId,
            static (eventId, kind, nextRound, bonusRoundId) => new AdvanceBonusRoundCommand(eventId,
                kind,
                nextRound,
                bonusRoundId)),
        CommandLayout.MetadataFirst);
}
