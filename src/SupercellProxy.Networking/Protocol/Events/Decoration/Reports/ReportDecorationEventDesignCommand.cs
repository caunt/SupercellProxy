using System.Globalization;

using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Reports;

/// <summary>
/// Reports a decoration event design and its author (native execute 0x1004c7544 in release 1.74.99): the author joins the reported list and
/// leaves the vote pair; the report itself goes to the server.
/// </summary>
/// <param name="DesignId">The reported design, which the report popup keeps as one 8-byte id.</param>
/// <param name="ReportContext">A key the report popup sends with the report; native never reads it.</param>
/// <param name="ReportedAvatarId">The design's author; <see langword="null"/> when the popup has none.</param>
/// <param name="Image">A JPEG of the design when game_config DecoEventReportingSendsImage is set; <see langword="null"/> otherwise.</param>
public sealed record ReportDecorationEventDesignCommand(LongId DesignId, int ReportContext, LongId? ReportedAvatarId, ReadOnlyMemory<byte>? Image)
    : CodecCommand<ReportDecorationEventDesignCommand>, ICommandCodecProvider<ReportDecorationEventDesignCommand>
{
    /// <inheritdoc />
    /// <remarks>
    /// Release 1.74.99 (decode 0x1004c766c) writes the id, the popup key, the optional author and the image with its own length. Older
    /// releases keep the layout this record had before: the id, the image length, the optional author and the image bytes.
    /// </remarks>
    public static CommandCodec<ReportDecorationEventDesignCommand> Codec { get; } = Codecs.Command(Codecs.Versioned(Codecs.Create(static stream =>
    {
        LongId designId = stream.ReadLongId();
        int imageLength = stream.ReadInt32();
        LongId? reportedAvatarId = stream.ReadOptionalLongId();

        return imageLength < 0 || imageLength > stream.Length - stream.Position
            ? throw new InvalidDataException(string.Create(CultureInfo.InvariantCulture,
                handler: $"Invalid decoration design report image length: {imageLength}."))
            : new ReportDecorationEventDesignCommand(designId,
                ReportContext: 0,
                reportedAvatarId,
                stream.ReadBytes(imageLength));
    },
                static (stream, command) =>
                {
                    ReadOnlySpan<byte> image = command.Image is { } bytes ? bytes.Span : [];

                    // The length goes out before the optional author, and the bytes after it.
                    stream.WriteLongId(command.DesignId);
                    stream.WriteInt32(image.Length);
                    stream.WriteOptionalLongId(command.ReportedAvatarId);
                    stream.Write(image);
                }),
            new ReleaseLayout<ReportDecorationEventDesignCommand>(Release17499.Version,
                Codecs.Composite(Codecs.LongId,
                    static command => command.DesignId,
                    Codecs.BigEndianInt32,
                    static command => command.ReportContext,
                    Codecs.OptionalLongId,
                    static command => command.ReportedAvatarId,
                    Codecs.OptionalByteArray,
                    static command => command.Image,
                    static (designId, reportContext, reportedAvatarId, image) => new ReportDecorationEventDesignCommand(designId,
                        reportContext,
                        reportedAvatarId,
                        image)))),
        CommandLayout.MetadataFirst);
}
