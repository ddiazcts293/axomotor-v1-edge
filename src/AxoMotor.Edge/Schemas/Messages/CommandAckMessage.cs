using System.Text.Json;
using System.Text.Json.Serialization;

namespace AxoMotor.Edge.Schemas.Messages;

public class CommandAckMessage : IOutgoingMessage
{
    public long CommandId { get; set; }

    public bool Ok { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ErrorReason { get; set; }

    public DateTimeOffset RegisteredAt { get; } = DateTimeOffset.UtcNow;
}
