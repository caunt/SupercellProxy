using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Newspapers;

/// <summary>
/// One promotion printed in a newspaper edition: an id native reports when it is tapped, its layout, and its texts and images.
/// </summary>
/// <param name="Id">Id of the promotion. Native reports it when the promotion is tapped and then removes the promotion with this id.</param>
/// <param name="ColumnCount">How many newspaper columns the promotion spans: 1 for a normal block, 2 for a wide block.</param>
/// <param name="ReplaceType">How the promotion is drawn: 0 a promotion card with an icon, 1 a swappable two-column video background.</param>
/// <param name="IsSingleUse">Whether tapping the promotion reports it to the server and removes it from the newspaper.</param>
/// <param name="MobileImageAddress">Address of the promotion's picture on phones.</param>
/// <param name="ImageAddress">Address of the promotion's picture.</param>
/// <param name="LinkAddress">Address a tap on the promotion opens.</param>
/// <param name="PreTapText">Text shown before the promotion is tapped.</param>
/// <param name="PostTapText">Text shown after the promotion is tapped.</param>
public sealed record NewspaperPromotion(int Id,
    int ColumnCount,
    int ReplaceType,
    bool IsSingleUse,
    string? MobileImageAddress,
    string? ImageAddress,
    string? LinkAddress,
    string? PreTapText,
    string? PostTapText) : ICodecProvider<NewspaperPromotion>
{
    /// <inheritdoc />
    public static ICodec<NewspaperPromotion> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.Id,
        Codecs.VarInt,
        static value => value.ColumnCount,
        Codecs.VarInt,
        static value => value.ReplaceType,
        Codecs.Boolean,
        static value => value.IsSingleUse,
        Codecs.OptionalUtf8String,
        static value => value.MobileImageAddress,
        Codecs.OptionalUtf8String,
        static value => value.ImageAddress,
        Codecs.OptionalUtf8String,
        static value => value.LinkAddress,
        Codecs.OptionalUtf8String,
        static value => value.PreTapText,
        Codecs.OptionalUtf8String,
        static value => value.PostTapText,
        static (id, columnCount, replaceType, flag, mobileImageAddress, imageAddress, linkAddress, preTapText, postTapText) => new NewspaperPromotion(id,
            columnCount,
            replaceType,
            flag,
            mobileImageAddress,
            imageAddress,
            linkAddress,
            preTapText,
            postTapText));
}
