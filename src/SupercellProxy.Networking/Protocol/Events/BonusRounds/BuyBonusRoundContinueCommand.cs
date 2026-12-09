using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>
/// Buys a continue for a scratch-card bonus round with diamonds (execute 0x1004bd710, checks 0x1004bd508): after a bomb the round's next
/// scratch is guaranteed a prize. Native charges the round's DiamondContinuePrice for the continues already bought in it.
/// </summary>
/// <param name="BonusRoundId">The bonus round's id in its manager.</param>
/// <param name="Round">The round being played, which must be the bonus round's current round.</param>
/// <param name="EventId">The live event of the bonus round's host (County Fair or task event); the Valley ignores it.</param>
/// <param name="Kind">The bonus round's host: 0 the Valley, 1 a County Fair, 2 a task event.</param>
public sealed record BuyBonusRoundContinueCommand(int BonusRoundId, int Round, int EventId, int Kind) : CodecCommand<BuyBonusRoundContinueCommand>, ICommandCodecProvider<BuyBonusRoundContinueCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BuyBonusRoundContinueCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.BonusRoundId,
        Codecs.VarInt,
        static command => command.Round,
        Codecs.VarInt,
        static command => command.EventId,
        Codecs.VarInt,
        static command => command.Kind,
        static (bonusRoundId, round, eventId, kind) => new BuyBonusRoundContinueCommand(bonusRoundId, round, eventId, kind)));
}
