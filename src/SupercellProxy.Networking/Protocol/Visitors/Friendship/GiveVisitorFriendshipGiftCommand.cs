using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Friendship;

/// <summary>Gives a friend the gifts the next friendship level asks for, which raises the level (native execute 0x1004d5240).</summary>
/// <param name="VisitorGlobalId">The friend's people data id.</param>
public sealed record GiveVisitorFriendshipGiftCommand(int VisitorGlobalId) : CodecCommand<GiveVisitorFriendshipGiftCommand>, ICommandCodecProvider<GiveVisitorFriendshipGiftCommand>
{
    /// <inheritdoc />
    public static CommandCodec<GiveVisitorFriendshipGiftCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.VisitorGlobalId,
            static visitorGlobalId => new GiveVisitorFriendshipGiftCommand(visitorGlobalId)),
        CommandLayout.MetadataFirst);
}
