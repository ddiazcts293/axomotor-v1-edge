using System.Text.Json;

namespace AxoMotor.Edge.Messaging;

public interface IMessageHandler
{
    object? Deserializer(string payload, JsonSerializerOptions? options = default);

    Task Invoke(object obj, string[] topicIds);
}
