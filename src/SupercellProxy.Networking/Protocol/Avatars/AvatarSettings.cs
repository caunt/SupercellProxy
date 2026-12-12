using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Avatars;

/// <summary>
/// The player's access policy that closes the avatar's progression section: the age-assurance requirement, one availability entry per
/// feature, and whether the player is a minor. Native reads the same shape as the player permissions message.
/// </summary>
/// <param name="AgeAssurance">Age-assurance requirement: 0 when no age check is needed (0 in captures).</param>
/// <param name="Permissions">One entry per game feature the server can restrict, in native order.</param>
/// <param name="IsYoungPlayer">Whether the player is a minor; the age gate then goes to parental consent.</param>
public sealed record AvatarSettings(int AgeAssurance, ImmutableArray<AvatarSetting> Permissions, bool IsYoungPlayer) : ICodecProvider<AvatarSettings>
{
    /// <inheritdoc />
    public static ICodec<AvatarSettings> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static settings => settings.AgeAssurance,
        Codecs.Array(AvatarSetting.Codec, CollectionCount.Bounded),
        static settings => settings.Permissions,
        Codecs.Boolean,
        static settings => settings.IsYoungPlayer,
        static (ageAssurance, permissions, isYoungPlayer) => new AvatarSettings(ageAssurance, permissions, isYoungPlayer));
}
