using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Quests;

/// <summary>
/// Starts the scratch-card bonus round of a Valley quest-progression milestone (execute 0x1004be468); the milestone is marked claimed once the
/// completed quests reach it.
/// </summary>
/// <param name="ProgressionGlobalId">The milestone's row in mapgame_daily_quests_progression.csv.</param>
public sealed record StartMapGameProgressionBonusRoundCommand(int ProgressionGlobalId) : CodecCommand<StartMapGameProgressionBonusRoundCommand>, ICommandCodecProvider<StartMapGameProgressionBonusRoundCommand>
{
    /// <inheritdoc />
    public static CommandCodec<StartMapGameProgressionBonusRoundCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.ProgressionGlobalId,
        static progressionGlobalId => new StartMapGameProgressionBonusRoundCommand(progressionGlobalId)));
}
