using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether.Invites;

/// <summary>One player entry of the Farm Together protocol: an invite in <see cref="FarmTogetherInvitesMessage"/>, or a team member in <see cref="Team.FarmTogetherStateMessage"/>.</summary>
/// <param name="Contribution">How much the player has contributed to the team; the member tooltip shows it as the contributed amount, and invite candidates carry 0.</param>
/// <param name="Level">The player's experience level, shown on the member icon and tooltip.</param>
/// <param name="PlayerId">Account id of the player the entry is about.</param>
/// <param name="Name">The player's name, at most 900000 bytes.</param>
public sealed record FarmTogetherPlayer(int Contribution, int Level, LongId? PlayerId, string? Name) : ICodecProvider<FarmTogetherPlayer>
{
    /// <inheritdoc />
    public static ICodec<FarmTogetherPlayer> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.Contribution,
        Codecs.VarInt,
        static value => value.Level,
        Codecs.OptionalLongId,
        static value => value.PlayerId,
        Codecs.OptionalUtf8String,
        static value => value.Name,
        static (contribution, level, playerId, name) => new FarmTogetherPlayer(contribution, level, playerId, name));
}
