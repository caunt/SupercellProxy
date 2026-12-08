using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MovieTickets;

/// <summary>Clears the shop notification of the consumable ad movie ticket after its ad button has been shown, as <see cref="ClearMovieTicketShopNotificationsCommand"/> does for the shop ticket placements.</summary>
public sealed record ClearConsumableAdTicketNotificationCommand : CodecCommand<ClearConsumableAdTicketNotificationCommand>, ICommandCodecProvider<ClearConsumableAdTicketNotificationCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ClearConsumableAdTicketNotificationCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new ClearConsumableAdTicketNotificationCommand()), CommandLayout.MetadataFirst);
}
