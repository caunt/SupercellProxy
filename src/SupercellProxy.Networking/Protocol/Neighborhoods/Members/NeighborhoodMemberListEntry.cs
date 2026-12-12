using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Members;

/// <summary>One member list kept for the player, with its owner and members; what kind of list it is is not identified.</summary>
/// <param name="Id">Id of the list; it equals the owner's account id in the captures.</param>
/// <param name="ListTypeId">Id of the kind of list: 400001 (no members) or 2200002 (one member) in captures.</param>
/// <param name="CompletedCount">3 with 2200002 and 0 with 400001 in captures.</param>
/// <param name="RequiredCount">3 with 2200002 and 1 with 400001 in captures.</param>
/// <param name="CreatedTime">Unix time in seconds when the list was made.</param>
/// <param name="IsClosed">Clear in every capture.</param>
/// <param name="Name">Text identifier of the list, a GUID in the captures.</param>
/// <param name="Members">The members, or <see langword="null"/> when native writes a negative count.</param>
/// <param name="OwnerId">Account that owns the list.</param>
public sealed record NeighborhoodMemberListEntry(LongId Id,
    int ListTypeId,
    int CompletedCount,
    int RequiredCount,
    int CreatedTime,
    bool IsClosed,
    string? Name,
    ReadOnlyMemory<NeighborhoodMemberSummary>? Members,
    LongId? OwnerId) : ICodecProvider<NeighborhoodMemberListEntry>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodMemberListEntry> Codec { get; } = Codecs.Composite(Codecs.LongId,
        static entry => entry.Id,
        Codecs.VarInt,
        static entry => entry.ListTypeId,
        Codecs.VarInt,
        static entry => entry.CompletedCount,
        Codecs.VarInt,
        static entry => entry.RequiredCount,
        Codecs.VarInt,
        static entry => entry.CreatedTime,
        Codecs.Boolean,
        static entry => entry.IsClosed,
        Codecs.OptionalUtf8String,
        static entry => entry.Name,
        Codecs.NullableMemory(NeighborhoodMemberSummary.Codec),
        static entry => entry.Members,
        Codecs.OptionalLongId,
        static entry => entry.OwnerId,
        static (id, listTypeId, completedCount, requiredCount, createdTime, flag, name, members, ownerId) => new NeighborhoodMemberListEntry(id,
            listTypeId,
            completedCount,
            requiredCount,
            createdTime,
            flag,
            name,
            members,
            ownerId));
}
