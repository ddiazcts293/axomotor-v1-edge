using System.Collections.Concurrent;
using System.Text.Json;
using AxoMotor.Edge.Configurations;
using AxoMotor.Edge.Helpers;
using MQTTnet;
using MQTTnet.Protocol;

namespace AxoMotor.Edge.Messaging;

public class MqttClientService : IMqttClientService
{
    private readonly IMqttClient _client;
    private readonly MqttClientOptions _options;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly ConcurrentDictionary<string, IMessageHandler> _handlers = new();
    private readonly ILogger<MqttClientService> _logger;

    public MqttClientService(
        JsonSerializerOptions jsonSerializerOptions,
        MqttConnectionSettings settings,
        ILogger<MqttClientService> logger
    )
    {
        _options = new MqttClientOptionsBuilder()
            .WithTcpServer(settings.Host ?? "localhost", settings.Port)
            .WithClientId(settings.ClientId)
            .WithCleanSession(false)
            .WithCredentials(settings.User ?? string.Empty, settings.Password ?? string.Empty)
            .Build();

        _jsonOptions = jsonSerializerOptions;
        _logger = logger;

        var factory = new MqttClientFactory();
        _client = factory.CreateMqttClient();
        _client.ApplicationMessageReceivedAsync += OnMessageReceived;
    }

    public async Task ConnectAsync(CancellationToken token = default)
    {
        _client.DisconnectedAsync += OnDisconnectAsync;
        await _client.ConnectAsync(_options, token);
        _logger.LogInformation("Connected to MQTT broker!");
    }

    public async Task DisconnectAsync(CancellationToken token = default)
    {
        _client.DisconnectedAsync -= OnDisconnectAsync;
        await _client.DisconnectAsync(cancellationToken: token);
        _logger.LogInformation("Disconnected from MQTT broker!");
    }

    public async Task PublishAsync<T>(string topic, T obj, CancellationToken token = default)
    {
        var payload = JsonSerializer.Serialize(obj, _jsonOptions);
        var message = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(payload)
            .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.ExactlyOnce)
            .Build();

        await _client.PublishAsync(message, token);
    }

    public async Task SubscribeAsync<T>(string topic, Func<T, string[], Task> func, CancellationToken token = default)
    {
        _handlers[topic] = new MessageHandler<T>(func);

        await _client.SubscribeAsync(new MqttTopicFilterBuilder()
            .WithTopic(topic)
            .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
            .Build(), token);
    }

    private async Task OnMessageReceived(MqttApplicationMessageReceivedEventArgs e)
    {
        var topic = e.ApplicationMessage.Topic;
        var payload = e.ApplicationMessage.ConvertPayloadToString();

        foreach (var (pattern, handler) in _handlers)
        {
            if (MqttTopicFilterComparer.Compare(topic, pattern)
                == MqttTopicFilterCompareResult.IsMatch)
            {
                try
                {
                    var levelIds = AxoMotorExtensions.ExtractTopicLevels(topic, pattern);
                    var message = handler.Deserializer(payload, _jsonOptions);

                    if (message is not null)
                        await handler.Invoke(message, levelIds);
                    else
                        _logger.LogWarning("Message is empty");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Failed to deserialize device message: {message}", ex.Message);
                }

                return;
            }
        }
    }

    private async Task OnDisconnectAsync(MqttClientDisconnectedEventArgs e)
    {
        _logger.LogWarning("Trying to reconnect to MQTT broker...");
        await Task.Delay(TimeSpan.FromSeconds(5));

        try
        {
            await _client.ConnectAsync(_options);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reconnect to MQTT broker");
        }
    }
}
