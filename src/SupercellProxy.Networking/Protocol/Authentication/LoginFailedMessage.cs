using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;

using Nito.Disposables.Internals;

using SupercellProxy.Networking.Assets;
using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Authentication;

/// <summary>
/// Clientbound refusal of a login: outdated assets or app, invalid credentials or token, maintenance, a ban, a redirect to another
/// server, and similar. The error code says which; the fields that matter for it are filled in.
/// </summary>
public sealed record LoginFailedMessage : CodecMessage<LoginFailedMessage>, ICodecProvider<LoginFailedMessage>
{
    /// <summary>
    /// Gets the wire codec.
    /// </summary>
    /// <value>
    /// A composite codec that reads and writes the fields in wire order: the error code, manifest, reason, maintenance time, support switch, update address,
    /// the two ban numbers, the support block, the asset addresses and finally the redirect host.
    /// </value>
    public static ICodec<LoginFailedMessage> Codec { get; } = Codecs.Composite(Codecs.Enum<LoginFailureType>(Codecs.BigEndianInt32),
        static message => message.ErrorCode,
        Codecs.OptionalUtf8String,
        static message => message.GameAssetFingerprintData,
        Codecs.OptionalUtf8String,
        static message => message.Reason,
        Codecs.BigEndianInt32,
        static message => message.EstimatedMaintenanceSeconds,
        Codecs.Boolean,
        static message => message.CanContactSupport,
        Codecs.OptionalUtf8String,
        static message => message.UpdateAddress,
        Codecs.VarInt,
        static message => message.BanSecondsRemaining,
        Codecs.VarInt,
        static message => message.BanReasonCode,
        Codecs.Flagged(Codecs.LongId, LongId.Empty, static value => value != LongId.Empty),
        static message => message.AccountId,
        FlaggedString(),
        static message => message.HelpshiftUserAuthenticationToken,
        FlaggedString(),
        static message => message.HelpshiftPlatformId,
        FlaggedString(),
        static message => message.HelpshiftDomain,
        FlaggedString(),
        static message => message.HelpshiftApiKey,
        Codecs.Array(Codecs.OptionalUtf8String, CollectionCount.BigEndianInt32.WithNegativeAsEmpty()),
        static message => message.AssetsUrls,
        Codecs.OptionalUtf8String,
        static message => message.RedirectHost,
        // Release 1.74.99 appends three strings; native reads them only while payload bytes remain.
        Codecs.Trailing(SupportSettings.Codec),
        static message => message.SupportSettings,
        static (errorCode,
            gameAssetFingerprintData,
            reason,
            estimatedMaintenanceSeconds,
            canContactSupport,
            updateAddress,
            banSecondsRemaining,
            banReasonCode,
            accountId,
            helpshiftUserAuthenticationToken,
            helpshiftPlatformId,
            helpshiftDomain,
            helpshiftApiKey,
            assetsUrls,
            redirectHost,
            supportSettings) => new LoginFailedMessage
            {
                SupportSettings = supportSettings,
                ErrorCode = errorCode,
                GameAssetFingerprintData = gameAssetFingerprintData,
                Reason = reason,
                EstimatedMaintenanceSeconds = estimatedMaintenanceSeconds,
                CanContactSupport = canContactSupport,
                UpdateAddress = updateAddress,
                BanSecondsRemaining = banSecondsRemaining,
                BanReasonCode = banReasonCode,
                AccountId = accountId,
                HelpshiftUserAuthenticationToken = helpshiftUserAuthenticationToken,
                HelpshiftPlatformId = helpshiftPlatformId,
                HelpshiftDomain = helpshiftDomain,
                HelpshiftApiKey = helpshiftApiKey,
                AssetsUrls = assetsUrls,
                RedirectHost = redirectHost,
            });

