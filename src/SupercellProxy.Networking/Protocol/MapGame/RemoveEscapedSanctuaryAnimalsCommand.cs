using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.MapGame.Tasks;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame;

/// <summary>
/// Command 321: removes escaped sanctuary animal tasks at the player's own Valley car. Each task must be on the car's node, owned by the
/// player and completed.
/// </summary>
public sealed record RemoveEscapedSanctuaryAnimalsCommand : CodecCommand<RemoveEscapedSanctuaryAnimalsCommand>, ICommandCodecProvider<RemoveEscapedSanctuaryAnimalsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RemoveEscapedSanctuaryAnimalsCommand"/> record. Creates the command from its decoded fields.</summary>
    /// <param name="pawn">The car the command is about; <see langword="null"/> when not sent.</param>
    /// <param name="taskList">Valley tasks sent with the car; <see langword="null"/> when not sent.</param>
    public RemoveEscapedSanctuaryAnimalsCommand(MapGamePawn? pawn, MapGameTaskList? taskList)
    {
        Pawn = pawn;
        TaskList = taskList;
    }

    /// <inheritdoc />
    public static CommandCodec<RemoveEscapedSanctuaryAnimalsCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Optional(MapGamePawn.Codec),
            static command => command.Pawn,
            Codecs.Optional(MapGameTaskList.Codec),
            static command => command.TaskList,
            static (pawn, taskList) => new RemoveEscapedSanctuaryAnimalsCommand(pawn, taskList)),
        CommandLayout.MetadataFirst);

    /// <summary>Gets the player's own Valley car.</summary>
    /// <value>The full car record, the first optional field after the command metadata; kept as received because the command's purpose is not identified.</value>
    public MapGamePawn? Pawn { get; }

    /// <summary>Gets the escaped sanctuary animal tasks to remove. Each must be on the car's node, owned by the player and completed.</summary>
    /// <value>The task collection that follows <see cref="Pawn"/> on the wire, kept as received for re-encoding.</value>
    public MapGameTaskList? TaskList { get; }
}
