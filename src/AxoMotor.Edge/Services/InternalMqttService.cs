using System.Text.Json;
using AxoMotor.Edge.Helpers;
using AxoMotor.Edge.Messaging;
using AxoMotor.Edge.Schemas.Messages;
using AxoMotor.Edge.Types;
using Microsoft.EntityFrameworkCore;

namespace AxoMotor.Edge.Services;

public class InternalMqttService(
    MqttClientProvider clientProvider,
    MessageQueue messageQueue,
    AxoMotorState state,
    IServiceScopeFactory scopeFactory,
    ILogger<InternalMqttService> logger
) : BackgroundService
{
    private readonly AxoMotorState _state = state;
    private readonly IMqttClientService _client = clientProvider.Internal;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _client.ConnectAsync(stoppingToken);
        await _client.SubscribeAsync<DeviceEventMessage>(
            "axomotor/v1/device/+/event",
            OnDeviceEvent,
            stoppingToken
        );
        await _client.SubscribeAsync<SensorTelemetryMessage>(
            "axomotor/v1/device/+/telemetry",
            OnDeviceTelemetry,
            stoppingToken
        );

        logger.LogInformation("Internal MQTT Service Started");

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }

        await _client.DisconnectAsync(stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Internal MQTT Service Stopped");
    }

    public async Task OnDeviceEvent(DeviceEventMessage message, string[] ids)
    {
        long deviceId = long.Parse(ids.First());
        var deviceEvent = message.ToModel();
        deviceEvent.DeviceId = deviceId;
        deviceEvent.TripUId = _state.TripUId;

        try
        {
            await scopeFactory.CreateDbContext(async (context, token) =>
            {
                deviceEvent.Position = await context.Positions
                    .OrderByDescending(x => x.PositionId)
                    .LastOrDefaultAsync(token);

                await context.Events.AddAsync(deviceEvent, token);
                await context.SaveChangesAsync(token);
            });

            messageQueue.Queue.Enqueue(new EventMessage(deviceEvent, message.AdditionalData));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during event registering");
        }
    }

    public async Task OnDeviceTelemetry(SensorTelemetryMessage message, string[] ids)
    {
        long deviceId = long.Parse(ids.First());
        var telemetry = message.ToModel();
        telemetry.DeviceId = deviceId;

        try
        {
            await scopeFactory.CreateDbContext(async (context, token) =>
            {
                await context.SensorTelemetries.AddAsync(telemetry, token);
                await context.SaveChangesAsync(token);
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during sensor telemetry registering");
        }
    }
}
