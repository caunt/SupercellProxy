using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.SupercellId;

/// <summary>Reports that the Supercell ID account state carried no age; when it does carry one, the client instead runs a command with an estimated birth date.</summary>
/// <param name="AgeUnavailable">Always <see langword="true"/> in native code.</param>
public sealed record ReportSupercellIdAgeUnavailableMessage(bool AgeUnavailable) : CodecMessage<ReportSupercellIdAgeUnavailableMessage>, ICodecProvider<ReportSupercellIdAgeUnavailableMessage>
{
    /// <inheritdoc />
    public static ICodec<ReportSupercellIdAgeUnavailableMessage> Codec { get; } = Codecs.Composite(Codecs.Boolean,
        static message => message.AgeUnavailable,
        static ageUnavailable => new ReportSupercellIdAgeUnavailableMessage(ageUnavailable));
}
