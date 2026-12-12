using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Joining;

/// <summary>One member of a neighbourhood as its member list shows them. Meanings come from captured lists.</summary>
/// <param name="AvatarId">Account of the member.</param>
/// <param name="Name">Farm name of the member.</param>
/// <param name="Role">
/// The member's neighbourhood role, 1 to 4 in the captures; it matches the role the member's own avatar carries in its
/// neighbourhood data.
/// </param>
/// <param name="ExpLevel">The member's farm level; it rises with the member's level-ups in the captures.</param>
/// <param name="ReputationLevel">The member's trading reputation level (7 to 18 in captures).</param>
/// <param name="Rank">Position of the member in the list, starting at 1.</param>
/// <param name="ReservedCount">0 in every capture; the client never reads it.</param>
/// <param name="ReservedFlag">Clear in every capture; the client never reads it.</param>
/// <param name="IsActive">Set in every capture; the client never reads it.</param>
/// <param name="IsInDerby">Whether the member takes part in the current derby; the member row shows the in-derby or not-in-derby icon from it.</param>
/// <param name="HasDerbyActivity">Whether the member has already played in the current derby; while it is set (and the derby is running) the leader's "Derby Opt-out" button is disabled.</param>
/// <param name="ReservedValue">The number after the derby flags; 0 in every capture, and the client never reads it.</param>
/// <param name="LastActiveTime">Unix time in seconds of the member's last activity, equal to LastSeenTime in every capture.</param>
/// <param name="WeeklyScore">Per-member number that changes between captures (4-byte field); the client never reads it.</param>
/// <param name="LastSeenTime">Recent Unix time in seconds; the chat member header reads it.</param>
/// <param name="JoinTime">Older Unix time in seconds, likely when the member joined.</param>
/// <param name="InvitedById">Optional id shared by two members in captures, likely the member who brought them in; the client never reads it.</param>
/// <param name="PreviousNeighborhoodId">Optional id that differs per member; the client never reads it.</param>
public sealed record NeighborhoodMemberEntry(LongId AvatarId,
    string? Name,
    int Role,
    int ExpLevel,
    int ReputationLevel,
    int Rank,
    int ReservedCount,
    bool ReservedFlag,
    bool IsActive,
    bool IsInDerby,
    bool HasDerbyActivity,
    int ReservedValue,
    int LastActiveTime,
    int WeeklyScore,
    long LastSeenTime,
    long JoinTime,
    LongId? InvitedById,
    LongId? PreviousNeighborhoodId) : ICodecProvider<NeighborhoodMemberEntry>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodMemberEntry> Codec { get; } = Codecs.Composite(Codecs.LongId,
        static entry => entry.AvatarId,
        Codecs.OptionalUtf8String,
        static entry => entry.Name,
        Codecs.VarInt,
        static entry => entry.Role,
        Codecs.VarInt,
        static entry => entry.ExpLevel,
        Codecs.VarInt,
        static entry => entry.ReputationLevel,
        Codecs.VarInt,
        static entry => entry.Rank,
        Codecs.VarInt,
        static entry => entry.ReservedCount,
        MemberFlags.Codec,
        static entry => new MemberFlags(entry.ReservedFlag, entry.IsActive, entry.IsInDerby, entry.HasDerbyActivity),
        Codecs.VarInt,
        static entry => entry.ReservedValue,
        Codecs.VarInt,
        static entry => entry.LastActiveTime,
        Codecs.BigEndianInt32,
        static entry => entry.WeeklyScore,
        Codecs.BigEndianInt64,
        static entry => entry.LastSeenTime,
        Codecs.BigEndianInt64,
        static entry => entry.JoinTime,
        Codecs.OptionalLongId,
        static entry => entry.InvitedById,
        Codecs.OptionalLongId,
        static entry => entry.PreviousNeighborhoodId,
        static (avatarId,
            name,
            role,
            expLevel,
            reputationLevel,
            rank,
            reservedCount,
            memberFlags,
            reservedValue,
            lastActiveTime,
            weeklyScore,
            lastSeenTime,
            joinTime,
            invitedById,
            previousNeighborhoodId) => new NeighborhoodMemberEntry(avatarId,
                name,
                role,
                expLevel,
                reputationLevel,
                rank,
                reservedCount,
                memberFlags.ReservedFlag,
                memberFlags.IsActive,
                memberFlags.IsInDerby,
                memberFlags.HasDerbyActivity,
                reservedValue,
                lastActiveTime,
                weeklyScore,
                lastSeenTime,
                joinTime,
                invitedById,
                previousNeighborhoodId));

    // The four member flags native reads together.
    private readonly record struct MemberFlags(bool ReservedFlag, bool IsActive, bool IsInDerby, bool HasDerbyActivity)
    {
        public static ICodec<MemberFlags> Codec { get; } = Codecs.Composite(Codecs.Boolean,
            static segment => segment.ReservedFlag,
            Codecs.Boolean,
            static segment => segment.IsActive,
            Codecs.Boolean,
            static segment => segment.IsInDerby,
            Codecs.Boolean,
            static segment => segment.HasDerbyActivity,
            static (reservedFlag, isActive, isInDerby, hasDerbyActivity) => new MemberFlags(reservedFlag,
                isActive,
                isInDerby,
                hasDerbyActivity));
    }
}
