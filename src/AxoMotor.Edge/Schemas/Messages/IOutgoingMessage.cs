using System.Text.Json.Serialization;

namespace AxoMotor.Edge.Schemas.Messages;

public interface IOutgoingMessage
{
    public DateTimeOffset RegisteredAt { get; }
}

public interface IOutgoingMessage<T> : IOutgoingMessage
{
    [JsonIgnore]
    public T Model { get; }
}
