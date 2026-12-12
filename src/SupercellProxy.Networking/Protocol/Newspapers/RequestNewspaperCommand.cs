using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Newspapers;

/// <summary>
/// Serverbound command asking for a new newspaper edition; it restarts the newspaper's refresh timer, and the server answers with
/// the edition's roadside shop advertisements.
/// </summary>
/// <param name="SpendDiamonds">Whether diamonds pay for an early refresh before the timer runs out.</param>
/// <param name="CountryCode">Two-letter country code the advertisements are picked for, such as <c>US</c>.</param>
/// <param name="UsesSecondLayout">Whether the edition is sized for the newspaper table's second page layout (the PageM columns) instead of the first (PageA). The client always sends <see langword="false"/>.</param>
public sealed record RequestNewspaperCommand(bool SpendDiamonds, string CountryCode, bool UsesSecondLayout)
    : CodecCommand<RequestNewspaperCommand>, ICommandCodecProvider<RequestNewspaperCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RequestNewspaperCommand> Codec { get; } = Codecs.Command(Codecs.Versioned(Release17381.Version,
            Codecs.Composite(Codecs.Utf8String,
                static command => command.CountryCode,
                Codecs.Boolean,
                static command => command.SpendDiamonds,
                Codecs.Boolean,
                static command => command.UsesSecondLayout,
                static (countryCode, spendDiamonds, usesSecondLayout) => new RequestNewspaperCommand(spendDiamonds,
                    countryCode,
                    usesSecondLayout)),
            Codecs.Composite(Codecs.Boolean,
                static command => command.SpendDiamonds,
                Codecs.Utf8String,
                static command => command.CountryCode,
                Codecs.Boolean,
                static command => command.UsesSecondLayout,
                static (spendDiamonds, countryCode, usesSecondLayout) => new RequestNewspaperCommand(spendDiamonds,
                    countryCode,
                    usesSecondLayout))),
        CommandLayout.MetadataFirst);
}
