using System;
using System.Text.Json;
using AxoMotor.Edge.Configurations;
using Microsoft.Extensions.Options;

namespace AxoMotor.Edge.Messaging;

public class MqttClientProvider
{
    public readonly IMqttClientService Internal;
    public readonly IMqttClientService Global;

    public MqttClientProvider(
        ILoggerFactory loggerFactory,
        IOptions<AxoMotorSettings> options,
        IOptions<JsonSerializerOptions> jsonSerializerOptions
    )
    {
        var logger = loggerFactory.CreateLogger<MqttClientService>();

        Internal = new MqttClientService(
            jsonSerializerOptions.Value,
            options.Value.InternalClient,
            logger
        );
        Global = new MqttClientService(
            jsonSerializerOptions.Value,
            options.Value.GlobalClient,
            logger
        );
    }
}
