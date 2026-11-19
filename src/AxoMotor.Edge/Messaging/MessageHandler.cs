using System.Text.Json;

namespace AxoMotor.Edge.Messaging;

class MessageHandler<T>(Func<T, string[], Task> func) : IMessageHandler
{
    public Func<T, string[], Task> Func { get; } = func;

    public static Type MessageType => typeof(T);

    public object? Deserializer(string payload, JsonSerializerOptions? options = null)
        => JsonSerializer.Deserialize<T>(payload, options);

    public Task Invoke(object obj, string[] levelIds) => Func((T)obj, levelIds);

}
