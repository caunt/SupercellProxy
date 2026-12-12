using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Homes;

/// <summary>
/// Serverbound request to visit another player's farm; the server answers with the farm's data or a home-load failure.
/// </summary>
public sealed record VisitHomeTargetMessage : CodecMessage<VisitHomeTargetMessage>, ICodecProvider<VisitHomeTargetMessage>
{
    /// <inheritdoc />
    public static ICodec<VisitHomeTargetMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.LanguageIndex,
        Codecs.LongId,
        static message => message.Target,
        static (languageIndex, target) => new VisitHomeTargetMessage
        {
            LanguageIndex = languageIndex,
            Target = target
        });

    /// <summary>Gets or sets the index of the language the client's text is shown in. Greg's farm and town requests carry the same field.</summary>
    /// <value>A variable-length integer at wire position 0; it has no default, so every message must set it.</value>
    public required int LanguageIndex { get; init; }

    /// <summary>
    /// Gets or sets the home id of the farm to visit.
    /// </summary>
    /// <value>The visited player's home id, sent after <see cref="LanguageIndex"/> as a high and low 32-bit pair.</value>
    public required LongId Target { get; init; }
}
