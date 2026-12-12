using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Requests;

/// <summary>Replaces the state of a neighborhood request.</summary>
/// <param name="NeighborhoodId">Neighbourhood the request belongs to; native drops the update unless it is the player's own.</param>
/// <param name="RequestId">Id of the request on the neighbourhood board.</param>
/// <param name="State">New state of the request; native applies only 1 and 2 and ignores other values.</param>
/// <param name="Request">The request as it is now.</param>
public sealed record NeighborhoodRequestUpdatedServerCommand(LongId NeighborhoodId, LongId RequestId, int State, NeighborhoodRequest? Request) : CodecServerCommand<NeighborhoodRequestUpdatedServerCommand>, ICommandCodecProvider<NeighborhoodRequestUpdatedServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<NeighborhoodRequestUpdatedServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.LongId,
        static command => command.NeighborhoodId,
        Codecs.LongId,
        static command => command.RequestId,
        Codecs.VarInt,
        static command => command.State,
        Codecs.Optional(NeighborhoodRequest.Codec),
        static command => command.Request,
        static (neighborhoodId, requestId, state, request) => new NeighborhoodRequestUpdatedServerCommand(neighborhoodId,
            requestId,
            state,
            request)));
}
