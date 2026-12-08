namespace SupercellProxy.Networking.Protocol.Serialization;

/// <summary>A wire layout and the first game release that uses it, one entry of <see cref="Codecs.Versioned{TValue}(ICodec{TValue}, ReleaseLayout{TValue}[])"/>.</summary>
/// <typeparam name="TValue">The value the layout reads and writes.</typeparam>
/// <param name="Since">The first game release whose wire format is <paramref name="Codec"/>.</param>
/// <param name="Codec">The layout from <paramref name="Since"/> until a later entry takes over.</param>
public sealed record ReleaseLayout<TValue>(Version Since, ICodec<TValue> Codec);
