using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.FarmLayouts;

/// <summary>The farm as an unfinished layout edit left it, kept so the edit can be recovered after the game stopped mid-edit.</summary>
public sealed record RecoveredLayoutSnapshot
{
    /// <summary>Gets or sets the farm's objects as the edit left them.</summary>
    /// <value>The layout document saved as <c>Layout</c>, kept as its raw JSON; <see langword="null"/> when the save omits it.</value>
    public EncodedDocumentValue? Layout { get; init; }

    /// <summary>Gets or sets the layout slot the unfinished edit belonged to.</summary>
    /// <value>A slot index from 0 to 4, saved as <c>LayoutIndex</c>.</value>
    public int LayoutIndex { get; init; } = -1;
}
