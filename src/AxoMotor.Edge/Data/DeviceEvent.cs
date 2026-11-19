using AxoMotor.Edge.Data.Enums;

namespace AxoMotor.Edge.Data;

public class DeviceEvent
{
    public long EventId { get; set; }

    public long DeviceId { get; set; }

    public Guid? TripUId { get; set; }

    public long? PositionId { get; set; }

    public EventCode Code { get; set; }

    public string? AdditionalData { get; set; }

    public bool WasCopied { get; set; }

    public DateTimeOffset RegisteredAt { get; set; }

    public Device Device { get; set; } = null!;

    public Trip? Trip { get; set; }

    public Position? Position { get; set; }
}
