using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Authentication;

/// <summary>Sign-in settings for the in-game support desk (Helpshift), read at the end of the login reply only when bytes remain; each text has its own presence flag.</summary>
/// <param name="HelpshiftUserAuthenticationToken">Sign-in token that identifies the player to the support desk.</param>
/// <param name="HelpshiftPlatformId">Support-desk platform id.</param>
/// <param name="HelpshiftDomain">Support-desk domain.</param>
/// <param name="HelpshiftApiKey">Support-desk API key; iOS only checks that it is present.</param>
public sealed record HelpshiftSettings(string? HelpshiftUserAuthenticationToken, string? HelpshiftPlatformId, string? HelpshiftDomain, string? HelpshiftApiKey) : ICodecProvider<HelpshiftSettings>
{
    /// <inheritdoc />
    public static ICodec<HelpshiftSettings> Codec { get; } = Codecs.Composite(Codecs.Flagged(Codecs.OptionalUtf8String,
            absent: null,
            static text => text is not null),
        static value => value.HelpshiftUserAuthenticationToken,
        Codecs.Flagged(Codecs.OptionalUtf8String, absent: null, static text => text is not null),
        static value => value.HelpshiftPlatformId,
        Codecs.Flagged(Codecs.OptionalUtf8String, absent: null, static text => text is not null),
        static value => value.HelpshiftDomain,
        Codecs.Flagged(Codecs.OptionalUtf8String, absent: null, static text => text is not null),
        static value => value.HelpshiftApiKey,
        static (helpshiftUserAuthenticationToken, helpshiftPlatformId, helpshiftDomain, helpshiftApiKey) => new HelpshiftSettings(helpshiftUserAuthenticationToken,
            helpshiftPlatformId,
            helpshiftDomain,
            helpshiftApiKey));
}
