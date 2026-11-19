using System.Collections.Concurrent;
using AxoMotor.Edge.Schemas.Messages;

namespace AxoMotor.Edge.Messaging;

public class MessageQueue
{
    public readonly ConcurrentQueue<IOutgoingMessage> Queue = new();
}