    private static readonly JsonSerializerOptions DocumentSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    /// <summary>
    /// Gets or sets the asset server addresses to download a new bundle from, in order of preference, as sent; entries may be <see langword="null"/> or blank.
    /// </summary>
    /// <value>
    /// The base addresses from an Int32-counted array of optional strings; empty by default and when the server writes a negative count.
    /// </value>
    public ImmutableArray<string?> AssetsUrls { get; init; } = [];

    /// <summary>
    /// Gets the asset server addresses with <see langword="null"/> and blank entries removed, ready to try one after another.
    /// </summary>
    /// <value>
    /// A lazily filtered view of <see cref="AssetsUrls"/> in the server's order; it is empty when the server sent no usable address.
    /// </value>
    public IEnumerable<string> AssetsUrlsFiltered =>
        AssetsUrls.Where(static address => !string.IsNullOrWhiteSpace(address)).WhereNotNull();

    /// <summary>
    /// Gets or sets why the login was refused; it decides which other fields carry information (manifest, maintenance time, redirect host).
    /// </summary>
    /// <value>
    /// The refusal code, written first as a 32-bit integer; codes not named in <see cref="LoginFailureType"/> are kept as their raw number.
    /// </value>
    public required LoginFailureType ErrorCode { get; init; }

    /// <summary>
    /// Gets or sets the server's estimated remaining maintenance duration in seconds.
    /// Nonpositive values do not provide a positive countdown. Used when <see cref="ErrorCode"/> is <see cref="LoginFailureType.Maintenance"/>.
    /// </summary>
    /// <value>
    /// A 32-bit count of seconds until the servers are expected back; 0 by default and for refusals other than maintenance.
    /// </value>
    public int EstimatedMaintenanceSeconds { get; init; }

    /// <summary>
    /// Gets or sets the current asset manifest as raw JSON text; <see langword="null"/> when the refusal is not about outdated content.
    /// </summary>
    /// <value>
    /// The fingerprint JSON (bundle hash, version and per-file hashes) exactly as sent; <see cref="GameAssetFingerprint"/> parses it on each read.
    /// </value>
    public string? GameAssetFingerprintData { get; init; }

    /// <summary>
    /// Gets or sets the human-readable explanation from the server, such as a ban reason; <see langword="null"/> or empty when none is given.
    /// </summary>
    /// <value>
    /// Free text shown to the player; <see cref="Client.LoginException"/> appends it to its message when it is not blank.
    /// </value>
    public string? Reason { get; init; }

    /// <summary>
    /// Gets or sets the game server host the client should connect to instead, sent with a redirection refusal.
    /// </summary>
    /// <value>
    /// The host written as the last field of the message; <see langword="null"/> unless <see cref="ErrorCode"/> is
    /// <see cref="LoginFailureType.Redirection"/>.
    /// </value>
    public string? RedirectHost { get; init; }

    /// <summary>Gets or sets whether the ban dialog offers a button to contact player support.</summary>
    /// <value>
    /// <see langword="true"/> if the server set this flag; otherwise, <see langword="false"/>.
    /// </value>
    /// <remarks>The flag is the Boolean written between <see cref="EstimatedMaintenanceSeconds"/> and <see cref="UpdateAddress"/>, and it defaults to <see langword="false"/>.</remarks>
    public bool CanContactSupport { get; init; }

    /// <summary>Gets or sets the first of two numbers the server sends between the update address and the refused account's id, inside the block that serves the ban and support dialogs. The client never reads it; no capture contains this message.</summary>
    /// <value>
    /// A variable-length integer written right after <see cref="UpdateAddress"/>; it defaults to 0.
    /// </value>
    public int BanSecondsRemaining { get; init; }

    /// <summary>Gets or sets the second of the two numbers; never read by the client; no captures.</summary>
    /// <value>
    /// A variable-length integer written right after <see cref="BanSecondsRemaining"/>; it defaults to 0.
    /// </value>
    public int BanReasonCode { get; init; }

