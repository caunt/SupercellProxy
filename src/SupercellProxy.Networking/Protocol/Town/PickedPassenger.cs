using System.Text.Json;

using SupercellProxy.Networking.Protocol.GameObjects;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Town;

/// <summary>
/// A passenger the player's personal train picked up in a neighbour's town; it gets off the train when the train reaches the
/// player's own town.
/// </summary>
/// <param name="PickupState">A number the server sends first for each picked passenger; 0 in the only capture. The client keeps it and writes it back but never reads it.</param>
/// <param name="HelpId">Help id the passenger had in the neighbour's town, the id the pickup request named. The client keeps it and writes it back; it does not read it.</param>
/// <param name="PassengerGlobalId">Global id of the passenger's table entry; entries outside the passenger table are skipped on arrival.</param>
/// <param name="PickupHomeId">Home whose personal train picked the passenger up; the passenger keeps it once it arrives.</param>
/// <param name="SourceHomeId">Home of the neighbour's town the passenger was picked up from. The client keeps it and writes it back; it does not read it.</param>
/// <param name="PassengerDocument">The passenger's saved game object state as JSON; <see langword="null"/> or empty for a fresh passenger.</param>
public sealed record PickedPassenger(int PickupState, int HelpId, int PassengerGlobalId, LongId PickupHomeId, LongId SourceHomeId, string? PassengerDocument) : ICodecProvider<PickedPassenger>
{
    /// <inheritdoc />
    public static ICodec<PickedPassenger> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.PickupState,
        Codecs.VarInt,
        static value => value.HelpId,
        Codecs.VarInt,
        static value => value.PassengerGlobalId,
        Codecs.LongId,
        static value => value.PickupHomeId,
        Codecs.LongId,
        static value => value.SourceHomeId,
        Codecs.OptionalUtf8String,
        static value => value.PassengerDocument,
        static (pickupState, helpId, passengerGlobalId, pickupHomeId, sourceHomeId, passengerDocument) => new PickedPassenger(pickupState,
            helpId,
            passengerGlobalId,
            pickupHomeId,
            sourceHomeId,
            passengerDocument));

    /// <summary>Reads the passenger's saved game object from <see cref="PassengerDocument"/>.</summary>
    /// <returns>The saved passenger; <see langword="null"/> for a fresh passenger, whose document is missing or empty.</returns>
    /// <exception cref="InvalidDataException">The document holds JSON <see langword="null"/>.</exception>
    public GameObjectSnapshot? ReadPassenger()
    {
        return PassengerDocument is { Length: > 0 } document
            ? JsonSerializer.Deserialize<GameObjectSnapshot>(document)
                ?? throw new InvalidDataException(message: "The picked passenger has no saved state.")
            : null;
    }
}
