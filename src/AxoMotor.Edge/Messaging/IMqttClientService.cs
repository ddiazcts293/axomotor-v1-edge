namespace AxoMotor.Edge.Messaging;

public interface IMqttClientService
{
    Task ConnectAsync(CancellationToken token = default);

    Task DisconnectAsync(CancellationToken token = default);

    Task PublishAsync<T>(string topic, T obj, CancellationToken token = default);

    Task SubscribeAsync<T>(string topic, Func<T, string[], Task> func, CancellationToken token = default);
}
