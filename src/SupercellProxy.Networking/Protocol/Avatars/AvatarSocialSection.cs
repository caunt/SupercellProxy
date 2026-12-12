using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Mail;
using SupercellProxy.Networking.Protocol.Neighborhoods;
using SupercellProxy.Networking.Protocol.RoadsideShops;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Town;

namespace SupercellProxy.Networking.Protocol.Avatars;

/// <summary>The avatar social block: roadside shop, neighborhood, mail and help entries.</summary>
internal readonly record struct AvatarSocialSection(ImmutableArray<RoadsideShopEntry> RoadsideShop,
    NeighborhoodData? Neighborhood,
    ImmutableArray<MailEntry> MailEntries,
    ImmutableArray<int> LevelUnlockedShopItemIds,
    ImmutableArray<BoatCrateHelpEntry> BoatCrateHelpEntries,
    bool IsTrainRepaired,
    bool IsMuted,
    bool CanEditFarm,
    ImmutableArray<PassengerReservation> PassengerReservations,
    ImmutableArray<PickedPassenger> PickedPassengers,
    ImmutableArray<ServiceHelpRequest> ServiceHelpRequests,
    ImmutableArray<ServiceHelpRequest> TruckOrderHelpRequests) : ICodecProvider<AvatarSocialSection>
{
    /// <inheritdoc />
    public static ICodec<AvatarSocialSection> Codec { get; } = Codecs.Composite(Codecs.Array(RoadsideShopEntry.Codec, CollectionCount.Bounded),
        static section => section.RoadsideShop,
        Codecs.Optional(NeighborhoodData.Codec),
        static section => section.Neighborhood,
        Codecs.Array(MailEntry.Codec, CollectionCount.Bounded),
        static section => section.MailEntries,
        Codecs.Array(Codecs.VarInt, CollectionCount.Bounded),
        static section => section.LevelUnlockedShopItemIds,
        Codecs.Array(BoatCrateHelpEntry.Codec, CollectionCount.Bounded),
        static section => section.BoatCrateHelpEntries,
        Codecs.Boolean,
        static section => section.IsTrainRepaired,
        Codecs.Boolean,
        static section => section.IsMuted,
        Codecs.Boolean,
        static section => section.CanEditFarm,
        Codecs.Array(PassengerReservation.Codec, CollectionCount.Bounded),
        static section => section.PassengerReservations,
        Codecs.Array(PickedPassenger.Codec, CollectionCount.Bounded),
        static section => section.PickedPassengers,
        Codecs.Array(ServiceHelpRequest.Codec, CollectionCount.Bounded),
        static section => section.ServiceHelpRequests,
        Codecs.Array(ServiceHelpRequest.Codec, CollectionCount.Bounded),
        static section => section.TruckOrderHelpRequests,
        static (roadsideShop,
            neighborhood,
            mailEntries,
            levelUnlockedShopItemIds,
            boatCrateHelpEntries,
            isTrainRepaired,
            isMuted,
            canEditFarm,
            passengerReservations,
            pickedPassengers,
            serviceHelpRequests,
            truckOrderHelpRequests) => new AvatarSocialSection(roadsideShop,
                neighborhood,
                mailEntries,
                levelUnlockedShopItemIds,
                boatCrateHelpEntries,
                isTrainRepaired,
                isMuted,
                canEditFarm,
                passengerReservations,
                pickedPassengers,
                serviceHelpRequests,
                truckOrderHelpRequests));
}
