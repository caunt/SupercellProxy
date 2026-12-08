using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Authentication;

/// <summary>
/// The in-game support (help desk) settings release 1.74.99 appends to <see cref="LoginOkMessage"/> and <see cref="LoginFailedMessage"/>: three
/// plain strings native reads only while payload bytes remain and hands to its support desk client.
/// </summary>
/// <param name="LoginToken">A signed token the support desk client logs the player in with.</param>
/// <param name="HelpCenterAddress">Address of the help center site, such as https://sc-hayday.zendesk.com/.</param>
/// <param name="ChannelKey">The support desk channel key, Base64 JSON that names its settings address; native skips initialising support when it is empty.</param>
public sealed record SupportSettings(string? LoginToken, string? HelpCenterAddress, string? ChannelKey) : ICodecProvider<SupportSettings>
{
    /// <inheritdoc />
    public static ICodec<SupportSettings> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static value => value.LoginToken,
        Codecs.OptionalUtf8String,
        static value => value.HelpCenterAddress,
        Codecs.OptionalUtf8String,
        static value => value.ChannelKey,
        static (loginToken, helpCenterAddress, channelKey) => new SupportSettings(loginToken, helpCenterAddress, channelKey));
}
