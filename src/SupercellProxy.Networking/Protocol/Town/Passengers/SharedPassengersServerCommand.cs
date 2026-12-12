using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Town.Passengers;

/// <summary>
/// Tells the own town that a neighbour picked up some of its waiting passengers, so they are reserved for that neighbour's
/// personal train.
/// </summary>
/// <param name="TransferKind">Kind of passenger transfer, the same code as PassengerPickedFromNeighborhoodServerCommand's (2 a personal-train pickup). The own town reserves the passengers whatever its value; the client never reads it.</param>
/// <param name="SharingHomeId">Home of the neighbour whose personal train picks the passengers up.</param>
/// <param name="PassengerIds">Ids of the picked passengers.</param>
/// <param name="HelpIds">Help ids the picked passengers are matched by in the own town.</param>
public sealed record SharedPassengersServerCommand(int TransferKind, LongId? SharingHomeId, ReadOnlyMemory<int> PassengerIds, ReadOnlyMemory<int> HelpIds) : CodecServerCommand<SharedPassengersServerCommand>, ICommandCodecProvider<SharedPassengersServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<SharedPassengersServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.TransferKind,
        Codecs.OptionalLongId,
        static command => command.SharingHomeId,
        Codecs.Memory(Codecs.VarInt),
        static command => command.PassengerIds,
        Codecs.Memory(Codecs.VarInt),
        static command => command.HelpIds,
        static (transferKind, sharingHomeId, passengerIds, helpIds) => new SharedPassengersServerCommand(transferKind,
            sharingHomeId,
            passengerIds,
            helpIds)));
}
