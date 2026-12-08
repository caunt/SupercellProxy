using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Inventory.Revocations;

/// <summary>
/// Acknowledges the current revoke notice (native execute 0x1004a13ec, encode 0x1004a1590): the server drops it when it matches the notice the
/// client sends.
/// </summary>
/// <param name="Notice">The notice the player saw; <see langword="null"/> when the client sends none.</param>
public sealed record AcknowledgeRevokeNoticeCommand(RevokeNotice? Notice) : CodecCommand<AcknowledgeRevokeNoticeCommand>, ICommandCodecProvider<AcknowledgeRevokeNoticeCommand>
{
    /// <inheritdoc />
    public static CommandCodec<AcknowledgeRevokeNoticeCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Optional(RevokeNotice.Codec),
        static command => command.Notice,
        static notice => new AcknowledgeRevokeNoticeCommand(notice)));
}
