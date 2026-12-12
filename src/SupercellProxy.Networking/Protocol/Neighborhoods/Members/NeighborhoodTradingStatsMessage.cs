using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Members;

/// <summary>The neighbourhood's trading stats: one line per member with their trading title and goods asked for and donated.</summary>
public sealed record NeighborhoodTradingStatsMessage : CodecMessage<NeighborhoodTradingStatsMessage>, ICodecProvider<NeighborhoodTradingStatsMessage>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodTradingStatsMessage> Codec { get; } = Codecs.Complete(Codecs.Composite(Codecs.NullableArray(NeighborhoodMemberSummary.Codec,
                CollectionCount.AtMost(maximum: 1000).WithStrictAbsence()),
            static message => message.Members,
            Codecs.VarInt,
            static message => message.SecondsUntilStatsUpdate,
            static (members, secondsUntilStatsUpdate) => new NeighborhoodTradingStatsMessage
            {
                Members = members,
                SecondsUntilStatsUpdate = secondsUntilStatsUpdate,
            }),
        trailingDataMessage: "The neighborhood member list has trailing data.");

    /// <summary>Gets or sets the optional ordered list of members.</summary>
    /// <value>Up to 1000 members of the requested neighbourhood in the order the server sent them, or <see langword="null"/> when the server wrote the list as absent.</value>
    public ImmutableArray<NeighborhoodMemberSummary>? Members { get; init; }

    /// <summary>Gets or sets seconds until the trading stats are worked out again; native shows it as the next-update countdown.</summary>
    /// <value>The VarInt that ends the message, after the member list; any bytes after it fail the decode.</value>
    public int SecondsUntilStatsUpdate { get; init; }

    /// <summary>Omits member details from diagnostic text.</summary>
    /// <returns>Always <c>NeighborhoodTradingStatsMessage</c>, so logs never show farm names or ids.</returns>
    public override string ToString()
    {
        return nameof(NeighborhoodTradingStatsMessage);
    }
}
