using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Album;

/// <summary>Hides or shows a photo in the decoration event photo album (native execute 0x1004c6880).</summary>
/// <param name="Hidden"><see langword="true"/> to hide the photo; <see langword="false"/> to show it again.</param>
/// <param name="PhotoId">The album photo's id.</param>
public sealed record HideDecorationEventPhotoCommand(bool Hidden, int PhotoId) : CodecCommand<HideDecorationEventPhotoCommand>, ICommandCodecProvider<HideDecorationEventPhotoCommand>
{
    /// <inheritdoc />
    public static CommandCodec<HideDecorationEventPhotoCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Boolean,
            static command => command.Hidden,
            Codecs.VarInt,
            static command => command.PhotoId,
            static (hidden, photoId) => new HideDecorationEventPhotoCommand(hidden, photoId)),
        CommandLayout.MetadataFirst);
}
