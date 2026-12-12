using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Members;

/// <summary>One member returned by a neighborhood member-list response.</summary>
/// <param name="HomeId">Id of the member's home (account), the first field of the entry.</param>
/// <param name="FarmName">The member's farm name; written as a required string, so it is never <see langword="null"/>.</param>
/// <param name="Level">The member's farm experience level.</param>
/// <param name="Title">Trading title the member earned: 1 Most Generous, 2 Do-Gooder, 3 Super Trader, 4 Well-Rounded, 5 Top of the Crop, 6 Lucky Trader, 7 Mother Goose, 8 Run of the Mill, 9 Light Trader; 0 no title.</param>
/// <param name="RequestedCount1">Goods the member asked for in the first counted group.</param>
/// <param name="DonatedCount1">Goods the member donated in the first counted group.</param>
/// <param name="RequestedCount2">Goods the member asked for in the second counted group.</param>
/// <param name="DonatedCount2">Goods the member donated in the second counted group; a donation the player makes is added here.</param>
/// <param name="RequestedCount3">Goods the member asked for in the third counted group.</param>
/// <param name="DonatedCount3">Goods the member donated in the third counted group.</param>
public sealed record NeighborhoodMemberSummary(LongId HomeId,
    string FarmName,
    int Level,
    int Title,
    int RequestedCount1,
    int DonatedCount1,
    int RequestedCount2,
    int DonatedCount2,
    int RequestedCount3,
    int DonatedCount3) : ICodecProvider<NeighborhoodMemberSummary>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodMemberSummary> Codec { get; } = Codecs.Composite(Codecs.LongId,
        static value => value.HomeId,
        Codecs.Utf8String,
        static value => value.FarmName,
        Codecs.VarInt,
        static value => value.Level,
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
        static (homeId, farmName, level, title, requestedCount1, donatedCount1, requestedCount2, donatedCount2, requestedCount3, donatedCount3) => new NeighborhoodMemberSummary(homeId,
            farmName,
            level,
            title,
            requestedCount1,
            donatedCount1,
            requestedCount2,
            donatedCount2,
            requestedCount3,
            donatedCount3));
}
