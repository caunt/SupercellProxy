using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Friendship;

/// <summary>Records that a visitor was seen when their order window opens, which counts as a friendship event; the visitor is named either by data id or by the visitor on the farm.</summary>
/// <param name="UsesVisitorGlobalId">Whether native reads <paramref name="VisitorGlobalId"/> (People Quest V2 window) rather than <paramref name="VisitorObjectGlobalId"/> (farm visitor order window).</param>
/// <param name="VisitorGlobalId">Data id of the visitor (people.csv), used when <paramref name="UsesVisitorGlobalId"/> is set.</param>
/// <param name="VisitorObjectGlobalId">Game object id of the visitor standing on the farm, used when <paramref name="UsesVisitorGlobalId"/> is clear.</param>
public sealed record MarkVisitorSeenCommand(bool UsesVisitorGlobalId, int VisitorGlobalId, int VisitorObjectGlobalId) : CodecCommand<MarkVisitorSeenCommand>, ICommandCodecProvider<MarkVisitorSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkVisitorSeenCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Boolean,
            static command => command.UsesVisitorGlobalId,
            Codecs.VarInt,
            static command => command.VisitorGlobalId,
            Codecs.VarInt,
            static command => command.VisitorObjectGlobalId,
            static (usesVisitorGlobalId, visitorGlobalId, visitorObjectGlobalId) => new MarkVisitorSeenCommand(usesVisitorGlobalId,
                visitorGlobalId,
                visitorObjectGlobalId)),
        CommandLayout.MetadataFirst);
}
