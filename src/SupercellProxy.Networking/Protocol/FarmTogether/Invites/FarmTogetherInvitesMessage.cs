using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>Answers <see cref="RequestFarmTogetherReceivedInvitesMessage"/> or <see cref="RequestFarmTogetherSentInvitesMessage"/> with the invites of one direction.</summary>
/// <param name="IsReceived">Whether the list holds received invites (<see langword="true"/>) or the invites this player sent (<see langword="false"/>).</param>
/// <param name="Invites">The invites, each behind a presence flag; <see langword="null"/> when the list flag is clear.</param>
/// <param name="EventId">Live event id of the Farm Together event; native keeps one Farm Together state per event.</param>
public sealed record FarmTogetherInvitesMessage(bool IsReceived, ImmutableArray<FarmTogetherPlayer?>? Invites, int EventId) : CodecMessage<FarmTogetherInvitesMessage>, ICodecProvider<FarmTogetherInvitesMessage>
{
    /// <inheritdoc />
    public static ICodec<FarmTogetherInvitesMessage> Codec { get; } = Codecs.Composite(Codecs.Boolean,
        static message => message.IsReceived,
        Codecs.OptionalValue(Codecs.Array(Codecs.Optional(FarmTogetherPlayer.Codec),
            CollectionCount.Bounded.WithNegativeAsEmpty())),
        static message => message.Invites,
        Codecs.VarInt,
        static message => message.EventId,
        static (isReceived, invites, eventId) => new FarmTogetherInvitesMessage(isReceived, invites, eventId));
}
