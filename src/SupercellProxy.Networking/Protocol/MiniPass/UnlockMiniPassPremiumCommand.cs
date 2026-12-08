using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MiniPass;

/// <summary>Unlocks the current Mini Pass's premium track with one MiniPassMember item (native execute 0x1004d327c).</summary>
public sealed record UnlockMiniPassPremiumCommand : CodecCommand<UnlockMiniPassPremiumCommand>, ICommandCodecProvider<UnlockMiniPassPremiumCommand>
{
    /// <inheritdoc />
    public static CommandCodec<UnlockMiniPassPremiumCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new UnlockMiniPassPremiumCommand()));
}
