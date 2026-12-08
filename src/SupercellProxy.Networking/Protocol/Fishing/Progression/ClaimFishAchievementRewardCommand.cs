using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Fishing.Progression;

/// <summary>Collects the reward of a completed fish achievement at the lake; native requires the new fish book, a completed and unclaimed achievement and storage room for the reward, then marks it claimed.</summary>
/// <param name="FishAchievementDataGlobalId">Data id of the fish achievement row (fish_achievements.csv) whose reward is collected.</param>
public sealed record ClaimFishAchievementRewardCommand(int FishAchievementDataGlobalId) : CodecCommand<ClaimFishAchievementRewardCommand>, ICommandCodecProvider<ClaimFishAchievementRewardCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ClaimFishAchievementRewardCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.FishAchievementDataGlobalId,
            static fishAchievementDataGlobalId => new ClaimFishAchievementRewardCommand(fishAchievementDataGlobalId)),
        CommandLayout.MetadataFirst);
}
