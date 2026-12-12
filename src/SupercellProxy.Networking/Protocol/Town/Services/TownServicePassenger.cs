using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Town.Services;

/// <summary>A passenger at a town service building, as the server reports it after service help.</summary>
/// <param name="ServiceIndex">The passenger's place among the service building's services, as the server keeps it. The client never reads it.</param>
/// <param name="PassengerObjectId">Global id of the passenger's game object; native removes a passenger with this id before adding the new one.</param>
/// <param name="ServiceBuildingObjectId">Game object id of the service building the passenger waits at, as the server keeps it. The client never reads it; the command already names the building.</param>
/// <param name="HelpId">Id of the passenger's help request; 0 when none was made.</param>
/// <param name="HelpKind">Who the help request asked: 1 town visitors, 2 the neighbourhood, 3 Farm Pass helpers.</param>
/// <param name="CurrentServiceIndex">Position, in the passenger's service list, of the service it is waiting for; -1 when none.</param>
/// <param name="PassengerGlobalId">Global id of the passenger's table entry.</param>
/// <param name="Services">Services the passenger wants, with what each one needs.</param>
/// <param name="Rewards">What the passenger pays for its services.</param>
/// <param name="BonusRewards">Extra reward the passenger gives once all its services are done.</param>
/// <param name="HelperHomeId">Home of the player who helped the service; <see langword="null"/> when nobody has.</param>
public sealed record TownServicePassenger(int ServiceIndex,
    int PassengerObjectId,
    int ServiceBuildingObjectId,
    int HelpId,
    int HelpKind,
    int CurrentServiceIndex,
    int PassengerGlobalId,
    ReadOnlyMemory<TownServiceRequest> Services,
    ReadOnlyMemory<TownServiceGood> Rewards,
    ReadOnlyMemory<TownServiceGood> BonusRewards,
    LongId? HelperHomeId) : ICodecProvider<TownServicePassenger>
{
    /// <inheritdoc />
    public static ICodec<TownServicePassenger> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.ServiceIndex,
        Codecs.VarInt,
        static value => value.PassengerObjectId,
        Codecs.VarInt,
        static value => value.ServiceBuildingObjectId,
        Codecs.VarInt,
        static value => value.HelpId,
        Codecs.VarInt,
        static value => value.HelpKind,
        Codecs.VarInt,
        static value => value.CurrentServiceIndex,
        Codecs.VarInt,
        static value => value.PassengerGlobalId,
        Codecs.Memory(TownServiceRequest.Codec),
        static value => value.Services,
        Codecs.Memory(TownServiceGood.Codec),
        static value => value.Rewards,
        Codecs.Memory(TownServiceGood.Codec),
        static value => value.BonusRewards,
        Codecs.OptionalLongId,
        static value => value.HelperHomeId,
        static (serviceIndex,
            passengerObjectId,
            serviceBuildingObjectId,
            helpId,
            helpKind,
            currentServiceIndex,
            passengerGlobalId,
            services,
            rewards,
            bonusRewards,
            helperHomeId) => new TownServicePassenger(serviceIndex,
                passengerObjectId,
                serviceBuildingObjectId,
                helpId,
                helpKind,
                currentServiceIndex,
                passengerGlobalId,
                services,
                rewards,
                bonusRewards,
                helperHomeId));
}
