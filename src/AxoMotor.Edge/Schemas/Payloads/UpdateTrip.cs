using System;
using AxoMotor.Edge.Data.Enums;

namespace AxoMotor.Edge.Schemas.Payloads;

public class UpdateTrip
{
    public Guid TripId { get; set; }

    public Guid? DriverId { get; set; }

    public TripStatus? Status { get; set; }

    public DateTimeOffset? StartedAt { get; set; }

    public DateTimeOffset? FinishedAt { get; set; }
}
