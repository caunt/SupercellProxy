using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Authentication;

/// <summary>The first LoginOkMessage block native reads only when bytes remain: compressed data and two flags.</summary>
/// <param name="CompressedPlayerToken">The signed player token (a JWT), zlib-compressed after a 4-byte little-endian length; the same token PlayerPermissionsMessage carries. The client only stores it.</param>
/// <param name="IsSupercellIdRequired">Flag that follows the player token, next to the Supercell ID switch. The client stores it as read and never uses it; <see langword="false"/> in every capture.</param>
/// <param name="IsSupercellIdDisabled">Whether Supercell ID sign-in stays switched off for this player.</param>
public sealed record LoginOkSessionData(ReadOnlyMemory<byte>? CompressedPlayerToken, bool IsSupercellIdRequired, bool IsSupercellIdDisabled) : ICodecProvider<LoginOkSessionData>
{
    /// <inheritdoc />
    public static ICodec<LoginOkSessionData> Codec { get; } = Codecs.Composite(Codecs.OptionalByteArray,
        static value => value.CompressedPlayerToken,
        Codecs.Boolean,
        static value => value.IsSupercellIdRequired,
        Codecs.Boolean,
        static value => value.IsSupercellIdDisabled,
        static (compressedPlayerToken, isSupercellIdRequired, isSupercellIdDisabled) => new LoginOkSessionData(compressedPlayerToken,
            isSupercellIdRequired,
            isSupercellIdDisabled));
}
