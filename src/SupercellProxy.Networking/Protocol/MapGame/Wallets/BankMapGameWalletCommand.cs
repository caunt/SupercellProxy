using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Wallets;

/// <summary>
/// Banks a Valley game's wallet into the piggy bank (execute 0x1004d2718): native moves the wallet's coins into the piggy bank up to its cap and
/// empties the wallet; with no current game it also resets the board, the shop and the wallets.
/// </summary>
/// <param name="MapGameId">Id of the Valley game whose wallet is banked.</param>
public sealed record BankMapGameWalletCommand(LongId MapGameId) : CodecCommand<BankMapGameWalletCommand>, ICommandCodecProvider<BankMapGameWalletCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BankMapGameWalletCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.LongId,
            static command => command.MapGameId,
            static mapGameId => new BankMapGameWalletCommand(mapGameId)),
        CommandLayout.MetadataFirst);
}
