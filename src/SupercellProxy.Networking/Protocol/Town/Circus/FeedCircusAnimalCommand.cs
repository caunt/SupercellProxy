using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Town.Circus;

/// <summary>Feeds a circus animal one item from its feed list, raising its hunger points by one (native execute 0x1004919b8); it grants nothing.</summary>
/// <param name="CircusAnimalGlobalId">Gets the circus animal game object id.</param>
/// <param name="ItemGlobalId">Gets the given item data id.</param>
public sealed record FeedCircusAnimalCommand(int CircusAnimalGlobalId, int ItemGlobalId) : CodecCommand<FeedCircusAnimalCommand>, ICommandCodecProvider<FeedCircusAnimalCommand>
{
    /// <inheritdoc />
    public static CommandCodec<FeedCircusAnimalCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.CircusAnimalGlobalId,
        Codecs.VarInt,
        static command => command.ItemGlobalId,
        static (circusAnimalGlobalId, itemGlobalId) => new FeedCircusAnimalCommand(circusAnimalGlobalId, itemGlobalId)));
}
