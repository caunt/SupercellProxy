using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Boosters;

/// <summary>Keeps a booster that waited for storage room, paying the current keep price in diamonds (native execute 0x100499988).</summary>
/// <param name="BoosterGlobalId">The booster data id.</param>
/// <param name="Price">The keep price the client showed; native refuses the command when it differs from the current price.</param>
public sealed record KeepPendingBoosterCommand(int BoosterGlobalId, int Price) : CodecCommand<KeepPendingBoosterCommand>, ICommandCodecProvider<KeepPendingBoosterCommand>
{
    /// <inheritdoc />
    public static CommandCodec<KeepPendingBoosterCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.BoosterGlobalId,
        Codecs.VarInt,
        static command => command.Price,
        static (boosterGlobalId, price) => new KeepPendingBoosterCommand(boosterGlobalId, price)));
}
