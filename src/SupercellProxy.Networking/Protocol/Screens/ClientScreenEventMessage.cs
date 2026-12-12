using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Screens;

/// <summary>Reports that the client opened or closed a screen element, such as a visited farm's roadside shop.</summary>
/// <param name="Origin">Where the event came from, such as <c>Other_Farm</c>, or an empty string when there is no origin; always the first field, as a length-prefixed UTF-8 string.</param>
/// <param name="Action">What happened to the element, <c>open</c> or <c>close</c>; the second field from release 1.73.81 on and the last one before it.</param>
/// <param name="Screen">The screen the element belongs to, such as <c>Other_Farm</c> while visiting another farm.</param>
/// <param name="Detail">A number whose meaning depends on the screen, such as 1 when the wheel of fortune opens with its free ad spin available, or the mystery box's kind; 0 for most screens.</param>
/// <param name="Element">The element that was opened or closed, such as <c>Farm</c> or <c>roadsideshop</c>; the last field in release 1.73.81.</param>
/// <param name="ContentId">Id of the offer, pass or event the screen shows, such as a chain offer id or a time-limited offer's data id; release 1.74.99 added it, and events without such content carry 0.</param>
/// <param name="DataGlobalIds">Global ids of the goods the screen is about, such as the missing items of the not-enough-resources popup; release 1.74.99 added it, and other events send an empty list.</param>
/// <param name="Counts">The amount for each entry of <paramref name="DataGlobalIds"/>, in the same order, such as how many of each item are still missing; release 1.74.99 added it.</param>
public sealed record ClientScreenEventMessage(string Origin,
    string Action,
    string Screen,
    int Detail,
    string Element,
    int ContentId = 0,
    ReadOnlyMemory<int> DataGlobalIds = default,
    ReadOnlyMemory<int> Counts = default)
    : CodecMessage<ClientScreenEventMessage>, ICodecProvider<ClientScreenEventMessage>
{
    /// <inheritdoc />
    /// <remarks>
    /// Release 1.72.86 sends origin, value, screen, element and action; release 1.73.81 sends origin, action, screen, value and element; release
    /// 1.74.99 sends origin, counts, value, element, content id, data ids, screen and action.
    /// </remarks>
    public static ICodec<ClientScreenEventMessage> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.Utf8String,
            static message => message.Origin,
            Codecs.VarInt,
            static message => message.Detail,
            Codecs.Utf8String,
            static message => message.Screen,
            Codecs.Utf8String,
            static message => message.Element,
            Codecs.Utf8String,
            static message => message.Action,
            static (origin, value, screen, element, action) => new ClientScreenEventMessage(origin,
                action,
                screen,
                value,
                element)),
        new ReleaseLayout<ClientScreenEventMessage>(Release17381.Version,
            Codecs.Composite(Codecs.Utf8String,
                static message => message.Origin,
                Codecs.Utf8String,
                static message => message.Action,
                Codecs.Utf8String,
                static message => message.Screen,
                Codecs.VarInt,
                static message => message.Detail,
                Codecs.Utf8String,
                static message => message.Element,
                static (origin, action, screen, value, element) => new ClientScreenEventMessage(origin,
                    action,
                    screen,
                    value,
                    element))),
        new ReleaseLayout<ClientScreenEventMessage>(Release17499.Version,
            Codecs.Composite(Codecs.Utf8String,
                static message => message.Origin,
                Codecs.Memory(Codecs.VarInt),
                static message => message.Counts,
                Codecs.VarInt,
                static message => message.Detail,
                Codecs.Utf8String,
                static message => message.Element,
                Codecs.VarInt,
                static message => message.ContentId,
                Codecs.Memory(Codecs.VarInt),
                static message => message.DataGlobalIds,
                Codecs.Utf8String,
                static message => message.Screen,
                Codecs.Utf8String,
                static message => message.Action,
                static (origin, counts, value, element, contentId, dataGlobalIds, screen, action) => new ClientScreenEventMessage(origin,
                    action,
                    screen,
                    value,
                    element,
                    contentId,
                    dataGlobalIds,
                    counts))));
}
