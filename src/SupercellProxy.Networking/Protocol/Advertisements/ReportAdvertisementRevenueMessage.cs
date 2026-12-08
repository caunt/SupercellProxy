using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Advertisements;

/// <summary>Reports the revenue of a rewarded advertisement.</summary>
/// <param name="Network">Name of the ad network that served the video.</param>
/// <param name="Revenue">Earnings the ad SDK reported for this showing.</param>
/// <param name="Currency">Currency code of <paramref name="Revenue"/>.</param>
/// <param name="Placement">Ad SDK placement name of the in-game offer.</param>
/// <param name="AdvertisementId">Ad identifier the ad SDK reported for this showing.</param>
/// <param name="Precision">How exact the ad SDK says the revenue figure is, as its own label.</param>
/// <param name="AdvertisementFormat">The advertisement format; release 1.74.99 added it and native always sends <c>rewarded</c>.</param>
/// <param name="AdvertisementEvent">Which ad SDK lifecycle event the report is for, added in release 1.74.99: 1 when the ad started and 2 when it finished (both with zero revenue), 6 when it was paid (with the revenue).</param>
public sealed record ReportAdvertisementRevenueMessage(string? Network,
    float Revenue,
    string? Currency,
    string? Placement,
    string? AdvertisementId,
    string? Precision,
    string? AdvertisementFormat = null,
    int AdvertisementEvent = 0) : CodecMessage<ReportAdvertisementRevenueMessage>, ICodecProvider<ReportAdvertisementRevenueMessage>
{
    /// <inheritdoc />
    public static ICodec<ReportAdvertisementRevenueMessage> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.OptionalUtf8String,
            static message => message.Network,
            Codecs.BigEndianFloat,
            static message => message.Revenue,
            Codecs.OptionalUtf8String,
            static message => message.Currency,
            Codecs.OptionalUtf8String,
            static message => message.Placement,
            Codecs.OptionalUtf8String,
            static message => message.AdvertisementId,
            Codecs.OptionalUtf8String,
            static message => message.Precision,
            static (network, revenue, currency, placement, advertisementId, precision) => new ReportAdvertisementRevenueMessage(network,
                revenue,
                currency,
                placement,
                advertisementId,
                precision)),
        new ReleaseLayout<ReportAdvertisementRevenueMessage>(Release17499.Version,
            Codecs.Composite(Codecs.OptionalUtf8String,
                static message => message.AdvertisementFormat,
                Codecs.OptionalUtf8String,
                static message => message.Network,
                Codecs.BigEndianFloat,
                static message => message.Revenue,
                Codecs.OptionalUtf8String,
                static message => message.AdvertisementId,
                Codecs.OptionalUtf8String,
                static message => message.Currency,
                Codecs.OptionalUtf8String,
                static message => message.Placement,
                Codecs.OptionalUtf8String,
                static message => message.Precision,
                Codecs.BigEndianInt32,
                static message => message.AdvertisementEvent,
                static (advertisementFormat, network, revenue, advertisementId, currency, placement, precision, advertisementEvent) => new ReportAdvertisementRevenueMessage(network,
                    revenue,
                    currency,
                    placement,
                    advertisementId,
                    precision,
                    advertisementFormat,
                    advertisementEvent))));
}
