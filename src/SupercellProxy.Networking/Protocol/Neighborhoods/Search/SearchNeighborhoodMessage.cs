using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Search;

/// <summary>Serverbound search for neighbourhoods by name and size.</summary>
/// <param name="Query">Text to look for in neighbourhood names or tags.</param>
/// <param name="MinimumMembers">Fewest members a listed neighbourhood may have.</param>
/// <param name="MaximumMembers">Most members a listed neighbourhood may have.</param>
/// <param name="RequiredLevel">Farm level the listed neighbourhoods may ask for at most.</param>
/// <param name="TagMask">Play-style tags to search for as a bit mask (bit n is tag n of the neighbourhood tag table); <see langword="null"/> when no tag is picked.</param>
/// <param name="JoinableOnly">Whether to list only neighbourhoods the player can join.</param>
public sealed record SearchNeighborhoodMessage(string? Query, int MinimumMembers, int MaximumMembers, int RequiredLevel, ulong? TagMask, bool JoinableOnly) : CodecMessage<SearchNeighborhoodMessage>, ICodecProvider<SearchNeighborhoodMessage>
{
    /// <inheritdoc />
    public static ICodec<SearchNeighborhoodMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static message => message.Query,
        Codecs.BigEndianInt32,
        static message => message.MinimumMembers,
        Codecs.BigEndianInt32,
        static message => message.MaximumMembers,
        Codecs.BigEndianInt32,
        static message => message.RequiredLevel,
        Codecs.OptionalValue(Codecs.BigEndianUInt64),
        static message => message.TagMask,
        Codecs.Boolean,
        static message => message.JoinableOnly,
        static (query, minimumMembers, maximumMembers, requiredLevel, tagMask, joinableOnly) => new SearchNeighborhoodMessage(query,
            minimumMembers,
            maximumMembers,
            requiredLevel,
            tagMask,
            joinableOnly));
}
