using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether;

/// <summary>Pushes the Farm Together team, basket seed and points; native ignores points lower than the stored ones, recomputes the reached milestones and stores the values.</summary>
/// <param name="PartyPoints">Points the whole team has collected; native requires 0 or more.</param>
/// <param name="PersonalPoints">Points this player has contributed; native requires them not to exceed <paramref name="PartyPoints"/>.</param>
/// <param name="TeamId">Id of the Farm Together team.</param>
/// <param name="BasketSeed">Seed the client uses to generate the team's baskets.</param>
/// <param name="EventId">Live event id of the Farm Together event; native refuses an id that is not a running event of type 52 (Farm Together).</param>
public sealed record FarmTogetherPointsServerCommand(int PartyPoints, int PersonalPoints, long TeamId, long BasketSeed, int EventId) : CodecServerCommand<FarmTogetherPointsServerCommand>, ICommandCodecProvider<FarmTogetherPointsServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<FarmTogetherPointsServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.PartyPoints,
            Codecs.VarInt,
            static command => command.PersonalPoints,
            Codecs.VarLong,
            static command => command.TeamId,
            Codecs.VarLong,
            static command => command.BasketSeed,
            Codecs.VarInt,
            static command => command.EventId,
            static (partyPoints, personalPoints, teamId, basketSeed, eventId) => new FarmTogetherPointsServerCommand(partyPoints,
                personalPoints,
                teamId,
                basketSeed,
                eventId)),
        CommandLayout.MetadataFirst);
}
