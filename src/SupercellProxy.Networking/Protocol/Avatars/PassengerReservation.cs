using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Avatars;

/// <summary>
/// A town passenger reserved for pickup, with the home picking it up once a helper claims it.
/// </summary>
/// <param name="PickerHomeId">The home that will pick the passenger up, or <see langword="null"/> while no helper has claimed it.</param>
/// <param name="HelpId">The passenger's help id from the avatar's shared help id sequence, which pairs the reservation with its passenger.</param>
/// <param name="IsClosed">Whether the reservation is no longer active. The town passenger update skips reservations with this flag set when it matches reservations to passengers; only the server sets it (<see langword="false"/> in captures).</param>
public sealed record PassengerReservation(LongId? PickerHomeId, int HelpId, bool IsClosed) : ICodecProvider<PassengerReservation>
{
    /// <inheritdoc />
    public static ICodec<PassengerReservation> Codec { get; } = Codecs.Composite(Codecs.OptionalLongId,
        static value => value.PickerHomeId,
        Codecs.VarInt,
        static value => value.HelpId,
        Codecs.Boolean,
        static value => value.IsClosed,
        static (pickerHomeId, helpId, isClosed) => new PassengerReservation(pickerHomeId, helpId, isClosed));
}