    /// <summary>Gets or sets the id of the refused account, given to the support tool as the player id.</summary>
    /// <value>
    /// A presence flag followed, when set, by a high/low id pair; <see cref="LongId.Empty"/> when the flag is clear, which is also the default.
    /// </value>
    public LongId AccountId { get; init; }

    /// <summary>Gets or sets the sign-in token for the in-game support desk, so a refused player can still reach support.</summary>
    /// <value>
    /// A presence flag followed, when set, by an optional string; <see langword="null"/> when the server sends none, and a blank value is written
    /// back with the flag cleared.
    /// </value>
    public string? HelpshiftUserAuthenticationToken { get; init; }

    /// <summary>Gets or sets the support-desk platform id.</summary>
    /// <value>
    /// A flag-prefixed optional string written after <see cref="HelpshiftUserAuthenticationToken"/>; <see langword="null"/> when the server sends none, and a blank value
    /// is written back as absent.
    /// </value>
    public string? HelpshiftPlatformId { get; init; }

    /// <summary>Gets or sets the support-desk domain.</summary>
    /// <value>
    /// A flag-prefixed optional string written after <see cref="HelpshiftPlatformId"/>; <see langword="null"/> when the server sends none, and a blank value
    /// is written back as absent.
    /// </value>
    public string? HelpshiftDomain { get; init; }

    /// <summary>Gets or sets the support-desk API key.</summary>
    /// <value>
    /// A flag-prefixed optional string written just before <see cref="AssetsUrls"/>; <see langword="null"/> when the server sends none, and a blank
    /// value is written back as absent.
    /// </value>
    public string? HelpshiftApiKey { get; init; }

    /// <summary>Gets or sets the support desk settings release 1.74.99 appends after <see cref="RedirectHost"/>.</summary>
    /// <value>The support login token, help center address and channel key, or <see langword="null"/> when the payload ends before them, as it does for older releases.</value>
    public SupportSettings? SupportSettings { get; init; }

    /// <summary>
    /// Gets or sets the store page the player is sent to when the refusal says the app itself is outdated.
    /// </summary>
    /// <value>
    /// An address written as an optional string after <see cref="CanContactSupport"/>; <see langword="null"/> when the server sends none, and it is serialized
    /// to JSON as <c>UpdateUrl</c>.
    /// </value>
    [JsonPropertyName("UpdateUrl")]
    public string? UpdateAddress { get; init; }

    /// <summary>
    /// Parses the current asset manifest from <see cref="GameAssetFingerprintData"/>; present when the error code is out-of-date content.
    /// A method rather than a property, so printing the message never throws for a refusal that carries no manifest (2026-12-07: a
    /// login refused without one was logged as "GameAssetFingerprintData is <see langword="null"/>" and its real reason was lost).
    /// </summary>
    /// <returns>
    /// A new <see cref="Assets.GameAssetFingerprint"/> deserialized from the camel-case JSON, holding the bundle hash, its version and the
    /// hash of each file.
    /// </returns>
    /// <exception cref="InvalidOperationException">The message carries no manifest, or the manifest is not valid JSON.</exception>
    public GameAssetFingerprint ParseGameAssetFingerprint()
    {
        string resourceFingerprintData = GameAssetFingerprintData
            ?? throw new InvalidOperationException(message: $"{nameof(GameAssetFingerprintData)} is null.");

        GameAssetFingerprint resourceFingerprint = JsonSerializer.Deserialize<GameAssetFingerprint>(resourceFingerprintData, DocumentSerializerOptions)
            ?? throw new InvalidOperationException(message: $"Failed to deserialize {nameof(GameAssetFingerprint)} from {nameof(GameAssetFingerprintData)}:\n{GameAssetFingerprintData}");

        return resourceFingerprint;
    }

    private static ICodec<string?> FlaggedString()
    {
        return Codecs.Flagged(Codecs.OptionalUtf8String, string.Empty, static value => !string.IsNullOrWhiteSpace(value));
    }
}
