using System.Collections.Concurrent;
using System.Text.Json;
using AxoMotor.Edge.Helpers;
using AxoMotor.Edge.Messaging;
using AxoMotor.Edge.Schemas.Messages;
using AxoMotor.Edge.Schemas.Payloads;
using AxoMotor.Edge.Types;
using Microsoft.Extensions.Options;

namespace AxoMotor.Edge.Services;

public class GlobalMqttService(
    MqttClientProvider clientProvider,
    AxoMotorState state,
    MessageQueue messageQueue,
    IServiceScopeFactory scopeFactory,
    IOptions<JsonSerializerOptions> jsonOptions,
    ILogger<GlobalMqttService> logger
) : BackgroundService
{
    private readonly IMqttClientService _client = clientProvider.Global;
    private readonly JsonSerializerOptions _jsonOptions = jsonOptions.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        string baseTopic = $"axomotor/v1/vehicles/{state.VehicleUId}";

        await _client.ConnectAsync(stoppingToken);
        await _client.SubscribeAsync<CommandMessage>(
            $"{baseTopic}/command",
            OnCommandReceived,
            stoppingToken
        );

        while (!stoppingToken.IsCancellationRequested)
        {
            if (messageQueue.Queue.TryDequeue(out var message))
            {
                if (message is PositionMessage position)
                {
                    logger.LogInformation("Update position");

                    await _client.PublishAsync(
                        $"{baseTopic}/position",
                        position,
                        stoppingToken
                    );
                }
                else if (message is EventMessage @event)
                {
                    logger.LogInformation("Send event");

                    await _client.PublishAsync(
                        $"{baseTopic}/event",
                        @event,
                        stoppingToken
                    );
                }
                else if (message is CommandAckMessage ack)
                {
                    await _client.PublishAsync(
                        $"{baseTopic}/ack",
                        ack,
                        stoppingToken
                    );
                }
            }

            await Task.Delay(100, stoppingToken);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Global MQTT Service stopped");
    }

    private async Task OnCommandReceived(CommandMessage message, string[] ids)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var response = new CommandAckMessage
        {
            CommandId = message.CommandId,
        };

        try
        {
            if (message.Command == VehicleCommand.CreateTrip)
            {
                var service = scope.ServiceProvider.GetRequiredService<TripService>();
                var data = message.Data.Deserialize<CreateTrip>(_jsonOptions);
                await service.AddTripAsync(data.ThrowIfNull());
            }
            else if (message.Command == VehicleCommand.UpdateTrip)
            {
                var service = scope.ServiceProvider.GetRequiredService<TripService>();
                var data = message.Data.Deserialize<UpdateTrip>(_jsonOptions);
                await service.UpdateTripAsync(data.ThrowIfNull());
            }
            else if (message.Command == VehicleCommand.CreateDevice)
            {
                var service = scope.ServiceProvider.GetRequiredService<DeviceService>();
                var device = message.Data.Deserialize<CreateDevice>(_jsonOptions);
                await service.AddDeviceAsync(device.ThrowIfNull());
            }
            else if (message.Command == VehicleCommand.UpdateDevice)
            {
                var service = scope.ServiceProvider.GetRequiredService<DeviceService>();
                var device = message.Data.Deserialize<UpdateDevice>(_jsonOptions);
                await service.UpdateDeviceAsync(device.ThrowIfNull());
            }

            response.Ok = true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to process incoming command");
            response.ErrorReason = ex.Message;
        }

        messageQueue.Queue.Enqueue(response);
    }
}
