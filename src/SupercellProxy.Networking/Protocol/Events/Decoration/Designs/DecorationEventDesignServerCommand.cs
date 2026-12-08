using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Designs;

/// <summary>
/// The server's update of the player's own decoration-event entry (execute 0x1004d95f8): its likes, the last player who liked it and its
/// featuring group. Native always accepts it and applies it only while the voting manager is bound to the same event and variant.
/// </summary>
/// <param name="Likes">The likes the entry has received.</param>
/// <param name="EventId">The decoration event the entry belongs to.</param>
/// <param name="LastLikeSenderAvatarId">The avatar id of the last player who liked the entry; 0 or less leaves the saved one.</param>
/// <param name="VariantId">The event variant the entry belongs to.</param>
/// <param name="LastLikeSenderName">The name of the last player who liked the entry; <see langword="null"/> leaves the saved one.</param>
/// <param name="FeaturingGroup">The featuring group the entry is in, 1 to 3 when featured.</param>
public sealed record DecorationEventDesignServerCommand(int Likes, int EventId, long LastLikeSenderAvatarId, int VariantId, string? LastLikeSenderName, int FeaturingGroup) : CodecServerCommand<DecorationEventDesignServerCommand>, ICommandCodecProvider<DecorationEventDesignServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<DecorationEventDesignServerCommand> Codec { get; } = Codecs.Command(Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
                static command => command.Likes,
                Codecs.VarInt,
                static command => command.EventId,
                Codecs.VarLong,
                static command => command.LastLikeSenderAvatarId,
                Codecs.VarInt,
                static command => command.VariantId,
                Codecs.OptionalUtf8String,
                static command => command.LastLikeSenderName,
                Codecs.VarInt,
                static command => command.FeaturingGroup,
                static (likes, eventId, lastLikeSenderAvatarId, variantId, lastLikeSenderName, featuringGroup) => new DecorationEventDesignServerCommand(likes,
                    eventId,
                    lastLikeSenderAvatarId,
                    variantId,
                    lastLikeSenderName,
                    featuringGroup)),
            new ReleaseLayout<DecorationEventDesignServerCommand>(Release17499.Version,
                Codecs.Composite(Codecs.VarLong,
                    static command => command.LastLikeSenderAvatarId,
                    Codecs.VarInt,
                    static command => command.Likes,
                    Codecs.OptionalUtf8String,
                    static command => command.LastLikeSenderName,
                    Codecs.VarInt,
                    static command => command.EventId,
                    Codecs.VarInt,
                    static command => command.VariantId,
                    Codecs.VarInt,
                    static command => command.FeaturingGroup,
                    static (lastLikeSenderAvatarId, likes, lastLikeSenderName, eventId, variantId, featuringGroup) => new DecorationEventDesignServerCommand(likes,
                        eventId,
                        lastLikeSenderAvatarId,
                        variantId,
                        lastLikeSenderName,
                        featuringGroup)))),
        CommandLayout.MetadataFirst);
}
