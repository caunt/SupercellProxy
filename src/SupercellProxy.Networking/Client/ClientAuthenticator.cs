using System.Collections.Immutable;

using SupercellProxy.Networking.Assets;
using SupercellProxy.Networking.Assets.Tables;
using SupercellProxy.Networking.Protocol;
using SupercellProxy.Networking.Protocol.Authentication;
using SupercellProxy.Networking.Protocol.Homes;
using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Sessions;
using SupercellProxy.Networking.Sessions.Anonymous;
using SupercellProxy.Networking.Transport;

namespace SupercellProxy.Networking.Client;

internal sealed class ClientAuthenticator(ProtocolClient client, GameAssetCache assets)
{
    internal static LoginMessage CreateLoginMessage(string fingerprintSha1, SessionTokenData? sessionToken, AppStore appStore, ProtocolConfiguration protocol)
    {
        ArgumentNullException.ThrowIfNull(protocol);

        return new LoginMessage
        {
            AccountId = LongId.Empty,
            PassToken = null,
            ResourceSha = fingerprintSha1,
            LoginVersion = protocol.LoginVersion,
            UniqueDeviceId = "",
            OpenUniqueDeviceId = "",
            MacAddress = "",
            DeviceModel = "",
            AdvertisingId = "",
            IsAndroid = true,
            OsVersion = "",
            UnknownString0 = "",
            AndroidId = "",
            PreferredLanguage = "",
            UnknownString1 = "",
            AdvertisingTrackingEnabled = true,
            IdForVendor = "",
            AppStore = appStore,
            SessionToken = sessionToken,
            StorefrontCountryCode = "",
            StorefrontId = "",
        };
    }

    internal async Task<GameAssetBundle> DiscoverAssetsAsync(CancellationToken cancellationToken)
    {
        try
        {
            LoginOkMessage unexpected = await LoginCoreAsync(client.Configuration.BootstrapFingerprintSha ?? string.Empty,
                sessionToken: null,
                AppStore.GooglePlay,
                requestOwnHome: false,
                allowAnonymous: false,
                credentials: null,
                cancellationToken).ConfigureAwait(continueOnCapturedContext: false);

            throw new InvalidDataException(message: $"Fingerprint discovery returned {unexpected.GetType().Name}.");
        }
        catch (LoginException exception) when (exception.LoginFailedMessage is { ErrorCode: LoginFailureType.OutdatedContent } content)
        {
            GameAssetFingerprint fingerprint = content.ParseGameAssetFingerprint();

            ImmutableArray<GameAsset> resources = await assets.GetAssetsAsync(fingerprint, content.AssetsUrlsFiltered, cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);

            return new GameAssetBundle(fingerprint, resources);
        }
    }

    internal async Task<DataTableResolver> LoadCatalogAsync(CancellationToken cancellationToken)
    {
        try
        {
            LoginOkMessage unexpectedLogin = await LoginCoreAsync(string.Empty,
                sessionToken: null,
                AppStore.GooglePlay,
                requestOwnHome: false,
                allowAnonymous: false,
                credentials: null,
                cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);

            throw new InvalidDataException(message: $"Catalog bootstrap returned {unexpectedLogin.GetType().Name} without asset metadata.");
        }
        catch (LoginException exception) when (exception.LoginFailedMessage is { ErrorCode: LoginFailureType.OutdatedContent } content)
        {
            ImmutableArray<GameAsset> resources = await assets.GetAssetsAsync(content.ParseGameAssetFingerprint(), content.AssetsUrlsFiltered, cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);

            return new DataTableResolver(resources);
        }
    }

    internal async Task<ClientLoginResult> LoginAnonymousAsync(GameAssetBundle assets, AnonymousAccountCredentials? credentials, bool requestOwnHome, CancellationToken cancellationToken)
    {
        LoginOkMessage login = await LoginCoreAsync(assets.Fingerprint.Sha,
            sessionToken: null,
            AppStore.GooglePlay,
            requestOwnHome,
            allowAnonymous: true,
            credentials,
            cancellationToken).ConfigureAwait(continueOnCapturedContext: false);

        return new ClientLoginResult(login, assets.Fingerprint, assets.Resources);
    }

    internal async Task<ClientLoginResult> LoginAsync(CancellationToken cancellationToken = default)
    {
        Func<bool, CancellationToken, Task<SessionTokenData>> provider = client.Configuration.SessionTokenProvider
            ?? throw new InvalidOperationException(message: "A session-token provider is required.");

        (GameAssetFingerprint fingerprint, ImmutableArray<GameAsset> resources) = await DiscoverAssetsAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);

        SessionTokenData token = await provider(arg1: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);

        LoginOkMessage login;

