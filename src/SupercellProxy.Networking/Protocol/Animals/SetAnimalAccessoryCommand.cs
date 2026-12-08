using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Animals;

/// <summary>Puts an accessory on an animal and sets the theme it hides (native execute 0x1004a3dc8).</summary>
/// <param name="AnimalId">The animal game object id.</param>
/// <param name="AccessoryGlobalId">The accessory data id; 0 takes the accessory off.</param>
/// <param name="ThemeGlobalId">The theme data id whose look the animal turns off; 0 for none.</param>
public sealed record SetAnimalAccessoryCommand(int AnimalId, int AccessoryGlobalId, int ThemeGlobalId) : CodecCommand<SetAnimalAccessoryCommand>, ICommandCodecProvider<SetAnimalAccessoryCommand>
{
    /// <inheritdoc />
    public static CommandCodec<SetAnimalAccessoryCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.AnimalId,
        Codecs.VarInt,
        static command => command.AccessoryGlobalId,
        Codecs.VarInt,
        static command => command.ThemeGlobalId,
        static (animalGlobalId, accessoryGlobalId, themeGlobalId) => new SetAnimalAccessoryCommand(animalGlobalId,
            accessoryGlobalId,
            themeGlobalId)));
}
