using System.Collections.Immutable;

namespace SupercellProxy.Networking.Protocol.Inventory.Helpers;

/// <summary>The goods one hired helper keeps apart from the farm's barn and silo.</summary>
public sealed record HelperInventorySnapshot
{
    /// <summary>Gets or sets the goods the helper holds.</summary>
    /// <value>One entry per good, saved as <c>HelperGoodList</c>; empty when the helper holds nothing.</value>
    public ImmutableArray<HelperGoodSnapshot> HelperGoodList { get; init; } = [];
}
