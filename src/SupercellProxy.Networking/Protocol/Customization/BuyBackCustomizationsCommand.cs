using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Customization;

/// <summary>
/// <para>Buys back customizations at the renovator stand (native LogicBuyBackCustomizationsCommand).</para>
/// </summary>
public sealed record BuyBackCustomizationsCommand : CodecCommand<BuyBackCustomizationsCommand>, ICommandCodecProvider<BuyBackCustomizationsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BuyBackCustomizationsCommand"/> record. Describes one buy-back at the renovator stand.
    /// </summary>
    /// <param name="buildingGlobalId">Data id of the building being renovated; see <see cref="BuildingGlobalId"/>.</param>
    /// <param name="globalIds">Global ids of the customization parts bought back.</param>
    /// <param name="objectId">Id of the renovated farm object, or -1; see <see cref="ObjectId"/>.</param>
    /// <param name="diagnosticValues">Empty in production; otherwise one diagnostic number per part.</param>
    /// <exception cref="InvalidDataException">Diagnostic values were given but not one per part.</exception>
    public BuyBackCustomizationsCommand(int buildingGlobalId, ReadOnlyMemory<int> globalIds, int objectId, ReadOnlyMemory<int> diagnosticValues)
    {
        if (diagnosticValues.Length is not 0 && diagnosticValues.Length != globalIds.Length)
            throw new InvalidDataException(message: "The buy-back customizations command diagnostic values must be empty or match the data-reference count.");

        BuildingGlobalId = buildingGlobalId;
        GlobalIds = globalIds.ToArray();
        ObjectId = objectId;
        DiagnosticValues = diagnosticValues.ToArray();
    }

    /// <inheritdoc />
    /// <remarks>Outside production native appends one Int32 diagnostic value per customization.</remarks>
    public static CommandCodec<BuyBackCustomizationsCommand> Codec { get; } = Codecs.Command(Codecs.Create(static stream =>
    {
        int buildingGlobalId = stream.ReadVarInt();
        ReadOnlyMemory<int> globalIds = GlobalIdsCodec.Read(stream);
        int objectId = stream.ReadVarInt();
        int[] diagnosticValues = stream.CommandEnvironment is CommandEnvironment.Production ? [] : new int[globalIds.Length];

        for (int index = 0; index < diagnosticValues.Length; index++)
            diagnosticValues[index] = stream.ReadInt32();

        return new BuyBackCustomizationsCommand(buildingGlobalId, globalIds, objectId, diagnosticValues);
    },
            static (stream, command) =>
            {
                bool production = stream.CommandEnvironment is CommandEnvironment.Production;

                if (!production && command.DiagnosticValues.Length != command.GlobalIds.Length)
                    throw new InvalidDataException(message: "The buy-back customizations command requires one diagnostic value per data reference outside production.");

                stream.WriteVarInt(command.BuildingGlobalId);
                GlobalIdsCodec.Write(stream, command.GlobalIds);
                stream.WriteVarInt(command.ObjectId);

                if (production)
                    return;

                foreach (int diagnosticValue in command.DiagnosticValues.Span)
                    stream.WriteInt32(diagnosticValue);
            }),
        CommandLayout.MetadataFirst);

    /// <summary>
    /// Gets one number per bought-back part that only non-production builds append; empty in production.
    /// </summary>
    /// <value>Int32 values written after <see cref="ObjectId"/>, one per entry of <see cref="GlobalIds"/> outside production; writing a command whose count does not match throws <see cref="InvalidDataException"/>.</value>
    public ReadOnlyMemory<int> DiagnosticValues { get; }

    /// <summary>Gets data id of the building being renovated (house, truck or roadside shop). Native looks up the farm object built from it.</summary>
    /// <value>The first VarInt of the command's fields, carried through unchanged.</value>
    [JsonPropertyName("GlobalId")]
    public int BuildingGlobalId { get; }

    /// <summary>
    /// Gets the global ids of the customization parts the player buys back.
    /// </summary>
    /// <value>A VarInt-counted list of part data global ids, each a part the player used before.</value>
    [JsonPropertyName("GlobalIds")]
    public ReadOnlyMemory<int> GlobalIds { get; }

    /// <summary>Gets id of the renovated farm object, used only to refresh it on screen; -1 when unset. Native game logic never reads it.</summary>
    /// <value>The VarInt that follows <see cref="GlobalIds"/>, carried through unchanged.</value>
    public int ObjectId { get; }

    private static ICodec<ReadOnlyMemory<int>> GlobalIdsCodec => field ??= Codecs.Memory(Codecs.VarInt);
}
