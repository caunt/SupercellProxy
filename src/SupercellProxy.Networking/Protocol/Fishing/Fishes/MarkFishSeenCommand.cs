using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Fishing.Fishes;

/// <summary>Records that the fishing hut has shown the given fish.</summary>
/// <param name="FishGlobalId">The fish data id.</param>
/// <param name="RewardTier">The fish's medal tier whose reward is claimed, added in release 1.74.99: 0 (bronze) to 3 (platinum), or -1 for every earned tier not claimed yet; native refuses a tier above 3 and grants each claimed tier's experience.</param>
public sealed record MarkFishSeenCommand(int FishGlobalId, int RewardTier = 0) : CodecCommand<MarkFishSeenCommand>, ICommandCodecProvider<MarkFishSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkFishSeenCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.FishGlobalId,
        Codecs.Since(Release17499.Version, Codecs.VarInt, absent: 0),
        static command => command.RewardTier,
        static (fishGlobalId, rewardTier) => new MarkFishSeenCommand(fishGlobalId, rewardTier)));
}
