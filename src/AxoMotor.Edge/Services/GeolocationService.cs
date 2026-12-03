using System;
using AxoMotor.Edge.Data;
using AxoMotor.Edge.Helpers;
using AxoMotor.Edge.Messaging;
using AxoMotor.Edge.Schemas.Messages;
using AxoMotor.Edge.Types;

namespace AxoMotor.Edge.Services;

public class GeolocationService(
    AxoMotorState state,
    MessageQueue messageQueue,
    ILogger<GeolocationService> logger,
    IServiceScopeFactory scopeFactory
) : BackgroundService
{
    private readonly MessageQueue _messageQueue = messageQueue;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Registering current position...");

            var position = await GetPositionAsync(stoppingToken);
            state.LastPosition = position;
            _messageQueue.Queue.Enqueue(new PositionMessage(position));

            await scopeFactory.CreateDbContext(async (context, token) =>
            {
                await context.Positions.AddAsync(position, token);
                await context.SaveChangesAsync(token);
            }, stoppingToken);

            await Task.Delay(10000, stoppingToken);
        }
    }

    private async Task<Position> GetPositionAsync(CancellationToken cancellationToken)
    {
        var random = Random.Shared;

        return new()
        {
            TripUId = state.TripUId,
            Latitude = 32 + (decimal)random.NextSingle(),
            Longitude = -116 - (decimal)random.NextSingle(),
            Speed = random.Next(0, 100) + (decimal)random.NextSingle()
        };
    }
}
