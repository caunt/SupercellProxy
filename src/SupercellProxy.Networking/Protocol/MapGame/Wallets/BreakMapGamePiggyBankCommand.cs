using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Wallets;

/// <summary>
/// Breaks the Valley piggy bank for diamonds (execute 0x1004c9a40): its red, blue and green coins move to the previous game's wallet so
/// they can be spent in that game's shop.
/// </summary>
public sealed record BreakMapGamePiggyBankCommand : CodecCommand<BreakMapGamePiggyBankCommand>, ICommandCodecProvider<BreakMapGamePiggyBankCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BreakMapGamePiggyBankCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new BreakMapGamePiggyBankCommand()));
}
