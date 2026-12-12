using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Membership;

/// <summary>The neighbourhood members who are online now, with their names; native shows the count in the chat and the names in the online tooltip.</summary>
/// <param name="MemberIds">Accounts of the online members, matching <paramref name="MemberNames"/> by position.</param>
/// <param name="MemberNames">Names of the online members.</param>
/// <param name="OnlineCount">How many members are online now; native shows it as the counter in the neighbourhood chat.</param>
public sealed record NeighborhoodOnlineMembersMessage(ReadOnlyMemory<LongId> MemberIds, ReadOnlyMemory<string?> MemberNames, int OnlineCount) : CodecMessage<NeighborhoodOnlineMembersMessage>, ICodecProvider<NeighborhoodOnlineMembersMessage>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodOnlineMembersMessage> Codec { get; } = Codecs.Composite(Codecs.Memory(Codecs.LongId),
        static message => message.MemberIds,
        Codecs.Memory(Codecs.OptionalUtf8String),
        static message => message.MemberNames,
        Codecs.VarInt,
        static message => message.OnlineCount,
        static (memberIds, memberNames, @value) => new NeighborhoodOnlineMembersMessage(memberIds, memberNames, value));
}
