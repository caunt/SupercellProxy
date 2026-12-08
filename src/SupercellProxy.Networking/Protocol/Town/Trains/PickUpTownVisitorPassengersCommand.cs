using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Town.Trains;

/// <summary>Picks up Greg's waiting town visitors with the player's visiting personal train (native execute 0x10049e48c; Greg's town only).</summary>
/// <param name="PassengerGlobalIds">Gets the passenger game object ids picked up together.</param>
public sealed record PickUpTownVisitorPassengersCommand(ReadOnlyMemory<int> PassengerGlobalIds) : CodecCommand<PickUpTownVisitorPassengersCommand>, ICommandCodecProvider<PickUpTownVisitorPassengersCommand>
{
    /// <inheritdoc />
    public static CommandCodec<PickUpTownVisitorPassengersCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Memory(Codecs.VarInt),
        static command => command.PassengerGlobalIds,
        static passengerGlobalIds => new PickUpTownVisitorPassengersCommand(passengerGlobalIds)));
}
