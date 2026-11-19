using System.Text.Json;

namespace AxoMotor.Edge.Schemas.Messages;

public class CommandMessage
{
    public long CommandId { get; set; }

    public VehicleCommand Command { get; set; }

    public JsonElement Data { get; set; }
}
