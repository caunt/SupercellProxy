using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Boosters;

/// <summary>
/// Exchanges one booster held in the player's booster storage for another booster.
/// The native purpose of the trailing modifier field is unestablished; every retained input uses
/// <see langword="false"/>.
/// </summary>
/// <param name="RemovedBoosterDataGlobalId">The consumed booster's data row in the boosters table.</param>
/// <param name="AddedBoosterDataGlobalId">The granted booster's data row in the boosters table.</param>
/// <param name="IsRemovedBoosterFree">Whether the booster to give up is a free one. Native removes a stored booster whose free flag matches and, if there is none, one with the other flag.</param>
public sealed record ExchangeBoosterCommand(int RemovedBoosterDataGlobalId, int AddedBoosterDataGlobalId, bool IsRemovedBoosterFree) : CodecCommand<ExchangeBoosterCommand>, ICommandCodecProvider<ExchangeBoosterCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ExchangeBoosterCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.RemovedBoosterDataGlobalId,
        Codecs.BigEndianInt32,
        static command => command.AddedBoosterDataGlobalId,
        Codecs.Boolean,
        static command => command.IsRemovedBoosterFree,
        static (removedBoosterDataGlobalId, addedBoosterDataGlobalId, isRemovedBoosterFree) => new ExchangeBoosterCommand(removedBoosterDataGlobalId,
            addedBoosterDataGlobalId,
            isRemovedBoosterFree)));
}
