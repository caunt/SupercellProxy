using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Quests;

/// <summary>Rejects or discards a friend's quest (native execute 0x1004d5dbc).</summary>
/// <param name="VisitorGlobalId">The friend's people data id.</param>
public sealed record RejectVisitorQuestCommand(int VisitorGlobalId) : CodecCommand<RejectVisitorQuestCommand>, ICommandCodecProvider<RejectVisitorQuestCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RejectVisitorQuestCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.VisitorGlobalId,
            static visitorGlobalId => new RejectVisitorQuestCommand(visitorGlobalId)),
        CommandLayout.MetadataFirst);
}
