using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Rewards;

/// <summary>Marks a reached Farm Pass level's unlock as seen (native execute 0x100490354).</summary>
/// <param name="LevelIndex">Index of the level in the season.</param>
public sealed record MarkFarmPassLevelUnlockSeenCommand(int LevelIndex) : CodecCommand<MarkFarmPassLevelUnlockSeenCommand>, ICommandCodecProvider<MarkFarmPassLevelUnlockSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkFarmPassLevelUnlockSeenCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.LevelIndex,
        static levelIndex => new MarkFarmPassLevelUnlockSeenCommand(levelIndex)));
}
