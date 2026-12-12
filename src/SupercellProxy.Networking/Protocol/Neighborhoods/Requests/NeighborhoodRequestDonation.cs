using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Requests;

/// <summary>One donation to a neighbourhood goods request, with what the donor got for it.</summary>
/// <param name="DonorHomeId">Home of the member who donated.</param>
/// <param name="DonorName">Name of the member who donated.</param>
/// <param name="ExperienceLevel">Experience level of the donor.</param>
/// <param name="Title">Trading title of the donor, with the same values as the trading stats (0 none, 1 to 9 titles).</param>
/// <param name="RequestedCount1">Goods the donor asked for in the first counted group.</param>
/// <param name="DonatedCount1">Goods the donor gave in the first counted group.</param>
/// <param name="RequestedCount2">Goods the donor asked for in the second counted group.</param>
/// <param name="DonatedCount2">Goods the donor gave in the second counted group; a donation the player makes is added here.</param>
/// <param name="RequestedCount3">Goods the donor asked for in the third counted group.</param>
/// <param name="DonatedCount3">Goods the donor gave in the third counted group; the donors list shows the sum of the three donated counts.</param>
public sealed record NeighborhoodRequestDonation(LongId DonorHomeId,
    string? DonorName,
    int ExperienceLevel,
    int Title,
    int RequestedCount1,
    int DonatedCount1,
    int RequestedCount2,
    int DonatedCount2,
    int RequestedCount3,
    int DonatedCount3) : ICodecProvider<NeighborhoodRequestDonation>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodRequestDonation> Codec { get; } = Codecs.Composite(Codecs.LongId,
        static value => value.DonorHomeId,
        Codecs.OptionalUtf8String,
        static value => value.DonorName,
        Codecs.VarInt,
        static value => value.ExperienceLevel,
        Codecs.VarInt,
        static value => value.Title,
        Codecs.VarInt,
        static value => value.RequestedCount1,
        Codecs.VarInt,
        static value => value.DonatedCount1,
        Codecs.VarInt,
        static value => value.RequestedCount2,
        Codecs.VarInt,
        static value => value.DonatedCount2,
        Codecs.VarInt,
        static value => value.RequestedCount3,
        Codecs.VarInt,
        static value => value.DonatedCount3,
        static (donorHomeId,
            donorName,
            experienceLevel,
            title,
            requestedCount1,
            donatedCount1,
            requestedCount2,
            donatedCount2,
            requestedCount3,
            donatedCount3) => new NeighborhoodRequestDonation(donorHomeId,
                donorName,
                experienceLevel,
                title,
                requestedCount1,
                donatedCount1,
                requestedCount2,
                donatedCount2,
                requestedCount3,
                donatedCount3));
}
