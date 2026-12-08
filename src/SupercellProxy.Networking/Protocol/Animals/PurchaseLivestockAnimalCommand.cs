using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Animals;

/// <summary>Buys a livestock animal into a habitat.</summary>
/// <param name="Mirrored">Whether the animal faces the mirrored direction.</param>
/// <param name="PositionY">The vertical position.</param>
/// <param name="HabitatGlobalId">The habitat game object id.</param>
/// <param name="AnimalDataGlobalId">Global id of the animal type in the animals table, such as the Chicken entry.</param>
/// <param name="PositionX">The horizontal position.</param>
public sealed record PurchaseLivestockAnimalCommand(bool Mirrored,
    int PositionY,
    [property: JsonPropertyName("HabitatGlobalId")] int HabitatGlobalId,
    [property: JsonPropertyName("AnimalDataGlobalId")] int AnimalDataGlobalId,
    int PositionX) : CodecCommand<PurchaseLivestockAnimalCommand>, ICommandCodecProvider<PurchaseLivestockAnimalCommand>
{
    /// <inheritdoc />
    public static CommandCodec<PurchaseLivestockAnimalCommand> Codec { get; } = Codecs.Command(Codecs.Versioned(Codecs.Composite(Codecs.Boolean,
                static command => command.Mirrored,
                Codecs.VarInt,
                static command => command.PositionY,
                Codecs.VarInt,
                static command => command.HabitatGlobalId,
                Codecs.VarInt,
                static command => command.AnimalDataGlobalId,
                Codecs.VarInt,
                static command => command.PositionX,
                static (mirrored, positionY, habitatGlobalId, animalDataGlobalId, positionX) => new PurchaseLivestockAnimalCommand(mirrored,
                    positionY,
                    habitatGlobalId,
                    animalDataGlobalId,
                    positionX)),
            new ReleaseLayout<PurchaseLivestockAnimalCommand>(Release17381.Version,
                Codecs.Composite(Codecs.VarInt,
                    static command => command.HabitatGlobalId,
                    Codecs.VarInt,
                    static command => command.AnimalDataGlobalId,
                    Codecs.VarInt,
                    static command => command.PositionX,
                    Codecs.Boolean,
                    static command => command.Mirrored,
                    Codecs.VarInt,
                    static command => command.PositionY,
                    static (habitatGlobalId, animalDataGlobalId, positionX, mirrored, positionY) => new PurchaseLivestockAnimalCommand(mirrored,
                        positionY,
                        habitatGlobalId,
                        animalDataGlobalId,
                        positionX))),
            new ReleaseLayout<PurchaseLivestockAnimalCommand>(Release17499.Version,
                Codecs.Composite(Codecs.VarInt,
                    static command => command.PositionX,
                    Codecs.Boolean,
                    static command => command.Mirrored,
                    Codecs.VarInt,
                    static command => command.HabitatGlobalId,
                    Codecs.VarInt,
                    static command => command.AnimalDataGlobalId,
                    Codecs.VarInt,
                    static command => command.PositionY,
                    static (positionX, mirrored, habitatGlobalId, animalDataGlobalId, positionY) => new PurchaseLivestockAnimalCommand(mirrored,
                        positionY,
                        habitatGlobalId,
                        animalDataGlobalId,
                        positionX)))),
        CommandLayout.MetadataFirst);
}
