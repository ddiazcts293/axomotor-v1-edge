using AxoMotor.Edge.Data;

namespace AxoMotor.Edge.Schemas.Messages;

public class SensorTelemetryMessage : IDeviceMessage<SensorTelemetry>
{
    public decimal AccelX { get; set; }

    public decimal AccelY { get; set; }

    public decimal AccelZ { get; set; }

    public decimal AccelTotal { get; set; }

    public decimal AccelLong { get; set; }

    public decimal AccelLat { get; set; }

    public decimal YawRate { get; set; }

    public decimal Jerk { get; set; }

    public SensorTelemetry ToModel() => new()
    {
        AccelX = AccelX,
        AccelY = AccelY,
        AccelZ = AccelZ,
        AccelTotal = AccelTotal,
        AccelLong = AccelLong,
        AccelLat = AccelLat,
        YawRate = YawRate,
        Jerk = Jerk,
        RegisteredAt = DateTimeOffset.UtcNow
    };
}
