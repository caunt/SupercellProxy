using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Events.Decoration;

/// <summary>Asks the server for the featured designs of one decoration event group; <see cref="FeaturingDesignListMessage"/> answers it.</summary>
/// <param name="EventId">The live event id of the decoration event whose designs are wanted.</param>
/// <param name="EventVariantId">Which variant of that event the player takes part in, as the voting manager reports it.</param>
/// <param name="FeaturingGroup">The featured-design group asked for, 0 to 3.</param>
/// <param name="League">The player's decoration event league.</param>
/// <param name="DesignsPerCategory">How many designs the client shows per group: the game configuration's <c>DecoEventDesignsPerCategory</c>.</param>
public sealed record RequestFeaturingDesignsMessage(int EventId, int EventVariantId, int FeaturingGroup, int League, int DesignsPerCategory)
    : CodecMessage<RequestFeaturingDesignsMessage>, ICodecProvider<RequestFeaturingDesignsMessage>
{
    /// <inheritdoc />
    /// <remarks>
    /// Release 1.72.86 sends group, event, designs per category, variant and league; release 1.73.81 sends league, group, event, designs per
    /// category and variant; release 1.74.99 sends variant, league, event, designs per category and group.
    /// </remarks>
    public static ICodec<RequestFeaturingDesignsMessage> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
            static message => message.FeaturingGroup,
            Codecs.VarInt,
            static message => message.EventId,
            Codecs.VarInt,
            static message => message.DesignsPerCategory,
            Codecs.VarInt,
            static message => message.EventVariantId,
            Codecs.VarInt,
            static message => message.League,
            static (featuringGroup, eventId, designsPerCategory, eventVariantId, league) => new RequestFeaturingDesignsMessage(eventId,
                eventVariantId,
                featuringGroup,
                league,
                designsPerCategory)),
        new ReleaseLayout<RequestFeaturingDesignsMessage>(Release17381.Version,
            Codecs.Composite(Codecs.VarInt,
                static message => message.League,
                Codecs.VarInt,
                static message => message.FeaturingGroup,
                Codecs.VarInt,
                static message => message.EventId,
                Codecs.VarInt,
                static message => message.DesignsPerCategory,
                Codecs.VarInt,
                static message => message.EventVariantId,
                static (league, featuringGroup, eventId, designsPerCategory, eventVariantId) => new RequestFeaturingDesignsMessage(eventId,
                    eventVariantId,
                    featuringGroup,
                    league,
                    designsPerCategory))),
        new ReleaseLayout<RequestFeaturingDesignsMessage>(Release17499.Version,
            Codecs.Composite(Codecs.VarInt,
                static message => message.EventVariantId,
                Codecs.VarInt,
                static message => message.League,
                Codecs.VarInt,
                static message => message.EventId,
                Codecs.VarInt,
                static message => message.DesignsPerCategory,
                Codecs.VarInt,
                static message => message.FeaturingGroup,
                static (eventVariantId, league, eventId, designsPerCategory, featuringGroup) => new RequestFeaturingDesignsMessage(eventId,
                    eventVariantId,
                    featuringGroup,
                    league,
                    designsPerCategory))));
}
