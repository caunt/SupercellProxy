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
/// <param name="UnknownString0">A string release 1.74.99 sends first; its meaning is not identified.</param>
/// <param name="Unknown0">A 32-bit number release 1.74.99 sends last; its meaning is not identified.</param>
public sealed record ReportAdvertisementRevenueMessage(string? Network,
    float Revenue,
    string? Currency,
    string? Placement,
    string? AdvertisementId,
    string? Precision,
    string? UnknownString0 = null,
    int Unknown0 = 0) : CodecMessage<ReportAdvertisementRevenueMessage>, ICodecProvider<ReportAdvertisementRevenueMessage>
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
                static message => message.UnknownString0,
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
                static message => message.Unknown0,
                static (unknownString0, network, revenue, advertisementId, currency, placement, precision, unknown0) => new ReportAdvertisementRevenueMessage(network,
                    revenue,
                    currency,
                    placement,
                    advertisementId,
                    precision,
                    unknownString0,
                    unknown0))));
}
