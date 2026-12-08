using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Quests;

/// <summary>Claims a finished friend quest: its friendship points and rewards (native execute 0x1004d568c).</summary>
/// <param name="VisitorGlobalId">The friend's people data id.</param>
public sealed record CompleteVisitorQuestCommand(int VisitorGlobalId) : CodecCommand<CompleteVisitorQuestCommand>, ICommandCodecProvider<CompleteVisitorQuestCommand>
{
    /// <inheritdoc />
    public static CommandCodec<CompleteVisitorQuestCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.VisitorGlobalId,
            static visitorGlobalId => new CompleteVisitorQuestCommand(visitorGlobalId)),
        CommandLayout.MetadataFirst);
}
