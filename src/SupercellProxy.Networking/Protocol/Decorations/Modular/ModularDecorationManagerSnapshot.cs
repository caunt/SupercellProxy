using System.Collections.Immutable;

namespace SupercellProxy.Networking.Protocol.Decorations.Modular;

/// <summary>The avatar's list of modular decorations, saved as <c>ModularDecoManager</c>.</summary>
public sealed record ModularDecorationManagerSnapshot
{
    /// <summary>Gets or sets the avatar's modular decorations.</summary>
    /// <value>One entry per modular decoration, at the index its <c>MDID</c> names; empty for an avatar that owns none.</value>
    public ImmutableArray<ModularDecorationEntrySnapshot> Decos { get; init; } = [];
}
