using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.ShopEvents.Purchases;

/// <summary>Starts a package purchase, keeping it pending until the server confirms or delivers it.</summary>
/// <param name="EventId">Shop event offering the package; 0 for the plain store.</param>
/// <param name="VariantId">Variant of that shop event.</param>
/// <param name="PackageGlobalId">Package table entry the player is buying.</param>
/// <param name="Origin">Where in the game the purchase started, as native numbers purchase origins.</param>
/// <param name="FarmPassPurchase">Farm Pass purchase slot the package is for; negative when it is not a Farm Pass purchase.</param>
/// <param name="TrackingContext">The first of three strings release 1.74.99 adds; a native capture sent "buy_diamonds" for a diamond purchase from the HUD.</param>
/// <param name="TrackingAction">The second of those strings; the same capture sent "open".</param>
/// <param name="TrackingOrigin">The third of those strings; the same capture sent "hud".</param>
public sealed record RequestShopPurchaseCommand(int EventId,
    int VariantId,
    int PackageGlobalId,
    int Origin,
    int FarmPassPurchase,
    string? TrackingContext = null,
    string? TrackingAction = null,
    string? TrackingOrigin = null) : CodecCommand<RequestShopPurchaseCommand>, ICommandCodecProvider<RequestShopPurchaseCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RequestShopPurchaseCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.BigEndianInt32,
        static command => command.EventId,
        Codecs.BigEndianInt32,
        static command => command.VariantId,
        Codecs.BigEndianInt32,
        static command => command.PackageGlobalId,
        Codecs.VarInt,
        static command => command.Origin,
        Codecs.VarInt,
        static command => command.FarmPassPurchase,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static command => command.TrackingContext,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static command => command.TrackingAction,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static command => command.TrackingOrigin,
        static (eventId, variantId, packageGlobalId, origin, farmPassPurchase, trackingContext, trackingAction, trackingOrigin) => new RequestShopPurchaseCommand(eventId,
            variantId,
            packageGlobalId,
            origin,
            farmPassPurchase,
            trackingContext,
            trackingAction,
            trackingOrigin)));
}
