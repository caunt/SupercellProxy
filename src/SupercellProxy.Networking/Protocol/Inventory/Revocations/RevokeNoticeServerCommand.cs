using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Inventory.Revocations;

/// <summary>
/// Tells the client that goods were taken back (native execute 0x1004d6430): the notice joins the avatar's revoke notices unless it repeats the
/// latest one.
/// </summary>
/// <param name="Notice">The notice; <see langword="null"/> when the server sent none.</param>
public sealed record RevokeNoticeServerCommand(RevokeNotice? Notice) : CodecServerCommand<RevokeNoticeServerCommand>, ICommandCodecProvider<RevokeNoticeServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RevokeNoticeServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Optional(RevokeNotice.Codec),
        static command => command.Notice,
        static notice => new RevokeNoticeServerCommand(notice)));
}
