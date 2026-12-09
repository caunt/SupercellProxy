using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Tasks;

/// <summary>A Valley node and the tasks on it, as carried by command 321.</summary>
public sealed record MapGameTaskList : ICodecProvider<MapGameTaskList>
{
    /// <summary>Initializes a new instance of the <see cref="MapGameTaskList"/> record. Creates a list from its decoded fields.</summary>
    /// <param name="nodeId">The map node the tasks are on.</param>
    /// <param name="tasks">Tasks in the list.</param>
    public MapGameTaskList(int nodeId, ReadOnlyMemory<MapGameTask> tasks)
    {
        NodeId = nodeId;
        Tasks = tasks.ToArray();
    }

    /// <inheritdoc />
    public static ICodec<MapGameTaskList> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static list => list.NodeId,
        Codecs.Memory(MapGameTask.Codec),
        static list => list.Tasks,
        static (nodeId, tasks) => new MapGameTaskList(nodeId, tasks));

    /// <summary>Gets the map node the tasks are on.</summary>
    /// <value>The node id at wire position 0; native checks it is the player's pawn's current node.</value>
    public int NodeId { get; }

    /// <summary>Gets the tasks in the list.</summary>
    /// <value>The tasks in wire order, read after <see cref="NodeId"/>; empty when the list carries none.</value>
    public ReadOnlyMemory<MapGameTask> Tasks { get; }
}
