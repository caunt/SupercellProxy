using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Search;

/// <summary>Searches neighborhoods with advanced options.</summary>
/// <param name="FriendIds">Account ids of the player's friends, so the server can favour neighbourhoods they are in; <see langword="null"/> when not sent.</param>
/// <param name="Query">Text to look for in neighbourhood names or tags.</param>
/// <param name="CurrentNeighborhoodId">The neighbourhood the player is in now; <see langword="null"/> when in none.</param>
/// <param name="RequiredLevel">Farm level the listed neighbourhoods may ask for at most.</param>
/// <param name="FamilyFriendly">Whether to list only neighbourhoods marked as suitable for all ages.</param>
/// <param name="DerbyEnabled">Whether to list only neighbourhoods that take part in the derby.</param>
/// <param name="Language">Language index the listed neighbourhoods must use.</param>
/// <param name="LeagueId">Derby league the listed neighbourhoods must play in; <see langword="null"/> when not filtered.</param>
/// <param name="RecommendationVersion">Version of the recommendation rules the client asks for, taken from the game config.</param>
public sealed record SearchNeighborhoodAdvancedMessage(ReadOnlyMemory<LongId>? FriendIds,
    string? Query,
    LongId? CurrentNeighborhoodId,
    int RequiredLevel,
    bool FamilyFriendly,
    bool DerbyEnabled,
    int Language,
    LongId? LeagueId,
    int RecommendationVersion) : CodecMessage<SearchNeighborhoodAdvancedMessage>, ICodecProvider<SearchNeighborhoodAdvancedMessage>
{
    /// <inheritdoc />
    public static ICodec<SearchNeighborhoodAdvancedMessage> Codec { get; } = Codecs.Composite(Codecs.NullableMemory(Codecs.LongId),
        static message => message.FriendIds,
        Codecs.OptionalUtf8String,
        static message => message.Query,
        Codecs.OptionalLongId,
        static message => message.CurrentNeighborhoodId,
        Codecs.VarInt,
        static message => message.RequiredLevel,
        Codecs.Boolean,
        static message => message.FamilyFriendly,
        Codecs.Boolean,
        static message => message.DerbyEnabled,
        Codecs.BigEndianInt32,
        static message => message.Language,
        Codecs.OptionalLongId,
        static message => message.LeagueId,
        Codecs.VarInt,
        static message => message.RecommendationVersion,
        static (friendIds, query, currentNeighborhoodId, requiredLevel, familyFriendly, derbyEnabled, language, leagueId, recommendationVersion) => new SearchNeighborhoodAdvancedMessage(friendIds,
            query,
            currentNeighborhoodId,
            requiredLevel,
            familyFriendly,
            derbyEnabled,
            language,
            leagueId,
            recommendationVersion));
}
