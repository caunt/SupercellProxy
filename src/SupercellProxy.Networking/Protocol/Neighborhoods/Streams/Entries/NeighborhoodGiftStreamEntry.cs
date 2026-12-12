using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Streams.Entries;

/// <summary>Stream entry type 17: a neighborhood gift members can claim.</summary>
/// <param name="Header">The fields every stream entry shares.</param>
/// <param name="PerkGlobalId">"Global id of the Farm Pass perk whose gift rewards the entry hands out; the chat shows the first reward's icon and amount.".</param>
/// <param name="RemainingClaims">"How many members can still claim the gift; the entry shows 'claimed' once it reaches 0.".</param>
/// <param name="MaximumClaims">"How many members can claim the gift in total; the second number of the 'remaining/total' text.".</param>
/// <param name="ExpiresAt">"A number the server sends after the claim counts. The client never reads it; the constructor default is -1. Most likely the gift's expiry time, because claim error TID_NEIGHBORHOOD_GIFT_CLAIM_ERROR_GIFT_EXPIRED exists.".</param>
/// <param name="ClaimedAvatarIds">The avatars that claimed the gift; native writes their count as a 32-bit integer.</param>
public sealed record NeighborhoodGiftStreamEntry(StreamEntryHeader Header,
    int PerkGlobalId,
    int RemainingClaims,
    int MaximumClaims,
    int ExpiresAt,
    ReadOnlyMemory<LongId>? ClaimedAvatarIds) : NeighborhoodStreamEntry(Header), ICodecProvider<NeighborhoodGiftStreamEntry>
{
    internal const int Type = 17;

    /// <inheritdoc />
    public static new ICodec<NeighborhoodGiftStreamEntry> Codec { get; } = Codecs.Composite(StreamEntryHeader.Codec,
        static entry => entry.Header,
        Codecs.VarInt,
        static entry => entry.PerkGlobalId,
        Codecs.VarInt,
        static entry => entry.RemainingClaims,
        Codecs.VarInt,
        static entry => entry.MaximumClaims,
        Codecs.VarInt,
        static entry => entry.ExpiresAt,
        Codecs.NullableMemory(Codecs.LongId, CollectionCount.BigEndianInt32),
        static entry => entry.ClaimedAvatarIds,
        static (header, perkGlobalId, remainingClaims, maximumClaims, expiresAt, claimedAvatarIds) => new NeighborhoodGiftStreamEntry(header,
            perkGlobalId,
            remainingClaims,
            maximumClaims,
            expiresAt,
            claimedAvatarIds));

    /// <inheritdoc/>
    public override int EntryType => Type;
}
