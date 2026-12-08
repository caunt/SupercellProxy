using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Quests;

/// <summary>Delivers goods to an accepted friend quest (native execute 0x1004d59ec).</summary>
/// <param name="ItemGlobalId">The delivered goods' global id.</param>
/// <param name="Amount">How many of the goods are delivered.</param>
/// <param name="VisitorGlobalId">The friend's people data id.</param>
public sealed record DeliverVisitorQuestGoodsCommand(int ItemGlobalId, int Amount, int VisitorGlobalId) : CodecCommand<DeliverVisitorQuestGoodsCommand>, ICommandCodecProvider<DeliverVisitorQuestGoodsCommand>
{
    /// <inheritdoc />
    public static CommandCodec<DeliverVisitorQuestGoodsCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.ItemGlobalId,
            Codecs.VarInt,
            static command => command.Amount,
            Codecs.VarInt,
            static command => command.VisitorGlobalId,
            static (itemGlobalId, amount, visitorGlobalId) => new DeliverVisitorQuestGoodsCommand(itemGlobalId,
                amount,
                visitorGlobalId)),
        CommandLayout.MetadataFirst);
}
