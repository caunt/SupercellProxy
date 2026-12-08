using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether;

/// <summary>Claims the reward of a reached Farm Together milestone; native refuses a milestone that is not reached or already claimed and records the claim.</summary>
/// <param name="MilestoneIndex">Index of the reward milestone in the Farm Together event's milestone list.</param>
/// <param name="EventId">Live event id of the Farm Together event; native refuses an id that is not a running event of type 52 (Farm Together).</param>
public sealed record ClaimFarmTogetherMilestoneRewardCommand(int MilestoneIndex, int EventId) : CodecCommand<ClaimFarmTogetherMilestoneRewardCommand>, ICommandCodecProvider<ClaimFarmTogetherMilestoneRewardCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ClaimFarmTogetherMilestoneRewardCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.MilestoneIndex,
            Codecs.VarInt,
            static command => command.EventId,
            static (milestoneIndex, eventId) => new ClaimFarmTogetherMilestoneRewardCommand(milestoneIndex, eventId)),
        CommandLayout.MetadataFirst);
}