        try
        {
            login = await LoginCoreAsync(fingerprint.Sha,
                token,
                AppStore.GooglePlay,
                requestOwnHome: true,
                allowAnonymous: false,
                credentials: null,
                cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);
        }
        catch (LoginException exception) when (exception.LoginFailedMessage is { ErrorCode: LoginFailureType.InvalidToken })
        {
            token = await provider(arg1: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);

            login = await LoginCoreAsync(fingerprint.Sha,
                token,
                AppStore.GooglePlay,
                requestOwnHome: true,
                allowAnonymous: false,
                credentials: null,
                cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);
        }

        return new ClientLoginResult(login, fingerprint, resources);
    }

    private static TMessage Require<TMessage>(IMessage message)
        where TMessage : class, IMessage
    {
        LoginException.ThrowIfFailed(message);

        return message as TMessage
            ?? throw new InvalidOperationException(message: $"Expected {typeof(TMessage).Name}, but received {message.GetType().Name}.");
    }

    private ClientHelloMessage CreateClientHelloMessage(string fingerprintSha1, AppStore appStore)
    {
        return new ClientHelloMessage
        {
            ProtocolVersion = client.Protocol.ProtocolVersion,
            KeyVersion = client.Protocol.KeyVersion,
            MajorVersion = client.Protocol.MajorVersion,
            MinorVersion = client.Protocol.MinorVersion,
            PatchVersion = client.Protocol.PatchVersion,
            FingerprintSha1 = fingerprintSha1,
            DeviceType = 2,
            AppStore = appStore,
            Attachment = null,
        };
    }

    private async Task<LoginOkMessage> LoginAttemptAsync(string fingerprintSha1,
        SessionTokenData? sessionToken,
        AppStore appStore,
        bool requestOwnHome,
        bool allowAnonymous,
        AnonymousAccountCredentials? credentials,
        CancellationToken cancellationToken = default)
    {
        if (requestOwnHome && !allowAnonymous)
            SessionTokenData.ValidateAuthentication(sessionToken, TimeProvider.System);

        try
        {
            MessageChannel stream = await client.GetStreamAsync(cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);

            await stream.WriteAsync(CreateClientHelloMessage(fingerprintSha1, appStore), cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);

            ServerHelloMessage serverHello = Require<ServerHelloMessage>(await stream.ReadMessageAsync(cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false));

            await stream.SetupEncryptionAsync(RemotePeerRole.Server, serverHello.SessionKey, cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);

            LoginMessage loginMessage = CreateLoginMessage(fingerprintSha1, sessionToken, appStore, client.Protocol);

            if (allowAnonymous)
            {
                string deviceId = Guid.NewGuid().ToString(format: "D");

                // A fresh anonymous device reports the same random id in every device-id field.
                loginMessage.UniqueDeviceId = deviceId;
                loginMessage.OpenUniqueDeviceId = deviceId;
                loginMessage.AndroidId = deviceId;
                loginMessage.IdForVendor = deviceId;

                // Token logins leave the language empty, but anonymous ones name one.
                loginMessage.PreferredLanguage = "en";

                if (credentials is not null)
                {
                    loginMessage.AccountId = new LongId(int.CreateTruncating(credentials.AccountId >> 32),
                        int.CreateTruncating(credentials.AccountId));

                    loginMessage.PassToken = credentials.PassToken;
                }
            }

            await stream.WriteAsync(loginMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);

            LoginOkMessage loginOkMessage = Require<LoginOkMessage>(await stream.ReadMessageAsync(cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false));

            if (loginOkMessage.AccountId == LongId.Empty || (!allowAnonymous && (sessionToken is null || sessionToken.IsEmpty)))
                throw new InvalidDataException(message: "Authentication did not establish an account.");

            if (credentials is not null && loginOkMessage.AccountId.AsInt64 != credentials.AccountId)
                throw new InvalidDataException(message: "Authentication returned a different anonymous account.");

            if (requestOwnHome)
            {
                await stream.WriteAsync(new RequestOwnHomeMessage(), cancellationToken)
                    .ConfigureAwait(continueOnCapturedContext: false);
            }

            return loginOkMessage;
        }
        catch
        {
            await client.CloseTransportAsync().ConfigureAwait(continueOnCapturedContext: false);

            throw;
        }
    }

    private async Task<LoginOkMessage> LoginCoreAsync(string fingerprintSha1,
        SessionTokenData? sessionToken,
        AppStore appStore,
        bool requestOwnHome,
        bool allowAnonymous,
        AnonymousAccountCredentials? credentials,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await LoginAttemptAsync(fingerprintSha1,
                sessionToken,
                appStore,
                requestOwnHome,
                allowAnonymous,
                credentials,
                cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);
        }
        catch (LoginException exception) when (exception.LoginFailedMessage?.ErrorCode == LoginFailureType.OutdatedVersion && client.CanUpdateVersion)
        {
            await client.RefreshVersionAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);

            return await LoginAttemptAsync(fingerprintSha1,
                sessionToken,
                appStore,
                requestOwnHome,
                allowAnonymous,
                credentials,
                cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);
        }
    }
}
