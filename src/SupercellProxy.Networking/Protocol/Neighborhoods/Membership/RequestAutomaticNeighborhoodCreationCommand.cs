using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Membership;

/// <summary>
/// Requests automatic neighborhood creation from a news popup's <c>AutoCreateNeighborhood</c> deep link. Native builds it from the
/// popup's live event (0x100041604) with -1 and 1 as the second and fourth values.
/// </summary>
/// <param name="Name">The news popup live event's name.</param>
/// <param name="EventId">The news popup live event's id.</param>
/// <param name="Language">Preferred language of the new neighbourhood; the deep-link handler always sends -1 (none).</param>
/// <param name="EventStartTime">The news popup live event's start as a Unix timestamp.</param>
/// <param name="JoinType">Who may join the new neighbourhood: always 1 (by request) from the deep-link handler.</param>
public sealed record RequestAutomaticNeighborhoodCreationCommand(string Name, int EventId, int Language, int EventStartTime, int JoinType) : CodecCommand<RequestAutomaticNeighborhoodCreationCommand>, ICommandCodecProvider<RequestAutomaticNeighborhoodCreationCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RequestAutomaticNeighborhoodCreationCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Utf8String,
        static command => command.Name,
        Codecs.VarInt,
        static command => command.EventId,
        Codecs.VarInt,
        static command => command.Language,
        Codecs.VarInt,
        static command => command.EventStartTime,
        Codecs.VarInt,
        static command => command.JoinType,
        static (name, eventId, language, eventStartTime, joinType) => new RequestAutomaticNeighborhoodCreationCommand(name,
            eventId,
            language,
            eventStartTime,
            joinType)));
}
