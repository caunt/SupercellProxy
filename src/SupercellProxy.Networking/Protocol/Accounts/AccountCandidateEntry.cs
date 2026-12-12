using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts;

/// <summary>
/// One farm in the list <see cref="AccountCandidatesMessage"/> carries. The layout is native's friend entry (see
/// <see cref="Friends.Entries.FriendEntry"/>), so the fields mean the same as there.
/// </summary>
/// <param name="AccountId">Home id of the listed farm.</param>
/// <param name="Text0">Farm name; <see langword="null"/> when the farm has none.</param>
/// <param name="Text1">Facebook id linked to the farm, if any.</param>
/// <param name="Text2">Game Center id linked to the farm, if any.</param>
/// <param name="Text3">Address of the farm's profile picture, if any.</param>
/// <param name="ExperienceLevel">The farm owner's experience level.</param>
/// <param name="SortValue">Number the follower and following lists are sorted by, largest first, the same field as in the friend list.</param>
/// <param name="RelationshipStatus">The native relationship code, the same as in FriendEntry: 2 incoming request, 3 outgoing request, 4 friend.</param>
/// <param name="BlockedAt">Server time in seconds when the farm was blocked, the same field as in the friend list.</param>
public sealed record AccountCandidateEntry([property: JsonPropertyName("AccountId")] LongId AccountId,
    string? Text0,
    string? Text1,
    string? Text2,
    string? Text3,
    int ExperienceLevel,
    int SortValue,
    int RelationshipStatus,
    int BlockedAt) : ICodecProvider<AccountCandidateEntry>
{
    /// <inheritdoc />
    public static ICodec<AccountCandidateEntry> Codec { get; } = Codecs.Composite(Codecs.LongId,
        static value => value.AccountId,
        Codecs.OptionalUtf8String,
        static value => value.Text0,
        Codecs.OptionalUtf8String,
        static value => value.Text1,
        Codecs.OptionalUtf8String,
        static value => value.Text2,
        Codecs.OptionalUtf8String,
        static value => value.Text3,
        Codecs.VarInt,
        static value => value.ExperienceLevel,
        Codecs.VarInt,
        static value => value.SortValue,
        Codecs.VarInt,
        static value => value.RelationshipStatus,
        Codecs.VarInt,
        static value => value.BlockedAt,
        static (accountId, text0, text1, text2, text3, experienceLevel, sortValue, relationshipStatus, blockedAt) => new AccountCandidateEntry(accountId,
            text0,
            text1,
            text2,
            text3,
            experienceLevel,
            sortValue,
            relationshipStatus,
            blockedAt));

    /// <summary>
    /// Returns only the type name, keeping farm names and linked social ids out of logs.
    /// </summary>
    /// <returns>Always the text <c>AccountCandidateEntry</c>, whatever the entry holds.</returns>
    public override string ToString()
    {
        return nameof(AccountCandidateEntry);
    }
}
