using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Mail;

namespace SupercellProxy.Networking.Protocol.GameObjects;

public sealed partial record GameObjectSnapshot
{
    /// <summary>Gets or sets the packages the postman holds for the player.</summary>
    /// <value>One entry per package, saved as <c>deliveries</c>; <see langword="null"/> for objects other than the postman.</value>
    [JsonPropertyName("deliveries")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<PostmanDeliverySnapshot>? PostmanDeliveries { get; init; }
}
