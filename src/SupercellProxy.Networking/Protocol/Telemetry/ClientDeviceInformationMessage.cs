using System.Collections.Immutable;
using System.Text.Json;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry;

/// <summary>Reports the device, install and consent details after login.</summary>
/// <param name="UserAgent">Browser user agent of the device's web view.</param>
/// <param name="OsVersion">Operating system version, such as 16.</param>
/// <param name="Locale">Device language and region, such as en-US.</param>
/// <param name="AppVersion">Game release, such as 1.73.81.</param>
/// <param name="AdvertisingId">The device's advertising identifier.</param>
/// <param name="DeviceModel">Device model name, such as SM-S908B.</param>
/// <param name="AndroidId">The Android device id; empty on iOS and in every capture.</param>
/// <param name="Imei">The phone's IMEI; empty, as modern Android withholds it.</param>
/// <param name="OpenUdid">The OpenUDID device id; empty in every capture.</param>
/// <param name="InstallReferrer">Store referrer the app was installed through, such as utm_source=google-play&amp;utm_medium=organic.</param>
/// <param name="DeepLinkAddress">The link the game was last opened with; empty when none.</param>
/// <param name="ReservedText">Always empty: native never fills it.</param>
/// <param name="Platform">Platform of the game: 0 on iOS, 1 on Android.</param>
/// <param name="InstallBeginTimestamp">Unix time in seconds when the store install began; fixed per install.</param>
/// <param name="ReferrerClickTimestamp">Unix time in seconds of the store-link click that led to the install; 0 for organic installs.</param>
/// <param name="IsAdvertisingTrackingAllowed">Whether the player allows advertising tracking.</param>
/// <param name="IsInstantAppLaunch">Whether the install came through a Google Play Instant launch.</param>
/// <param name="AndroidOnlyFlag">Set only by the Android build; clear in every capture.</param>
/// <param name="HasAttributionDetails">Whether the attribution details below were sent.</param>
/// <param name="AttributionDetail1">First of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail2">Second of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail3">Third of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail4">Fourth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail5">Fifth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail6">Sixth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail7">Seventh of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail8">Eighth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail9">Ninth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail10">Tenth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail11">Eleventh of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail12">Twelfth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail13">Thirteenth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail14">Fourteenth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail15">Fifteenth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="AttributionDetail16">Sixteenth of the sixteen texts of the install-attribution record, in native order; empty when <see cref="HasAttributionDetails"/> is clear, and empty in every capture.</param>
/// <param name="VendorId">Device id for this vendor's apps: iOS identifierForVendor; on Android a 36-character id (app set id).</param>
/// <param name="AppleSearchAdsAttributionToken">The Apple Search Ads attribution token; empty on Android.</param>
/// <param name="AndroidOnlyText">Filled only by the Android build; empty in every capture.</param>
/// <param name="InstanceId">Identifier of the app installation: a Unix time in milliseconds, a dash and a random number.</param>
/// <param name="ConsentJson">The consent template states as JSON.</param>
/// <param name="ConsentControllerId">Identifier of the privacy consent record the consent states belong to.</param>
/// <param name="FirebaseAppInstanceId">The Firebase Analytics app instance id, 32 hexadecimal digits, fixed per install.</param>
/// <param name="AndroidOnlyValue">Filled only by the Android build; 0 in every capture.</param>
public sealed record ClientDeviceInformationMessage(string? UserAgent,
    string? OsVersion,
    string? Locale,
    string? AppVersion,
    string? AdvertisingId,
    string? DeviceModel,
    string? AndroidId,
    string? Imei,
    string? OpenUdid,
    string? InstallReferrer,
    string? DeepLinkAddress,
    string? ReservedText,
    int Platform,
    long InstallBeginTimestamp,
    long ReferrerClickTimestamp,
    bool IsAdvertisingTrackingAllowed,
    bool IsInstantAppLaunch,
    bool AndroidOnlyFlag,
    bool HasAttributionDetails,
    string? AttributionDetail1,
    string? AttributionDetail2,
    string? AttributionDetail3,
    string? AttributionDetail4,
    string? AttributionDetail5,
    string? AttributionDetail6,
    string? AttributionDetail7,
    string? AttributionDetail8,
    string? AttributionDetail9,
    string? AttributionDetail10,
    string? AttributionDetail11,
    string? AttributionDetail12,
    string? AttributionDetail13,
    string? AttributionDetail14,
    string? AttributionDetail15,
    string? AttributionDetail16,
    string? VendorId,
    string? AppleSearchAdsAttributionToken,
    string? AndroidOnlyText,
    string? InstanceId,
    string? ConsentJson,
    string? ConsentControllerId,
    string? FirebaseAppInstanceId,
    int AndroidOnlyValue) : CodecMessage<ClientDeviceInformationMessage>, ICodecProvider<ClientDeviceInformationMessage>
{
    /// <inheritdoc />
    public static ICodec<ClientDeviceInformationMessage> Codec { get; } = Codecs.Composite(DeviceTexts.Codec,
        static message => new DeviceTexts(message.UserAgent,
            message.OsVersion,
            message.Locale,
            message.AppVersion,
            message.AdvertisingId,
            message.DeviceModel,
            message.AndroidId,
            message.Imei,
            message.OpenUdid,
            message.InstallReferrer,
            message.DeepLinkAddress,
            message.ReservedText),
        Values.Codec,
        static message => new Values(message.Platform, message.InstallBeginTimestamp, message.ReferrerClickTimestamp),
        Flags.Codec,
        static message => new Flags(message.IsAdvertisingTrackingAllowed,
            message.IsInstantAppLaunch,
            message.AndroidOnlyFlag,
            message.HasAttributionDetails),
        ExtendedTexts.Codec,
        static message => new ExtendedTexts(message.AttributionDetail1,
            message.AttributionDetail2,
            message.AttributionDetail3,
            message.AttributionDetail4,
            message.AttributionDetail5,
            message.AttributionDetail6,
            message.AttributionDetail7,
            message.AttributionDetail8,
            message.AttributionDetail9,
            message.AttributionDetail10,
            message.AttributionDetail11,
            message.AttributionDetail12,
            message.AttributionDetail13,
            message.AttributionDetail14,
            message.AttributionDetail15,
            message.AttributionDetail16),
        IdentityTexts.Codec,
        static message => new IdentityTexts(message.VendorId,
            message.AppleSearchAdsAttributionToken,
            message.AndroidOnlyText,
            message.InstanceId,
            message.ConsentJson,
            message.ConsentControllerId,
            message.FirebaseAppInstanceId),
        Codecs.BigEndianInt32,
        static message => message.AndroidOnlyValue,
        static (deviceTexts, values, flags, extendedTexts, identityTexts, androidOnlyValue) => new ClientDeviceInformationMessage(deviceTexts.UserAgent,
            deviceTexts.OsVersion,
            deviceTexts.Locale,
            deviceTexts.AppVersion,
            deviceTexts.AdvertisingId,
            deviceTexts.DeviceModel,
            deviceTexts.AndroidId,
            deviceTexts.Imei,
            deviceTexts.OpenUdid,
            deviceTexts.InstallReferrer,
            deviceTexts.DeepLinkAddress,
            deviceTexts.ReservedText,
            values.Platform,
            values.InstallBeginTimestamp,
            values.ReferrerClickTimestamp,
            flags.IsAdvertisingTrackingAllowed,
            flags.IsInstantAppLaunch,
            flags.AndroidOnlyFlag,
            flags.HasAttributionDetails,
            extendedTexts.AttributionDetail1,
            extendedTexts.AttributionDetail2,
            extendedTexts.AttributionDetail3,
            extendedTexts.AttributionDetail4,
            extendedTexts.AttributionDetail5,
            extendedTexts.AttributionDetail6,
            extendedTexts.AttributionDetail7,
            extendedTexts.AttributionDetail8,
            extendedTexts.AttributionDetail9,
            extendedTexts.AttributionDetail10,
            extendedTexts.AttributionDetail11,
            extendedTexts.AttributionDetail12,
            extendedTexts.AttributionDetail13,
            extendedTexts.AttributionDetail14,
            extendedTexts.AttributionDetail15,
            extendedTexts.AttributionDetail16,
            identityTexts.VendorId,
            identityTexts.AppleSearchAdsAttributionToken,
            identityTexts.AndroidOnlyText,
            identityTexts.InstanceId,
            identityTexts.ConsentJson,
            identityTexts.ConsentControllerId,
            identityTexts.FirebaseAppInstanceId,
            androidOnlyValue));

    /// <summary>Reads the consent template answers from <see cref="ConsentJson"/>.</summary>
    /// <returns>One state per template, in the order sent; empty when no consent text was sent.</returns>
    public ImmutableArray<ConsentTemplateState> ReadConsents()
    {
        return ConsentJson is { Length: > 0 } text ? JsonSerializer.Deserialize<ImmutableArray<ConsentTemplateState>>(text) : [];
    }

    // The device and app texts native reads first.
    private readonly record struct DeviceTexts(string? UserAgent,
        string? OsVersion,
        string? Locale,
        string? AppVersion,
        string? AdvertisingId,
        string? DeviceModel,
        string? AndroidId,
        string? Imei,
        string? OpenUdid,
        string? InstallReferrer,
        string? DeepLinkAddress,
        string? ReservedText)
    {
        public static ICodec<DeviceTexts> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
            static segment => segment.UserAgent,
            Codecs.OptionalUtf8String,
            static segment => segment.OsVersion,
            Codecs.OptionalUtf8String,
            static segment => segment.Locale,
            Codecs.OptionalUtf8String,
            static segment => segment.AppVersion,
            Codecs.OptionalUtf8String,
            static segment => segment.AdvertisingId,
            Codecs.OptionalUtf8String,
            static segment => segment.DeviceModel,
            Codecs.OptionalUtf8String,
            static segment => segment.AndroidId,
            Codecs.OptionalUtf8String,
            static segment => segment.Imei,
            Codecs.OptionalUtf8String,
            static segment => segment.OpenUdid,
            Codecs.OptionalUtf8String,
            static segment => segment.InstallReferrer,
            Codecs.OptionalUtf8String,
            static segment => segment.DeepLinkAddress,
            Codecs.OptionalUtf8String,
            static segment => segment.ReservedText,
            static (userAgent,
                osVersion,
                locale,
                appVersion,
                advertisingId,
                deviceModel,
                androidId,
                imei,
                openUdid,
                installReferrer,
                deepLinkAddress,
                reservedText) => new DeviceTexts(userAgent,
                    osVersion,
                    locale,
                    appVersion,
                    advertisingId,
                    deviceModel,
                    androidId,
                    imei,
                    openUdid,
                    installReferrer,
                    deepLinkAddress,
                    reservedText));
    }

    // The first sixteen texts native reads after the flags.
    private readonly record struct ExtendedTexts(string? AttributionDetail1,
        string? AttributionDetail2,
        string? AttributionDetail3,
        string? AttributionDetail4,
        string? AttributionDetail5,
        string? AttributionDetail6,
        string? AttributionDetail7,
        string? AttributionDetail8,
        string? AttributionDetail9,
        string? AttributionDetail10,
        string? AttributionDetail11,
        string? AttributionDetail12,
        string? AttributionDetail13,
        string? AttributionDetail14,
        string? AttributionDetail15,
        string? AttributionDetail16)
    {
        public static ICodec<ExtendedTexts> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail1,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail2,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail3,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail4,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail5,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail6,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail7,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail8,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail9,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail10,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail11,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail12,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail13,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail14,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail15,
            Codecs.OptionalUtf8String,
            static segment => segment.AttributionDetail16,
            static (attributionDetail1,
                attributionDetail2,
                attributionDetail3,
                attributionDetail4,
                attributionDetail5,
                attributionDetail6,
                attributionDetail7,
                attributionDetail8,
                attributionDetail9,
                attributionDetail10,
                attributionDetail11,
                attributionDetail12,
                attributionDetail13,
                attributionDetail14,
                attributionDetail15,
                attributionDetail16) => new ExtendedTexts(attributionDetail1,
                    attributionDetail2,
                    attributionDetail3,
                    attributionDetail4,
                    attributionDetail5,
                    attributionDetail6,
                    attributionDetail7,
                    attributionDetail8,
                    attributionDetail9,
                    attributionDetail10,
                    attributionDetail11,
                    attributionDetail12,
                    attributionDetail13,
                    attributionDetail14,
                    attributionDetail15,
                    attributionDetail16));
    }

    // The four flags native reads together.
    private readonly record struct Flags(bool IsAdvertisingTrackingAllowed, bool IsInstantAppLaunch, bool AndroidOnlyFlag, bool HasAttributionDetails)
    {
        public static ICodec<Flags> Codec { get; } = Codecs.Composite(Codecs.Boolean,
            static segment => segment.IsAdvertisingTrackingAllowed,
            Codecs.Boolean,
            static segment => segment.IsInstantAppLaunch,
            Codecs.Boolean,
            static segment => segment.AndroidOnlyFlag,
            Codecs.Boolean,
            static segment => segment.HasAttributionDetails,
            static (isAdvertisingTrackingAllowed, isInstantAppLaunch, androidOnlyFlag, hasAttributionDetails) => new Flags(isAdvertisingTrackingAllowed,
                isInstantAppLaunch,
                androidOnlyFlag,
                hasAttributionDetails));
    }

    // The texts native reads before the trailing value, including the instance and consent ids.
    private readonly record struct IdentityTexts(string? VendorId,
        string? AppleSearchAdsAttributionToken,
        string? AndroidOnlyText,
        string? InstanceId,
        string? ConsentJson,
        string? ConsentControllerId,
        string? FirebaseAppInstanceId)
    {
        public static ICodec<IdentityTexts> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
            static segment => segment.VendorId,
            Codecs.OptionalUtf8String,
            static segment => segment.AppleSearchAdsAttributionToken,
            Codecs.OptionalUtf8String,
            static segment => segment.AndroidOnlyText,
            Codecs.OptionalUtf8String,
            static segment => segment.InstanceId,
            Codecs.OptionalUtf8String,
            static segment => segment.ConsentJson,
            Codecs.OptionalUtf8String,
            static segment => segment.ConsentControllerId,
            Codecs.OptionalUtf8String,
            static segment => segment.FirebaseAppInstanceId,
            static (vendorId, appleSearchAdsAttributionToken, androidOnlyText, instanceId, consentJson, consentControllerId, firebaseAppInstanceId) => new IdentityTexts(vendorId,
                appleSearchAdsAttributionToken,
                androidOnlyText,
                instanceId,
                consentJson,
                consentControllerId,
                firebaseAppInstanceId));
    }

    // The values native reads after the device texts.
    private readonly record struct Values(int Platform, long InstallBeginTimestamp, long ReferrerClickTimestamp)
    {
        public static ICodec<Values> Codec { get; } = Codecs.Composite(Codecs.VarInt,
            static segment => segment.Platform,
            Codecs.BigEndianInt64,
            static segment => segment.InstallBeginTimestamp,
            Codecs.BigEndianInt64,
            static segment => segment.ReferrerClickTimestamp,
            static (platform, installBeginTimestamp, referrerClickTimestamp) => new Values(platform,
                installBeginTimestamp,
                referrerClickTimestamp));
    }
}
