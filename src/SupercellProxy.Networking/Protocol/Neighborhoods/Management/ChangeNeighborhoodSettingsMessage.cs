using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Management;

/// <summary>Changes the settings of the avatar's neighborhood.</summary>
/// <param name="EmblemBackground">Emblem background: a neighbourhood badge global id with the colour in the high byte.</param>
/// <param name="EmblemPattern">Emblem pattern: a neighbourhood badge global id with the colour in the high byte.</param>
/// <param name="EmblemSymbol">Emblem symbol: a neighbourhood badge global id with the colour in the high byte.</param>
/// <param name="JoinType">Who may join: anyone, or only by request.</param>
/// <param name="RequiredLevel">Lowest farm level a player needs to join.</param>
/// <param name="FamilyFriendly">Whether the neighbourhood is marked as suitable for all ages.</param>
/// <param name="DerbyEnabled">Whether the neighbourhood takes part in the derby.</param>
/// <param name="Motto">Short motto shown with the neighbourhood.</param>
/// <param name="Description">Longer text describing the neighbourhood.</param>
/// <param name="Language">Language the neighbourhood uses.</param>
/// <param name="TagMask">Play-style tags as a bit mask: bit n is set when the tag in row n of the neighbourhood tag table is chosen. Sent as two 32-bit words, high word first.</param>
public sealed record ChangeNeighborhoodSettingsMessage(int EmblemBackground,
    int EmblemPattern,
    int EmblemSymbol,
    int JoinType,
    int RequiredLevel,
    bool FamilyFriendly,
    bool DerbyEnabled,
    string? Motto,
    string? Description,
    string? Language,
    ulong TagMask) : CodecMessage<ChangeNeighborhoodSettingsMessage>, ICodecProvider<ChangeNeighborhoodSettingsMessage>
{
    /// <inheritdoc />
    public static ICodec<ChangeNeighborhoodSettingsMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.EmblemBackground,
        Codecs.VarInt,
        static message => message.EmblemPattern,
        Codecs.VarInt,
        static message => message.EmblemSymbol,
        Codecs.VarInt,
        static message => message.JoinType,
        Codecs.VarInt,
        static message => message.RequiredLevel,
        Codecs.Boolean,
        static message => message.FamilyFriendly,
        Codecs.Boolean,
        static message => message.DerbyEnabled,
        Codecs.OptionalUtf8String,
        static message => message.Motto,
        Codecs.OptionalUtf8String,
        static message => message.Description,
        Codecs.OptionalUtf8String,
        static message => message.Language,
        Codecs.BigEndianUInt64,
        static message => message.TagMask,
        static (emblemBackground,
            emblemPattern,
            emblemSymbol,
            joinType,
            requiredLevel,
            familyFriendly,
            derbyEnabled,
            motto,
            description,
            language,
            tagMask) => new ChangeNeighborhoodSettingsMessage(emblemBackground,
                emblemPattern,
                emblemSymbol,
                joinType,
                requiredLevel,
                familyFriendly,
                derbyEnabled,
                motto,
                description,
                language,
                tagMask));
}
