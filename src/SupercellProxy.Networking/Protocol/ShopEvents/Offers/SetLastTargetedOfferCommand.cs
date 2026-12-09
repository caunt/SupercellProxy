using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.ShopEvents.Offers;

/// <summary>
/// Remembers the targeted offer the client last showed (execute 0x1004b0cec; it was taken for opening Hay Day Wrapped): native refuses an empty
/// id (1) and stores it on the offer manager (+0x38).
/// </summary>
/// <param name="OfferId">The targeted offer's id.</param>
public sealed record SetLastTargetedOfferCommand(string? OfferId) : CodecCommand<SetLastTargetedOfferCommand>, ICommandCodecProvider<SetLastTargetedOfferCommand>
{
    /// <inheritdoc />
    public static CommandCodec<SetLastTargetedOfferCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.OptionalUtf8String,
        static command => command.OfferId,
        static offerId => new SetLastTargetedOfferCommand(offerId)));
}
