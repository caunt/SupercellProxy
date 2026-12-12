using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Joining;

/// <summary>A neighbourhood with its profile and member list, as sent when the player opens or joins it.</summary>
/// <param name="Text">Free text of the neighbourhood, such as its motto.</param>
/// <param name="Header">Profile of the neighbourhood.</param>
/// <param name="Members">The neighbourhood's members; <see langword="null"/> when not sent.</param>
/// <param name="ReservedValues">Number list that is absent in every capture; the client never reads it.</param>
/// <param name="CanChangeFamilyFriendly">Whether the edit screen lets the leader switch the family-friendly marker on or off.</param>
public sealed record NeighborhoodFullEntry(string? Text,
    NeighborhoodHeaderEntry Header,
    ReadOnlyMemory<NeighborhoodMemberEntry>? Members,
    ReadOnlyMemory<int>? ReservedValues,
    bool CanChangeFamilyFriendly) : ICodecProvider<NeighborhoodFullEntry>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodFullEntry> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static entry => entry.Text,
        NeighborhoodHeaderEntry.Codec,
        static entry => entry.Header,
        Codecs.NullableMemory(NeighborhoodMemberEntry.Codec),
        static entry => entry.Members,
        Codecs.NullableMemory(Codecs.VarInt),
        static entry => entry.ReservedValues,
        Codecs.Boolean,
        static entry => entry.CanChangeFamilyFriendly,
        static (text, header, members, reservedValues, canChangeFamilyFriendly) => new NeighborhoodFullEntry(text,
            header,
            members,
            reservedValues,
            canChangeFamilyFriendly));
}
