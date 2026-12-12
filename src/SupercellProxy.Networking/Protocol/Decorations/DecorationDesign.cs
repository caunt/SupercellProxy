using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Decorations;

/// <summary>
/// A player-made decoration design with its designer and standing. The same entry is sent alone (<see cref="DecorationDesignMessage"/>), in
/// featured-design lists and in vote pairs; every release keeps its fields and shuffles only their wire order.
/// </summary>
public sealed record DecorationDesign : ICodecProvider<DecorationDesign>
{
    /// <inheritdoc />
    /// <remarks>
    /// Release 1.72.86 sends farm name, design, challenges, likes, league, avatar and featuring group; release 1.73.81 sends design, farm name,
    /// challenges, league, likes, avatar and featuring group; release 1.74.99 sends featuring group, likes, league, farm name, design,
    /// challenges and avatar.
    /// </remarks>
    public static ICodec<DecorationDesign> Codec { get; } = Codecs.Versioned(Codecs.Composite(FarmNameCodec,
            static value => value.FarmName,
            EncodedDesignCodec,
            static value => value.EncodedDesign,
            Codecs.VarInt,
            static value => value.ChallengesComplete,
            Codecs.VarInt,
            static value => value.Likes,
            Codecs.VarInt,
            static value => value.League,
            Codecs.OptionalLongId,
            static value => value.AvatarId,
            Codecs.VarInt,
            static value => value.FeaturingGroup,
            static (farmName, encodedDesign, challengesComplete, likes, league, avatarId, featuringGroup) => new DecorationDesign
            {
                FarmName = farmName,
                EncodedDesign = encodedDesign,
                ChallengesComplete = challengesComplete,
                Likes = likes,
                League = league,
                AvatarId = avatarId,
                FeaturingGroup = featuringGroup,
            }),
        new ReleaseLayout<DecorationDesign>(Release17381.Version,
            Codecs.Composite(EncodedDesignCodec,
                static value => value.EncodedDesign,
                FarmNameCodec,
                static value => value.FarmName,
                Codecs.VarInt,
                static value => value.ChallengesComplete,
                Codecs.VarInt,
                static value => value.League,
                Codecs.VarInt,
                static value => value.Likes,
                Codecs.OptionalLongId,
                static value => value.AvatarId,
                Codecs.VarInt,
                static value => value.FeaturingGroup,
                static (encodedDesign, farmName, challengesComplete, league, likes, avatarId, featuringGroup) => new DecorationDesign
                {
                    FarmName = farmName,
                    EncodedDesign = encodedDesign,
                    ChallengesComplete = challengesComplete,
                    Likes = likes,
                    League = league,
                    AvatarId = avatarId,
                    FeaturingGroup = featuringGroup,
                })),
        new ReleaseLayout<DecorationDesign>(Release17499.Version,
            Codecs.Composite(Codecs.VarInt,
                static value => value.FeaturingGroup,
                Codecs.VarInt,
                static value => value.Likes,
                Codecs.VarInt,
                static value => value.League,
                FarmNameCodec,
                static value => value.FarmName,
                EncodedDesignCodec,
                static value => value.EncodedDesign,
                Codecs.VarInt,
                static value => value.ChallengesComplete,
                Codecs.OptionalLongId,
                static value => value.AvatarId,
                static (featuringGroup, likes, league, farmName, encodedDesign, challengesComplete, avatarId) => new DecorationDesign
                {
                    FarmName = farmName,
                    EncodedDesign = encodedDesign,
                    ChallengesComplete = challengesComplete,
                    Likes = likes,
                    League = league,
                    AvatarId = avatarId,
                    FeaturingGroup = featuringGroup,
                })));

    /// <summary>Gets or sets the designer's avatar identity, when supplied.</summary>
    /// <value>The designer's avatar id, sent as an optional long id; <see langword="null"/> when the server leaves it out.</value>
    public LongId? AvatarId { get; init; }

    /// <summary>Gets or sets the completed challenge count.</summary>
    /// <value>How many of the event's design challenges the designer completed.</value>
    public int ChallengesComplete { get; init; }

    /// <summary>Gets or sets the encoded canvas design, when supplied.</summary>
    /// <value>The compressed canvas design document that decodes into a <see cref="Events.Decoration.DecorationCanvasDesignSnapshot"/>, or <see langword="null"/> when the entry carries no design.</value>
    public ReadOnlyMemory<byte>? EncodedDesign { get; init; }

    /// <summary>Gets or sets the designer's farm name.</summary>
    /// <value>The farm name shown with the design; <see langword="null"/> when the server sends none.</value>
    public string? FarmName { get; init; }

    /// <summary>Gets or sets which of the event's featured-design lists the server put the design in.</summary>
    /// <value>The group number, 0 to 3, that matches a featured-design list's group id.</value>
    public int FeaturingGroup { get; init; }

    /// <summary>Gets or sets the designer's league in the event: the index of the event's experience-level bracket (leagueXpLevelUpperBounds) the designer falls into, starting at 0.</summary>
    /// <value>The league number reported for the designer; its range is not yet identified.</value>
    public int League { get; init; }

    /// <summary>Gets or sets the number of likes the server reports for the design.</summary>
    /// <value>The number of likes the server reports for the design; what the RNF prefix stands for is not yet identified.</value>
    public int Likes { get; init; }

    // Native reads the design as a presence flag and then a byte array, which may itself be absent.
    private static ICodec<ReadOnlyMemory<byte>?> EncodedDesignCodec => Codecs.Flagged(Codecs.OptionalByteArray,
        absent: null,
        static design => design is not null);

    // Native reads the farm name as a string that may be absent (length -1).
    private static ICodec<string?> FarmNameCodec => Codecs.OptionalUtf8String;
}
