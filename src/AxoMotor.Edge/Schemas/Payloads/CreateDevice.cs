using AxoMotor.Edge.Data.Enums;

namespace AxoMotor.Edge.Schemas.Payloads;

public class CreateDevice
{
    public required string SerialNumber { get; set; }

    public required string Tag { get; set; }

    public DeviceType Type { get; set; }

    public DateTimeOffset RegisteredAt { get; set; }
}
