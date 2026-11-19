using AxoMotor.Edge.Data.Enums;

namespace AxoMotor.Edge.Schemas.Payloads;

public class CreateTrip
{
    public Guid TripId { get; set; }

    public Guid DriverId { get; set; }

    public TripStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
