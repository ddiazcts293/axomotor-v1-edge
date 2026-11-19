using AxoMotor.Edge.Data;
using AxoMotor.Edge.Helpers;
using AxoMotor.Edge.Schemas.Payloads;
using AxoMotor.Edge.Types;
using Microsoft.EntityFrameworkCore;

namespace AxoMotor.Edge.Services;

public class TripService(AxoMotorContext context, AxoMotorState state)
{
    public async Task<Trip[]> GetTripsAsync(
        CancellationToken cancellationToken = default
    ) =>
        await context.Trips.ToArrayAsync(cancellationToken);

    public async Task AddTripAsync(
        CreateTrip tripData,
        CancellationToken cancellationToken = default
    )
    {
        bool exists = await context.Trips.AnyAsync(
            x => x.TripUId == tripData.DriverId,
            cancellationToken
        );

        if (exists) throw new Exception("Trip already registered");

        var trip = new Trip()
        {
            TripUId = tripData.TripId,
            DriverUId = tripData.DriverId,
            Status = tripData.Status,
            CreatedAt = tripData.CreatedAt
        };

        await context.Trips.AddAsync(trip, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        if (trip.Status == Data.Enums.TripStatus.OnRoute)
            state.TripUId = trip.TripUId;
    }

    public async Task UpdateTripAsync(
        UpdateTrip tripData,
        CancellationToken cancellationToken = default
    )
    {
        var trip = await context.Trips
            .FirstOrDefaultAsync(x => x.TripUId == tripData.TripId, cancellationToken);

        if (trip is null) return;
        if (tripData.DriverId.HasValue) trip.DriverUId = tripData.DriverId.Value;
        if (tripData.Status.HasValue) trip.Status = tripData.Status.Value;
        if (tripData.StartedAt.HasValue) trip.StartedAt = tripData.StartedAt.Value;
        if (tripData.FinishedAt.HasValue) trip.FinishedAt = tripData.FinishedAt.Value;

        await context.SaveChangesAsync(cancellationToken);

        if (trip.Status == Data.Enums.TripStatus.OnRoute)
            state.TripUId = trip.TripUId;
        else if (trip.Status.IsCompleted())
            state.TripUId = null;
    }
}
