using System.Text;

using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Transport;

namespace SupercellProxy.Networking.Protocol.Friends.Entries;

/// <summary>Describes one farm entry carried by friend, follower, and following messages.</summary>
/// <param name="HomeId">Home id of the farm the entry describes; relationship updates match entries by this id.</param>
/// <param name="Name">The farm's display name, or <see langword="null"/> when the server sends none; text is UTF-8 and at most 900,000 bytes.</param>
/// <param name="FacebookId">The farm owner's Facebook id, or <see langword="null"/> when the account is not linked to Facebook.</param>
/// <param name="GameCenterId">The farm owner's Game Center id, or <see langword="null"/> when the account is not linked to Game Center.</param>
/// <param name="SupercellId">The owner's Supercell ID account id, or <see langword="null"/> when the account has none.</param>
/// <param name="ExperienceLevel">The farm owner's experience level.</param>
/// <param name="SortValue">Number the follower and following lists are sorted by, largest first.</param>
/// <param name="RelationshipStatus">
/// The native relationship code: 2 for an incoming friend request, 3 for an outgoing one, 4 for a friend, 6 blocked, 7 hidden, 8 removed,
/// 9 unblocked and 10 unhidden; 1 and 5 end a pending request (the requests list drops them), and 11 is treated like blocked.
/// </param>
/// <param name="RelationshipTime">Server time in seconds when the relationship last changed; for a blocked farm the blocked list counts down from it. Friends carry it too.</param>
public sealed record FriendEntry(LongId HomeId,
    string? Name,
    string? FacebookId,
    string? GameCenterId,
    string? SupercellId,
    int ExperienceLevel,
    int SortValue,
    int RelationshipStatus,
    int RelationshipTime) : ICodecProvider<FriendEntry>
{
    internal const int MinimumEncodedSize = 28;

    private const int MaximumStringByteLength = 900_000;

    /// <inheritdoc />
    public static ICodec<FriendEntry> Codec { get; } = Codecs.Composite(Codecs.LongId,
        static entry => entry.HomeId,
        TextCodec(),
        static entry => entry.Name,
        TextCodec(),
        static entry => entry.FacebookId,
        TextCodec(),
        static entry => entry.GameCenterId,
        TextCodec(),
        static entry => entry.SupercellId,
        Codecs.VarInt,
        static entry => entry.ExperienceLevel,
        Codecs.VarInt,
        static entry => entry.SortValue,
        Codecs.VarInt,
        static entry => entry.RelationshipStatus,
        Codecs.VarInt,
        static entry => entry.RelationshipTime,
        static (homeId, name, facebookId, gameCenterId, supercellId, experienceLevel, sortValue, relationshipStatus, relationshipTime) => new FriendEntry(homeId,
            name,
            facebookId,
            gameCenterId,
            supercellId,
            experienceLevel,
            sortValue,
            relationshipStatus,
            relationshipTime));

    /// <summary>Omits private farm and social-provider data from diagnostics.</summary>
    /// <returns>Always the type name <c>FriendEntry</c>, whatever the entry holds.</returns>
    public override string ToString()
    {
        return nameof(FriendEntry);
    }

    private static string? ReadText(MessageChannel stream)
    {
        int length = stream.ReadInt32();

        return length < 0
            ? null
            : length > MaximumStringByteLength
                ? throw new InvalidDataException(message: "Friend-entry text exceeds the native byte limit.")
                : Encoding.UTF8.GetString(stream.ReadBytes(length));
    }

    private static ICodec<string?> TextCodec()
    {
        return Codecs.Create(ReadText, WriteText);
    }

    private static void WriteText(ProtocolEncoder encoder, string? value)
    {
        if (value is not null && Encoding.UTF8.GetByteCount(value) > MaximumStringByteLength)
            throw new InvalidDataException(message: "Friend-entry text exceeds the native byte limit.");

        encoder.WriteOptionalString(value);
    }
}
