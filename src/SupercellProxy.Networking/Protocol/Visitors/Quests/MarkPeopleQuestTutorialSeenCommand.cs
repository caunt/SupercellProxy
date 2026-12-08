using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Quests;

/// <summary>Marks a people quest archetype's tutorial as shown (native execute 0x1004d6158).</summary>
/// <param name="ArchetypeIndex">The people quest archetype row index, or -1 for the general tutorial.</param>
public sealed record MarkPeopleQuestTutorialSeenCommand(int ArchetypeIndex) : CodecCommand<MarkPeopleQuestTutorialSeenCommand>, ICommandCodecProvider<MarkPeopleQuestTutorialSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkPeopleQuestTutorialSeenCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.ArchetypeIndex,
            static archetypeIndex => new MarkPeopleQuestTutorialSeenCommand(archetypeIndex)),
        CommandLayout.MetadataFirst);
}
