using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Quests;

/// <summary>Accepts a friend's quest (native execute 0x1004d5430).</summary>
/// <param name="VisitorGlobalId">The friend's people data id.</param>
public sealed record AcceptVisitorQuestCommand(int VisitorGlobalId) : CodecCommand<AcceptVisitorQuestCommand>, ICommandCodecProvider<AcceptVisitorQuestCommand>
{
    /// <inheritdoc />
    public static CommandCodec<AcceptVisitorQuestCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.VisitorGlobalId,
            static visitorGlobalId => new AcceptVisitorQuestCommand(visitorGlobalId)),
        CommandLayout.MetadataFirst);
}
