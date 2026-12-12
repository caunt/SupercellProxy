using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.ShopEvents;

/// <summary>Reports a shop purchase request outcome without granting the purchased package again.</summary>
/// <param name="EventId">Shop event the purchase request named, as a 32-bit integer; 0 for the plain store.</param>
/// <param name="Variant">Variant of that shop event the request named, as a 32-bit integer.</param>
/// <param name="PackageGlobalId">Package table entry the request was for, as a 32-bit integer.</param>
/// <param name="FailureReason">Kind of refusal, handed to the purchase-failed callback together with the error code and text; negative values are read as 5. Ignored for an accepted purchase.</param>
/// <param name="Succeeded">Whether the server accepted the purchase; when <see langword="true"/> the wire carries no error code or text.</param>
/// <param name="ErrorCode">Server error code of a refused purchase, sent only when <paramref name="Succeeded"/> is <see langword="false"/>; 0 for a success.</param>
/// <param name="ErrorText">Server error text of a refused purchase, or <see langword="null"/> for a success; a missing text is written as an empty string.</param>
public sealed record ShopPurchaseResultServerCommand(int EventId, int Variant, int PackageGlobalId, int FailureReason, bool Succeeded, int ErrorCode, string? ErrorText) : CodecServerCommand<ShopPurchaseResultServerCommand>, ICommandCodecProvider<ShopPurchaseResultServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ShopPurchaseResultServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.BigEndianInt32,
        static command => command.EventId,
        Codecs.BigEndianInt32,
        static command => command.Variant,
        Codecs.BigEndianInt32,
        static command => command.PackageGlobalId,
        Codecs.VarInt,
        static command => command.FailureReason,
        Outcome.Codec,
        static command => new Outcome(command.Succeeded, command.ErrorCode, command.ErrorText),
        static (eventId, variant, packageGlobalId, index, outcome) => new ShopPurchaseResultServerCommand(eventId,
            variant,
            packageGlobalId,
            index,
            outcome.Succeeded,
            outcome.ErrorCode,
            outcome.ErrorText)));

    // Native reads the error code and text only for a failed purchase.
    private readonly record struct Outcome(bool Succeeded, int ErrorCode, string? ErrorText)
    {
        public static ICodec<Outcome> Codec { get; } = Codecs.Dispatch(Codecs.Boolean,
            static outcome => outcome.Succeeded,
            cases:
            [
                new KeyValuePair<bool, ICodec<Outcome>>(key: true,
                    Codecs.Unit(static () => new Outcome(Succeeded: true, ErrorCode: 0, ErrorText: null))),
                new KeyValuePair<bool, ICodec<Outcome>>(key: false,
                    Codecs.Composite(Codecs.BigEndianInt32,
                        static outcome => outcome.ErrorCode,
                        Codecs.Utf8String,
                        static outcome => outcome.ErrorText ?? string.Empty,
                        static (errorCode, errorText) => new Outcome(Succeeded: false, errorCode, errorText))),
            ]);
    }
}
