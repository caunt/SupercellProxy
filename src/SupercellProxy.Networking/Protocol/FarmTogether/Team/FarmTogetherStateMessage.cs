using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.FarmTogether.Invites;
using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Team;

/// <summary>Answers <see cref="RequestFarmTogetherStateMessage"/> with the player's Farm Together team: its id, members and recent emotes.</summary>
/// <param name="TeamId">Id of the team the player belongs to; <see langword="null"/> while the player is not in a team.</param>
/// <param name="Unknown0">An optional account id native decodes and encodes but never reads anywhere else in release 1.74.99, so the client gives it no meaning.</param>
/// <param name="Members">The team members, each behind a presence flag; native allows leaving only while there is more than one.</param>
/// <param name="EventId">Live event id of the Farm Together event.</param>
/// <param name="Emotes">Recent emotes from teammates, each behind a presence flag.</param>
/// <param name="Unknown1">A number native decodes and encodes but never reads anywhere else in release 1.74.99, so the client gives it no meaning.</param>
public sealed record FarmTogetherStateMessage(LongId? TeamId,
    LongId? Unknown0,
    ImmutableArray<FarmTogetherPlayer?>? Members,
    int EventId,
    ImmutableArray<FarmTogetherEmote?>? Emotes,
    int Unknown1)
    : CodecMessage<FarmTogetherStateMessage>, ICodecProvider<FarmTogetherStateMessage>
{
    /// <inheritdoc />
    public static ICodec<FarmTogetherStateMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalLongId,
        static message => message.TeamId,
        Codecs.OptionalLongId,
        static message => message.Unknown0,
        Codecs.OptionalValue(Codecs.Array(Codecs.Optional(FarmTogetherPlayer.Codec),
            CollectionCount.Bounded.WithNegativeAsEmpty())),
        static message => message.Members,
        Codecs.VarInt,
        static message => message.EventId,
        Codecs.OptionalValue(Codecs.Array(Codecs.Optional(FarmTogetherEmote.Codec),
            CollectionCount.Bounded.WithNegativeAsEmpty())),
        static message => message.Emotes,
        Codecs.VarInt,
        static message => message.Unknown1,
        static (teamId, unknown0, members, eventId, emotes, unknown1) => new FarmTogetherStateMessage(teamId,
            unknown0,
            members,
            eventId,
            emotes,
            unknown1));
}
