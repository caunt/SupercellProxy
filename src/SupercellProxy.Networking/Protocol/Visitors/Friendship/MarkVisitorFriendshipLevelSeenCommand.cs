using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Friendship;

/// <summary>Acknowledges a visitor's latest friendship level when the visitor's friend page is opened in the visitor book; native refuses it when the level is already acknowledged.</summary>
/// <param name="VisitorGlobalId">Data id of the visitor (people.csv).</param>
public sealed record MarkVisitorFriendshipLevelSeenCommand(int VisitorGlobalId) : CodecCommand<MarkVisitorFriendshipLevelSeenCommand>, ICommandCodecProvider<MarkVisitorFriendshipLevelSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkVisitorFriendshipLevelSeenCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.VisitorGlobalId,
            static visitorGlobalId => new MarkVisitorFriendshipLevelSeenCommand(visitorGlobalId)),
        CommandLayout.MetadataFirst);
}
