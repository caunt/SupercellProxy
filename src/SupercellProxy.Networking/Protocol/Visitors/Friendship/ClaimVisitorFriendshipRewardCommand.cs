using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Friendship;

/// <summary>Claims the reward of a friendship level the friend reached without gifts (native execute 0x1004d4ed8).</summary>
/// <param name="Level">The friendship level whose reward is claimed.</param>
/// <param name="VisitorGlobalId">The friend's people data id.</param>
public sealed record ClaimVisitorFriendshipRewardCommand(int Level, int VisitorGlobalId) : CodecCommand<ClaimVisitorFriendshipRewardCommand>, ICommandCodecProvider<ClaimVisitorFriendshipRewardCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ClaimVisitorFriendshipRewardCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.Level,
            Codecs.VarInt,
            static command => command.VisitorGlobalId,
            static (level, visitorGlobalId) => new ClaimVisitorFriendshipRewardCommand(level, visitorGlobalId)),
        CommandLayout.MetadataFirst);
}
