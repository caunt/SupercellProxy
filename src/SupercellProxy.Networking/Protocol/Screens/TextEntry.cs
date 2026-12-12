using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Screens;

/// <summary>One entry of the server's text list: seven texts and a number. The client stores the list on its message manager and never reads it.</summary>
/// <param name="Identifier">First text of the entry. The client stores the list and never reads it.</param>
/// <param name="Title">Second text of the entry; never read by the client.</param>
/// <param name="Body">Third text of the entry; never read by the client.</param>
/// <param name="ImageAddress">Fourth text of the entry; never read by the client.</param>
/// <param name="ButtonText">Fifth text of the entry; never read by the client.</param>
/// <param name="LinkAddress">Sixth text of the entry; never read by the client.</param>
/// <param name="Language">Seventh text of the entry; never read by the client.</param>
/// <param name="Priority">Number that ends the entry; never read by the client.</param>
public sealed record TextEntry(string? Identifier,
    string? Title,
    string? Body,
    string? ImageAddress,
    string? ButtonText,
    string? LinkAddress,
    string? Language,
    int Priority) : ICodecProvider<TextEntry>
{
    /// <inheritdoc />
    public static ICodec<TextEntry> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static value => value.Identifier,
        Codecs.OptionalUtf8String,
        static value => value.Title,
        Codecs.OptionalUtf8String,
        static value => value.Body,
        Codecs.OptionalUtf8String,
        static value => value.ImageAddress,
        Codecs.OptionalUtf8String,
        static value => value.ButtonText,
        Codecs.OptionalUtf8String,
        static value => value.LinkAddress,
        Codecs.OptionalUtf8String,
        static value => value.Language,
        Codecs.BigEndianInt32,
        static value => value.Priority,
        static (identifier, title, body, imageAddress, buttonText, linkAddress, language, @value) => new TextEntry(identifier,
            title,
            body,
            imageAddress,
            buttonText,
            linkAddress,
            language,
            value));
}
