using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Authentication;

/// <summary>The first LoginOkMessage block native reads only when bytes remain: compressed data and two flags.</summary>
/// <param name="CompressedPlayerToken">The signed player token (a JWT), zlib-compressed after a 4-byte little-endian length; the same token PlayerPermissionsMessage carries. The client only stores it.</param>
/// <param name="FirstFlag">Flag that follows the document; native stores it as read, and its meaning is not identified.</param>
/// <param name="IsSupercellIdDisabled">Whether Supercell ID sign-in stays switched off for this player.</param>
public sealed record LoginOkSessionData(ReadOnlyMemory<byte>? CompressedPlayerToken, bool FirstFlag, bool IsSupercellIdDisabled) : ICodecProvider<LoginOkSessionData>
{
    /// <inheritdoc />
    public static ICodec<LoginOkSessionData> Codec { get; } = Codecs.Composite(Codecs.OptionalByteArray,
        static value => value.CompressedPlayerToken,
        Codecs.Boolean,
        static value => value.FirstFlag,
        Codecs.Boolean,
        static value => value.IsSupercellIdDisabled,
        static (compressedPlayerToken, firstFlag, isSupercellIdDisabled) => new LoginOkSessionData(compressedPlayerToken,
            firstFlag,
            isSupercellIdDisabled));
}
