using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Boosters;

/// <summary>
/// Activates a booster held in the player's booster storage.
/// </summary>
/// <param name="BoosterDataGlobalId">The activated booster's data row in the boosters table.</param>
/// <param name="DiamondCost">The quoted activation price, zero for a free active slot.</param>
/// <param name="IsFree">Matches the stored booster slot's IsFree flag.</param>
/// <param name="ReplacesRunningBooster">Whether the activation takes over a running booster of the same kind instead of using a free active slot. When set, native marks that running booster and skips the free-slot check.</param>
/// <param name="ActivatesPendingBooster">Whether the player activates a pending booster (one waiting for a free booster slot) rather than one from the booster shop; release 1.74.99 added it, and native then reports the activation as "Activate pending booster" instead of "Activate booster".</param>
public sealed record ActivateBoosterCommand(int BoosterDataGlobalId, int DiamondCost, bool IsFree, bool ReplacesRunningBooster, bool ActivatesPendingBooster = false) : CodecCommand<ActivateBoosterCommand>, ICommandCodecProvider<ActivateBoosterCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ActivateBoosterCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.BoosterDataGlobalId,
        Codecs.VarInt,
        static command => command.DiamondCost,
        Codecs.Boolean,
        static command => command.IsFree,
        Codecs.Boolean,
        static command => command.ReplacesRunningBooster,
        Codecs.Since(Release17499.Version, Codecs.Boolean, absent: false),
        static command => command.ActivatesPendingBooster,
        static (boosterDataGlobalId, diamondCost, isFree, replacesRunningBooster, activatesPendingBooster) => new ActivateBoosterCommand(boosterDataGlobalId,
            diamondCost,
            isFree,
            replacesRunningBooster,
            activatesPendingBooster)));
}
